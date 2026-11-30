# Prepare for the GitHub Copilot Advanced Programme

Complete the checks below before the course. The exercises use VS Code
and a BookStore API in Python.

## 1. GitHub Copilot and VS Code

Install [VS Code](https://code.visualstudio.com/) and set up
[GitHub Copilot](https://code.visualstudio.com/docs/setup/copilot). Sign in
with the account your organization has authorized for the training.
Open Copilot Chat and set the agent harness to **Copilot**, not **Local**.

Install the [Copilot CLI](https://docs.github.com/en/copilot/how-tos/copilot-cli/cli-getting-started)
and sign in. Session 5 uses the CLI review gate. Check the installation:

```bash
copilot --version
```

Your organization may restrict models, hooks, sandboxing, MCP servers,
or CLI access. Tell the trainer if a required feature is unavailable.
Never use production credentials or data in the exercises.

## 2. Git and Python

Install [Git](https://git-scm.com/downloads) and [Python](https://www.python.org/downloads/). The course tools need Python 3.11 or later. Check:

```bash
git --version
python --version
```

On Windows, use Git Bash for shell commands when a sheet says `bash`.
You may use PowerShell for commands that work in your environment.

## 3. BookStore

The course repository contains all four language versions. Clone it into
a new folder:

```bash
git clone https://github.com/xebia/ai-assisted-se-github-copilot-exercises bookstore-course
```

Open the `bookstore-course/bookstore-py` folder in VS Code. Open this
folder itself, not the repository root. The exercise sheets call this
folder `bookstore`. In a terminal in that folder, run:

```bash
python main.py
```

On macOS or Linux, use `python3 main.py` if `python` is unavailable.

Open `http://localhost:8080/api/books` and check for a JSON response.
Stop the server with `Ctrl+C`. The project has an intentionally failing
review validation test; do not treat that test as a setup failure.

Start every session from a fresh clone in a new folder, for example
`bookstore-session1`. Preserve each session's work in its own folder.
All languages use the [shared exercises](../exercises/README.md) in the
repository-root `exercises/` folder. Start with [Session 1](../exercises/session1.md).
Keep this language folder open as your coding workspace.

## 4. Node.js, Python, uv, and Spec Kit

Install [Node.js](https://nodejs.org/) 20.19+ or 22.12+ and
[Python](https://www.python.org/downloads/) 3.11 or later. Install
[uv](https://docs.astral.sh/uv/getting-started/installation/) for the
gate, MCP server, and Spec Kit. Check:

```bash
node --version
python --version
uv --version
```

On macOS or Linux, use `python3 --version` if `python` is unavailable.
Install [Spec Kit](https://github.com/github/spec-kit) and check the CLI:

```bash
uv tool install specify-cli
specify --version
```

In the `bookstore-course/bookstore-web` folder, run `npm ci` to check the
web dependencies.
Session 6 initializes Spec Kit in its own clean copy. Initialization can
download files, so confirm that your network and organization permit it.

## Checklist

- VS Code Copilot Chat and Copilot CLI work with your training account.
- Git, Python, Node.js, `uv`, and `specify` run in a terminal.
- You can clone a fresh copy of the course repository for each session.
- The backend returns a response and `npm ci` completes in `bookstore-web`.

Contact the trainer if a check fails or access is unavailable.
