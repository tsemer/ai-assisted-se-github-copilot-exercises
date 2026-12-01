# Copilot CLI review gate

Run `uv run --script ../headless/gate.py` from your chosen backend folder
(`bookstore-cs`, `bookstore-ts`, `bookstore-go`, `bookstore-py`, or `bookstore-kt`), not the
repository root. The gate selects the test command from that folder and
runs Copilot CLI there. It sends the latest repository commit diff and
the repository-root `headless/team-rules.md` to Copilot CLI. Use training
data only. Do not send secrets or private production code.

The gate runs Copilot CLI with `--output-format=json` and reads the last
assistant message from that output. It asks Copilot for a JSON verdict and
checks the response. A pass exits with code 0; a block exits with code 1. A
failed command or invalid response exits with code 2. The verdict is saved in
the repository-root `headless/out/` as a `.json` file, and the session
transcript (`--share`) as a `.md` file with the same name.

Options:

- `--rules-from-base` reads `team-rules.md` from the parent commit (`HEAD^`).
  Without it, the gate reads the rules from the repository's working tree,
  so a commit can change the rules that review it.
- `--model MODEL` pins the model, so two runs use the same model.

The CLI can read files and may run the named test command. The script denies
file-editing tools and does not approve other commands. Existing permissions
and operating-system access can affect the run. These permissions are not a
sandbox. Review the results yourself; model judgments can differ between runs.

See [Session 5](../exercises/session5.md) for the exercise. To run the
gate's local regression tests without calling Copilot CLI, run this from
the repository root:

```bash
uv run --no-project python -m unittest headless.test_gate -v
```
