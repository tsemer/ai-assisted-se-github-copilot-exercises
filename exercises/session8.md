# Exercise 8: One Task, the Whole Harness

**Session**: 8 — Capstone and Check\
**Duration**: 40 minutes, plus a closing round\
**Project**: A clean copy of the BookStore API.

## Goal

You learn to run one BookStore task with a coding-agent harness and judge
which part of the harness helped your work.

## Start here

- Follow the [shared setup](README.md) for your chosen backend language.
- Start with a clean copy of BookStore. The capstone does not require
  files from an earlier session.
- Open the `bookstore` folder in VS Code. Open a terminal in that folder.
  Set the agent harness to **Copilot**, not **Local**, and choose one available model.
- Enable `chat.agentHost.agentDebugLog.enabled` before the first prompt if
  you want to inspect session token usage.
- `AGENTS.md` gives coaching behavior. Say *just tell me* for a direct
  answer. Keep your notes outside the project.
- A fresh chat means a new Copilot chat in your chosen task's workspace.
  The chat does not restore files.
- The project contains an intentionally failing review validation test.
  Record unrelated baseline failures separately from your chosen task.

A coding-agent harness is the guidance, tools, checks, and human decisions
around an agent. The capstone uses a small task so you can inspect each
part of the work. Choose one task only. The goal is not to finish every
option, but to explain the evidence for the option you choose.

## Tasks

### 1. Choose one task

Each task has a small outcome that can be tested. Choose one task, or
propose another BookStore task with the trainer.

1. **Choose the area.** Pick one of the following tasks:
   - **API:** make `GET /api/books/{id}` return HTTP 400 for a
     non-numeric ID. Preserve valid and missing-book behavior.
   - **Web:** add a page in `bookstore-web` that shows book titles from
     `GET /api/books`. Show an empty state and a safe error message.
     Use vanilla HTML, CSS, and JavaScript.
   - **MCP:** add a tool to `../mcp-sqlite/server.py` that returns book
     titles and review counts. Return only `title` and `review_count`.
2. **Write the request.** Use **Context**, **Task**, and **Outcome** as
   headings. Name the files or area, the behavior to preserve, and how a
   test will prove the outcome.

   For **Context**, describe the existing area and any behavior to keep.
   For **Task**, describe one change without choosing an unnecessary
   implementation. For **Outcome**, name an observable result and a test.
   A new colleague should be able to tell whether the result meets the
   request without reading your notes from another session.
3. **Check the request.** Read the request as a new colleague. Write one
   decision the colleague would still need. Resolve the decision before
   asking for a plan.
