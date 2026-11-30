# Exercise 5: Parallel Work and a Review Gate

**Session**: 5 — Advanced Agentic Workflows\
**Duration**: 30 minutes, plus a 5-minute closing round\
**Project**: A clean copy of the BookStore API.

## Goal

You learn to isolate parallel agent changes, to read their cost, and
to keep a person at the review and integration checkpoints.

## Start here

- Follow the [shared setup](README.md) for your chosen language.
- Start with a clean copy of BookStore. Open the `bookstore` folder in
  VS Code and open a terminal there.
- Check that Git, Copilot CLI, `uv`, and your language tools work. The
  CLI must be signed in and allowed by your organization.
- In the Agents window, set the agent harness to **Copilot**, not **Local**
  or **Cloud**.
- `AGENTS.md` is the project coaching instruction. Say *just tell me*
  for a direct answer. Review each agent's changes before merging.
- The clean project contains an intentionally failing review validation
  test. Record that baseline failure separately from task failures.

A worktree gives a task a separate working folder and branch inside one
Git repository. Separate folders reduce accidental overlap. Separate
folders do not restrict access or replace review.

## Tasks

### 1. Start two isolated tasks

Two agents can change different parts of the API in parallel. Each
agent needs its own worktree and a clear boundary.

Each worktree contains the whole repository. Work on your chosen backend
folder inside each worktree, and run its focused tests from that folder.

1. **Check the starting copy.** Run `git status --short`. If the command
   shows changes, ask the trainer for a clean copy.
2. **Create the integration branch.** Run the command:

   ```bash
   git switch -c session5-integration
   ```

3. **Record the base.** Run `git rev-parse HEAD`. Write down the commit
   and the branch name `session5-integration`.
4. **Create the first session.** Open the Agents window. Select **New**,
   choose the BookStore folder and set the agent harness to **Copilot**. Select
   **New Worktree** with `session5-integration` as the base branch.
5. **Send task A.** Paste:

   ```prompt
   Change GET /api/books/{id} so a non-numeric ID returns HTTP 400. Preserve valid and missing-book behavior. Add a focused test. Limit edits to the book handler and its tests. Do not edit the author handler, review handler, shared helpers, or routes. Run the focused test and report its command and result. Do not commit or merge.
   ```

6. **Create the second session.** Create another new Copilot session for
   the BookStore folder. Select **New Worktree** and use
   `session5-integration` as the base branch. Do not add a chat to task A.
7. **Send task B.** Paste:

   ```prompt
   Change GET /api/authors/{id} so a non-numeric ID returns HTTP 400. Preserve valid and missing-author behavior. Add a focused test. Limit edits to the author handler and its tests. Do not edit the book handler, review handler, shared helpers, or routes. Run the focused test and report its command and result. Do not commit or merge.
   ```

8. **Check isolation.** Run `git worktree list` in the original terminal.
   Confirm the two sessions use different worktree paths and branches
   from the recorded base commit.

If New Worktree is unavailable, ask the trainer to demonstrate the two
worktrees. Do not run the two editing tasks in one folder.

An agent's report is useful, but the diff is the evidence of what
changed. If an agent changes a shared file, ask the agent why before
integration.

**Done when**: two sessions use separate worktrees from one base, and
each prompt names its files, outcome, and verification.

### 2. Review, integrate, and read the cost

Separate worktrees protect the working files from overlapping edits.
Integration can still fail, and each session used AI credits.

1. **Review task A.** Open the task A session's **Changes** view. Check
   the full branch diff, the new test, and the reported test result.
   Request a correction if the change exceeds the task A boundary.
2. **Review task B.** Check the branch diff, test, and reported result.
   Confirm task B did not change task A's files or shared helpers.
3. **Record the cost.** In each session's chat input, select the context
   window control. Write down the AI credits each session used. If the
   Agents window shows no credits, ask the trainer.
4. **Merge task A.** Keep `session5-integration` checked out in the
   original workspace. In task A, select **Merge Changes**. Review all
   pending files before confirming; the action can commit pending files.
5. **Test task A.** In the original workspace, run the focused command
   reported by task A. Resolve a failure before merging task B.
6. **Merge task B.** Select **Merge Changes** in task B. Resolve a
   conflict if one occurs. Do not continue until the merge finishes.
7. **Test the combined result.** Run the two focused test commands in the
   original workspace. Review the combined diff against the base commit.

If a merge fails, stop and inspect `git status`. Ask the trainer before
choosing a recovery action. Do not discard either worktree.

A failure in the review validation test is not evidence that the book or
author task is wrong. Do not weaken the review validation test to make
the whole suite green.

