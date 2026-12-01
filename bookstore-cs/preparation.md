# Prepare for the GitHub Copilot Advanced Programme

Install [VS Code](https://code.visualstudio.com/), GitHub Copilot, the
[Copilot CLI](https://docs.github.com/en/copilot/how-tos/copilot-cli/cli-getting-started),
[Git](https://git-scm.com/downloads), and the [.NET 10 SDK](https://dotnet.microsoft.com/download).
Sign in to Copilot with your training account and set the VS Code agent
harness to **Copilot**, not **Local**.

Check `copilot --version`, `git --version`, and `dotnet --version`.
Open `bookstore-cs` itself in VS Code and run `dotnet run --project src`.
Check `http://localhost:8080/api/books`, then stop the server with Ctrl+C.
The review validation test is intentionally failing in the starting project.

The shared exercises also use Node.js 20.19+ or 22.12+, Python 3.11+,
[uv](https://docs.astral.sh/uv/getting-started/installation/), and
[Spec Kit](https://github.com/github/spec-kit). Install Spec Kit with
`uv tool install specify-cli`; check `node --version`, `python --version`,
`uv --version`, and `specify --version`. Run `npm ci` in `bookstore-web`
to check the frontend dependencies.

Start each session from a fresh clone and use the
[shared exercises](../exercises/README.md), starting with
[Session 1](../exercises/session1.md). Review tool access and changes,
and never use production credentials or data. Contact the trainer if
an installation or organizational restriction prevents a check.
