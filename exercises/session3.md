# Exercise 3: Give Copilot Team Decisions

**Session**: 3 — Context Engineering\
**Duration**: 25 minutes, plus a 5-minute closing round\
**Project**: A clean copy of the BookStore API with an initial Git commit.

## Goal

You learn to put team decisions in instruction files and check how Copilot uses the decisions.

## Start here

- Follow the [shared setup](README.md) for your chosen language.
- Open a clean `bookstore` folder in VS Code. Open a terminal in that folder.
- Set the agent harness to **Copilot**, not **Local**, and choose one model. Use that model and the endpoint prompt for each run.
- Keep `AGENTS.md` unchanged. Say *just tell me* for a direct answer.
- A fresh chat is a new Copilot chat in the `bookstore` workspace. Write observations outside the project.

Use the handler patterns and test kit for your language:

| Language | Handler patterns (`applyTo`) | Test kit |
| --- | --- | --- |
| C# | `src/Handler/**/*.cs, tests/**/*.cs` | `tests/TestKit.cs` |
| TypeScript | `src/handler/**/*.ts, tests/handler/**/*.ts` | `tests/testkit.ts` |
| Go | `internal/handler/**/*.go` | `internal/handler/testkit_test.go` |
| Python | `bookstore/handler/**/*.py, tests/handler/**/*.py` | `tests/testkit.py` |
| Kotlin | `src/main/kotlin/bookstore/handler/**/*.kt, src/test/kotlin/bookstore/handler/**/*.kt` | `src/test/kotlin/bookstore/testkit/TestKit.kt` |

## 1. Run without team instructions

1. Read the task prompt. Predict whether Copilot will follow these decisions: return HTTP 400 for an invalid numeric ID; use your language's test kit for new handler tests; change only files needed for the endpoint.
2. Run `git status --short`. If the folder has changes, ask the trainer for a clean copy.
3. Run each command separately:

   ```bash
   git branch session3-start
   git switch -c session3-before
   ```

4. Start a fresh chat and send:

   ```prompt
   Add a DELETE /api/reviews/{id} endpoint to the BookStore API, with tests.
   ```

5. Review the handler, tests, and changed files. Use `git status --short` to find new files and `git diff` for existing files. Record `yes`, `no`, or `unclear` for each decision. Run a focused test if the code alone does not show the response.
6. Save the result. Run each command separately:

   ```bash
   git add -A .
   git -c user.name=student -c user.email=student@example.com commit --allow-empty -m "Save first context experiment"
   git diff --output=../../session3-before.diff session3-start session3-before
   ```

**Done when**: `session3-before.diff` exists and your notes record the result for each decision.

## 2. Add instructions

1. Return to the starting code. Run each command separately:

   ```bash
   git switch session3-start
   git switch -c session3-after
   ```

2. Create `.github/copilot-instructions.md` with:

   ```text
   Changes touch only the files needed for the requested task.
   Before changing an API handler, read .github/instructions/api.instructions.md.
   ```

3. Create `.github/instructions/api.instructions.md` with the template
   below. Replace `<handler-patterns>` and `<test-kit-path>` with the
   exact values from your language's row above:

   ```markdown
   ---
   applyTo: '<handler-patterns>'
   ---
   New endpoints return HTTP 400 for an invalid numeric ID.
   New handler tests use the test kit in <test-kit-path>.
   Do not rewrite existing tests to use the test kit.
   ```

4. Open **Chat: Open Customizations** from the Command Palette. Select **Instructions** and check that the project and API instruction files are listed.

**Done when**: the project and API instruction files exist and contain the three team decisions.

## 3. Repeat and compare

1. Predict which team decisions Copilot will follow with the instructions.
2. Start a fresh chat and send the endpoint prompt again:

   ```prompt
   Add a DELETE /api/reviews/{id} endpoint to the BookStore API, with tests.
   ```
3. Hover over the context window control in the chat input. Note the share used by custom instructions, or write `unavailable`.
4. Open **Developer: Show Chat Debug View**. Check the request for the project and API instruction files. If request details are unavailable, check the response references. Record what you can see.
5. Review the handler, tests, and changed files against the three decisions. Open new files too. Record `yes`, `no`, or `unclear` for each decision.
6. Save the result. Run each command separately:

   ```bash
   git add -A .
   git -c user.name=student -c user.email=student@example.com commit -m "Save second context experiment"
   git diff --output=../../session3-after.diff session3-start session3-after
   ```

7. Compare `session3-before.diff` and `session3-after.diff`. Write what happened for each decision. The second diff includes your instruction files; review those separately from Copilot's changes.

Instructions guide Copilot. An instruction can load without changing the result. Review and tests still matter.

**Done when**: `session3-before.diff` and `session3-after.diff` exist. Your notes compare the three decisions and the instruction context size.

## Closing round

Share one instruction you would add to your own project.