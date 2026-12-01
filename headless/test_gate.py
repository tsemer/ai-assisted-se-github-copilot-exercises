import contextlib
import io
import json
import subprocess
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

from headless import gate


class TestGateWorkspace(unittest.TestCase):
    def test_detects_language_from_selected_backend(self) -> None:
        cases = [
            ("bookstore-cs", "src/Bookstore.csproj", "dotnet test tests", "shell(dotnet test)"),
            ("bookstore-go", "go.mod", "go test ./...", "shell(go test)"),
            ("bookstore-kt", "build.gradle.kts", "./gradlew test", "shell(./gradlew)"),
            ("bookstore-ts", "bun.lock", "bun test", "shell(bun test)"),
            ("bookstore-py", "main.py", "python -m unittest", "shell(python)"),
        ]
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory).resolve()
            for name, manifest, command, permission in cases:
                project = root / name
                project.mkdir()
                (project / manifest).parent.mkdir(parents=True, exist_ok=True)
                (project / manifest).touch()
                if name == "bookstore-py":
                    (project / "bookstore").mkdir()
            with patch.object(gate, "ROOT", root):
                for name, _, command, permission in cases:
                    with self.subTest(language=name):
                        self.assertEqual(
                            gate.test_permission(root / name), (command, permission)
                        )

    def test_rejects_repository_root_without_a_backend(self) -> None:
        with tempfile.TemporaryDirectory() as directory:
            error = io.StringIO()
            with contextlib.redirect_stderr(error):
                with self.assertRaises(SystemExit) as result:
                    gate.test_permission(Path(directory))
            self.assertEqual(result.exception.code, 2)
            self.assertIn("cannot identify the BookStore language", error.getvalue())

    def test_cli_uses_backend_and_saves_result_in_shared_output(self) -> None:
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory).resolve()
            project = root / "bookstore-go"
            project.mkdir()
            (project / "go.mod").touch()
            output = root / "headless" / "out"
            answer = {"verdict": "pass", "findings": []}
            response = json.dumps({
                "type": "assistant.message",
                "data": {"content": json.dumps(answer)},
            })
            with (
                patch.object(gate.Path, "cwd", return_value=project),
                patch.object(gate, "OUT", output),
                patch.object(gate, "read_rules", return_value="Training rules"),
                patch.object(gate, "git", side_effect=["abc123\n", "+validation=on\n"]),
                patch.object(gate.shutil, "which", return_value="copilot"),
                patch.object(
                    gate.subprocess, "run",
                    return_value=subprocess.CompletedProcess(
                        ["copilot"], 0, stdout=response, stderr=""
                    ),
                ) as cli,
                patch("sys.argv", ["gate.py"]),
                contextlib.redirect_stdout(io.StringIO()),
            ):
                with self.assertRaises(SystemExit) as result:
                    gate.main()
            self.assertEqual(result.exception.code, 0)
            self.assertEqual(cli.call_args.kwargs["cwd"], project)
            self.assertIn("--allow-tool=shell(go test)", cli.call_args.args[0])
            saved = list(output.glob("*.json"))
            self.assertEqual(len(saved), 1)
            self.assertEqual(
                json.loads(saved[0].read_text(encoding="utf-8"))["answer"], answer
            )


if __name__ == "__main__":
    unittest.main()