4. **Check the setup.** For the web task, open the sibling `bookstore-web`
   folder in a second VS Code window and install its dependencies using its
   README. Keep the backend running in its original terminal. Start the
   backend from a separate terminal using your language's command in the
   [language reference](README.md#language-reference).
   For the MCP task, keep the backend workspace, start the backend once
   to create `store.db`, and review access to the shared server outside
   that workspace. The API task needs no running server for its automated test.

For the API option, check an invalid ID as well as an existing and a
missing numeric ID. For the web option, specify what a visitor sees for
books, an empty result, and an error. For the MCP option, include a book
with no reviews and a book with reviews. Decide how the tool will report
zero reviews before asking for a plan.

Each option has a different boundary. An API test does not need a browser.
A web page must use the existing API contract rather than backend internals.
An MCP tool should return only the two requested fields. Do not add a
second feature merely to use more agent tools.

**Done when**: your request names one task, its boundaries, and an
observable result a new colleague can verify.

### 2. Add guidance for the task

Your prompt covers one change. A project instruction and a skill can
record guidance you want to reuse.

1. **Write one instruction.** Create `.github/copilot-instructions.md`.
   Add one team decision relevant to your chosen task. For example:
   `New API error responses must not expose internal exception text.`
2. **Create one skill.** Create
   `.github/skills/capstone-review/SKILL.md`:

   ```markdown
   ---
   name: capstone-review
   description: Review a BookStore change against its stated outcome and tests. Use when asked to review the capstone change.
   disable-model-invocation: true
   ---
   # Capstone review
   Compare the diff with the requested outcome.
   Report missing evidence and unrelated changes. Do not edit files.
   ```

3. **Check the guidance.** Confirm the instruction names a reusable
   decision. Confirm the skill has a name, description, and review steps.
   Start a fresh chat so Copilot can discover the new files.

The project instruction is guidance for future work in the repository.
The skill is a repeatable review procedure you can invoke explicitly.
The skill does not replace your review of the diff. The frontmatter
disables automatic invocation for this skill, so use `/capstone-review`
when you want the review. Do not put credentials or private data in
either file.

Check the instruction against the task you selected. A rule about API
error responses might not help an MCP-only change. Replace the example
with a relevant decision when needed. A clear instruction names a reusable decision not already obvious
from the task prompt.

If you finish early, add a `preToolUse` hook from session 4 that denies
edits outside your chosen area. The hook is optional.

**Done when**: the instruction and skill exist and each applies to your
chosen task without depending on an earlier session.

### 3. Plan, test, and implement

The task and guidance are ready. You review the plan before implementation
and see a test fail before the fix or feature is added.

1. **Request a plan.** Enter `/plan` followed by your three-part request.
   Ask for a new failing test before production code changes.
2. **Review four checks.** Check **Scope**, **Project fit**,
   **Decisions**, and **Verification**. Ask for one revision if a check
   is missing.
3. **Approve the plan.** Choose **Approve Plan Only** when available.
   Keep implementation under your control.
4. **For the web task, save the design.** Before writing code, save a
   task-specific `spec.md`, `plan.md`, and `tasks.md` under
   `specs/capstone/` in the `bookstore-web` workspace. Read the three files
   and check each file against the web constitution. The test comes after
   the task list.
   The spec describes the visitor's need. The plan names the design and
   API assumptions. The task list orders work and identifies dependencies.
   Check the running API for any response shape used by the plan. Record
   an untested assumption as unconfirmed.
5. **Request the test.** Ask Copilot to add the focused test only. Review
   the test and ask for the exact command that runs the test.
6. **Predict the result.** Write why the test should fail before the
   implementation.
7. **Run the test.** Run the focused command. Confirm the failure is
   caused by the missing behavior, not a missing dependency or setup
   error. For a new web module, a missing module is an expected first
   failure; the test must still assert the requested behavior.

   For the API option, the new test should assert the requested status
   for an invalid ID. For the web option, assert a visible state or the
   behavior that produces the state. For the MCP option, assert the
   returned fields and review count. A test that checks only that a
   function exists does not prove the outcome.
8. **Implement and rerun.** Ask Copilot to implement the approved change
   without weakening the test. Rerun the focused test command.
9. **Check the outcome.** For the web task, also check the page against
   the running backend in a browser. For the MCP task, exercise the new
   tool with a temporary or training database. For the API task, check
   valid and missing-book cases as well as the invalid ID.

Keep the original assertion when the implementation changes. If a
dependency is missing, fix the setup and rerun the test before claiming
a behavior failure. If the new test still fails after implementation,
record the actual result and request a correction. The intentionally
failing review validation test is separate from the chosen capstone
outcome; do not silently change that test.
Record the failing and passing test results separately. The test and the
observed behavior should agree with the requested boundary.

**Done when**: your focused test failed for the expected reason, then
passed, and the task-specific check confirms the requested behavior.

### 4. Review the result and usage

The test gives one form of evidence. A person still checks the full diff
and the cost of the work.

Look at the code, tests, and generated files as separate evidence. New
files appear in `git status --short`, even when `git diff` has no content
for those files. Check that the implementation stayed within the chosen
area. If the agent changed an unrelated file, ask for a reason before
keeping the change.

1. **Review the diff.** Run `git diff` and inspect new files with
   `git status --short`. Check every file against your task boundary.
2. **Use the skill.** Run `/capstone-review` with your task outcome.
   Compare the skill's findings with your own review.
3. **Request Copilot code review.** In VS Code, open the Source Control
   view and hover over **Changes**. Select **Copilot Code Review -
   Uncommitted Changes**. In another IDE, use the Copilot review command
   of that IDE when one exists. Compare the Copilot comments with the
   `/capstone-review` findings and with your own review.
4. **Ask for instruction updates.** Start `copilot` in your chosen task's
   workspace and run `/chronicle improve`. All suggestions start selected.
   Press Space to turn off each suggestion that your review did not
   confirm, then press Enter. If `/chronicle improve` finds no session
   for this project, write `no history` and skip this step.
5. **Inspect usage.** In VS Code, open Agent Debug Logs and inspect the
   session summary for token usage. Check your GitHub Copilot usage page
   for credits if your plan exposes the information. In a CLI session,
   `/usage` reports usage for that CLI session.
   Token usage describes the session data shown by the client. A credit
   charge depends on the plan and model rules. Do not treat a token count
   as a price. Keep any shared usage notes free of private prompts and
   source code.
6. **Write the takeaway.** Name the harness part that helped most and one
   part you would change for the next task. If usage data is unavailable,
   record `unavailable`; do not estimate a credit charge from tokens.

**Done when**: you compared your review with Copilot code review, kept
only confirmed instruction updates, and named the harness part that
helped your task.

## Closing round

A harness combines guidance, tools, checks, and human decisions around a
task. Each part needs evidence of its value.

Share your task, the part that helped most, and one step you will try
with your team.