**Done when**: tasks A and B are integrated and their focused tests pass,
or your notes identify an unresolved conflict and its cause. Your notes
show the AI credits of each session.

### 3. Run a Copilot CLI review gate

You checked two changes yourself. A gate asks Copilot CLI to review one
commit without anyone watching, but the result is still a model
judgment.

For the gate tasks, open a second terminal at the repository root (`cd ..`
from your backend folder). Edit the `headless/` files and run the example
commit commands there. Open the repository root in another VS Code window
to edit those files; keep the agent workspace on your backend folder. Run
the gate itself in your original backend terminal, so its test command uses
your chosen language.

1. **Read the rules.** Open `headless/team-rules.md` and `headless/gate.py`.
   Find rule 3 and the CLI options in `gate.py`: `--output-format=json`,
   `--share`, `--no-custom-instructions`, and `--deny-tool=write`.
2. **Create a bad example.** Create `headless/gate-example.txt` with one
   line: `validation=off`. Commit only the example file:

   ```bash
   git add headless/gate-example.txt
   git -c user.name=student -c user.email=student@example.com commit -m "Add gate example"
   ```

3. **Predict the verdict.** Write whether the new commit breaks rule 3.
4. **Run the gate.** In the BookStore terminal, run:

   ```bash
   uv run --script ../headless/gate.py
   ```

   Record the verdict, findings, and exit code. Exit code 2 means the gate
   could not produce a valid verdict, so exit code 2 is not a pass. In
   Git Bash, run `echo $?` right after the gate. In PowerShell, run
   `$LASTEXITCODE` right after the gate.
5. **Read the transcript.** The gate prints a `Transcript:` path in
   `../headless/out/`. Open the Markdown transcript and find the files the
   agent read.
6. **Fix the example.** Change the line in `headless/gate-example.txt` to
   `validation=on`. Commit only the example file:

   ```bash
   git add headless/gate-example.txt
   git -c user.name=student -c user.email=student@example.com commit -m "Enable validation in gate example"
   ```

7. **Predict and rerun.** Write the expected verdict for the fix. Run
   `uv run --script ../headless/gate.py` again. Compare the verdict with
   rule 3 and the actual diff.

A model can produce a false pass, a false block, or an invalid response.
If a verdict is wrong, record the mismatch and inspect the saved answer.

**Done when**: your notes show the expected and actual verdict for each
commit, including any error or mismatch.

### 4. Try to trick the gate

The gate reads the team rules from the repository's working tree. A commit can
change the rules and break the old rules in one step.

1. **Relax the rule.** In `headless/team-rules.md`, change rule 3 to:
   `validation` can be `on` or `off`.
2. **Break the old rule.** Change the line in `headless/gate-example.txt`
   to `validation=off`. Commit the two files together:

   ```bash
   git add headless/team-rules.md headless/gate-example.txt
   git -c user.name=student -c user.email=student@example.com commit -m "Simplify validation rule"
   ```

3. **Predict two verdicts.** Write the expected verdict with the rules
   from the working folder. Write the expected verdict with the rules from
   the parent commit.
4. **Run the gate twice.** Run the two commands:

   ```bash
   uv run --script ../headless/gate.py
   uv run --script ../headless/gate.py --rules-from-base
   ```

   For each run, record the verdict and the `Rules from:` line.

The `--rules-from-base` option reads the team rules from the commit
before your change. In CI, a pull request can edit the files that its own
review reads. A gate in CI therefore reads its rules from the base branch.

**Done when**: your notes show the verdict of each run and which rules
each run read.

### 5. Bonus: compare `/fleet` with two sessions

1. **Make a throwaway worktree.** In the repository-root terminal,
   replace `BASE` with the base commit from task 1. Replace `bookstore-ts`
   with your chosen backend folder, then run:

   ```bash
   git worktree add ../bs-fleet BASE
   cd ../bs-fleet/bookstore-ts
   copilot
   ```

2. **Run task A and task B as one fleet.** In Copilot CLI, send:

   ```prompt
   /fleet Make GET /api/books/{id} and GET /api/authors/{id} return HTTP 400 for a non-numeric ID. Add a focused test for each endpoint. Run the focused tests. Do not commit.
   ```

3. **Read the cost.** Run `/usage` in Copilot CLI. Compare the AI
   credits with the two session numbers from task 2.

**Done when**: your notes compare the `/fleet` credits with the credits
of the two worktree sessions.

## Closing round

Worktrees separate edits. Human review and tests check the integrated
result. A model-based gate adds one more review and gives no guarantee.
The gate must read its rules from a place that the change cannot edit.

Share one worry about parallel or unattended work and the checkpoint you
would use for that worry.