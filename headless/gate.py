#!/usr/bin/env python3
"""Review the latest commit with Copilot CLI. Run from the chosen backend folder.

Options:
  --rules-from-base  read team-rules.md from the parent commit (HEAD^), so a
                     commit cannot relax the rules that review it
  --model MODEL      pin the model for repeatable runs

Copilot CLI runs with --output-format=json (JSONL, one record per line). The
gate reads the content of the last assistant.message record. That record
layout was checked with Copilot CLI 1.0.116 on 2026-11-26; the CLI reference
documents JSONL output but not each record type.
"""

import argparse
import json
import shutil
import subprocess
import sys
from datetime import datetime, timezone
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
RULES = ROOT / "headless" / "team-rules.md"
OUT = ROOT / "headless" / "out"


def fail(message: str) -> None:
    print(f"Gate error: {message}", file=sys.stderr)
    raise SystemExit(2)


def git(*args: str) -> str:
    try:
        result = subprocess.run(
            ["git", *args], cwd=ROOT, capture_output=True, text=True, encoding="utf-8"
        )
    except (OSError, UnicodeError) as error:
        fail(f"git command could not finish: {error}")
    if result.returncode:
        fail(result.stderr.strip() or "git command failed")
    return result.stdout


def test_permission(project: Path) -> tuple[str, str]:
    if (project / "src" / "Bookstore.csproj").is_file():
        return "dotnet test tests", "shell(dotnet test)"
    if (project / "go.mod").is_file():
        return "go test ./...", "shell(go test)"
    if (project / "build.gradle.kts").is_file():
        return "./gradlew test", "shell(./gradlew)"
    if (project / "bun.lock").is_file():
        return "bun test", "shell(bun test)"
    if (project / "bookstore").is_dir() and (project / "main.py").is_file():
        return "python -m unittest", "shell(python)"
    fail("cannot identify the BookStore language")


def parse_verdict(response: str) -> dict:
    try:
        answer = json.loads(response)
    except json.JSONDecodeError as error:
        raise ValueError(f"response is not JSON: {error.msg}") from error
    if not isinstance(answer, dict) or set(answer) != {"verdict", "findings"}:
        raise ValueError("response must contain only verdict and findings")
    verdict = answer["verdict"]
    findings = answer["findings"]
    if verdict not in ("pass", "block"):
        raise ValueError("verdict must be pass or block")
    if not isinstance(findings, list) or not all(
        isinstance(finding, str) and finding.strip() for finding in findings
    ):
        raise ValueError("findings must be a list of non-empty strings")
    if (verdict == "pass") != (len(findings) == 0):
        raise ValueError("pass requires no findings; block requires a finding")
    return answer


def last_answer(jsonl: str) -> str:
    answer = None
    for line in jsonl.splitlines():
        try:
            record = json.loads(line)
        except json.JSONDecodeError:
            continue
        if not isinstance(record, dict) or record.get("type") != "assistant.message":
            continue
        content = (record.get("data") or {}).get("content")
        if isinstance(content, str) and content.strip():
            answer = content.strip()
    if answer is None:
        raise ValueError("no assistant message in the JSONL output")
    return answer


def read_rules(from_base: bool) -> str:
    if from_base:
        return git("show", "HEAD^:headless/team-rules.md")
    try:
        return RULES.read_text(encoding="utf-8")
    except (OSError, UnicodeError) as error:
        fail(f"cannot read {RULES}: {error}")


def main() -> None:
    parser = argparse.ArgumentParser(description="Review the latest commit with Copilot CLI.")
    parser.add_argument("--rules-from-base", action="store_true",
                        help="read the team rules from the parent commit")
    parser.add_argument("--model", help="pin the Copilot CLI model")
    options = parser.parse_args()

    copilot = shutil.which("copilot")
    if not copilot:
        fail("Copilot CLI was not found on PATH")
    rules = read_rules(options.rules_from_base)

    commit = git("rev-parse", "HEAD").strip()
    diff = git("diff", "--no-ext-diff", "--no-color", "HEAD^", "HEAD", "--", ".")
    if not diff.strip():
        fail("the latest commit contains no changes to review")

    project = Path.cwd().resolve()
    test_command, permission = test_permission(project)
    prompt = (
        "Review the latest commit diff against the team rules below. "
        "Report only violations introduced by added lines in the diff; "
        "a removed violation is not a new violation. Do not edit files. "
        f"If a test is needed, use only: {test_command}. "
        "The training project may already contain unrelated failing tests. "
        'Reply with exactly one JSON object: {"verdict":"pass","findings":[]} '
        'or {"verdict":"block","findings":["rule and evidence"]}. '
        "Do not use Markdown fences or add other text.\n\n"
        f"TEAM RULES:\n{rules}\n\nCOMMIT DIFF:\n{diff}"
    )
    if len(prompt) > 25000:
        fail("the commit diff is too large for this training gate; review it manually")

    try:
        OUT.mkdir(parents=True, exist_ok=True)
    except OSError as error:
        fail(f"cannot create {OUT}: {error}")
    stamp = datetime.now(timezone.utc).strftime("%Y%m%dT%H%M%S%fZ")
    name = f"gate-{stamp}-{commit[:8]}"
    transcript = OUT / f"{name}.md"

    command = [
        copilot,
        "-p",
        prompt,
        "-s",
        "--output-format=json",
        f"--share={transcript}",
        "--no-ask-user",
        "--no-custom-instructions",
        "--disable-builtin-mcps",
        "--available-tools=bash,powershell,view,grep,glob",
        f"--allow-tool={permission}",
        "--deny-tool=write",
    ]
    if options.model:
        command.append(f"--model={options.model}")
    try:
        result = subprocess.run(
            command, cwd=project, capture_output=True, text=True, encoding="utf-8",
            timeout=180,
        )
    except (OSError, UnicodeError, subprocess.TimeoutExpired) as error:
        fail(f"Copilot CLI could not finish: {error}")
    if result.returncode:
        fail(f"Copilot CLI exited with {result.returncode}: {result.stderr.strip()}")
    try:
        answer = parse_verdict(last_answer(result.stdout))
    except ValueError as error:
        fail(f"invalid Copilot response: {error}")

    rules_source = "HEAD^" if options.rules_from_base else "working tree"
    try:
        saved = OUT / f"{name}.json"
        saved.write_text(
            json.dumps({"commit": commit, "rules": rules_source, "answer": answer},
                       indent=2) + "\n",
            encoding="utf-8",
        )
    except OSError as error:
        fail(f"cannot save the gate result: {error}")

    for finding in answer["findings"]:
        print(f"- {finding}")
    print(f"Rules from: {rules_source}")
    print(f"Verdict: {answer['verdict']} (saved in {saved})")
    print(f"Transcript: {transcript}")
    raise SystemExit(0 if answer["verdict"] == "pass" else 1)


if __name__ == "__main__":
    main()
