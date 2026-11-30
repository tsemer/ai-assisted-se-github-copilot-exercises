# Exercise 6: From Idea to Task List

**Session**: 6 — Spec-Driven Development and DDD\
**Duration**: 30 minutes, plus a 5-minute closing round\
**Project**: A clean BookStore API and the `bookstore-web` folder.

## Goal

You learn how a shared glossary and a specification guide a plan and a task list that you can review.

## Start here

- Follow the [shared setup](README.md) for your chosen backend language.
- Start with a clean copy of BookStore. The exercise does not need work
  from earlier sessions.
- Start the backend from a terminal in the `bookstore` folder using your
  language's start command in the [language reference](README.md#language-reference).

- Open `http://localhost:8080/api/books` in a browser. Keep the backend
  running while you inspect the API.
- Open the sibling `bookstore-web` folder as the VS Code workspace for this
  exercise in a second VS Code window. Keep the backend running in its
  original terminal. Open a terminal in the web window and set the agent
  harness to **Copilot**, not **Local**.
- Spec Kit and `uv` are installed during preparation. The trainer can help
  if `specify --version` fails.
- Read `.specify/memory/constitution.md`. The file contains the web
  project's agreed principles. Do not write application code in this
  exercise.
- Write notes outside the project. A fresh chat means a new Copilot chat
  in the `bookstore-web` workspace.

### Prepare Spec Kit in this copy

1. **Save the constitution.** Copy the full text of
   `.specify/memory/constitution.md` to a note outside the project.
2. **Initialize the Copilot integration.** Run the command in the
   `bookstore-web` terminal:

   ```bash
   specify init --here --force --integration copilot
   ```

3. **Restore the constitution.** If initialization changed the
   constitution, replace the generated text with your saved copy.
   `--force` can overwrite files at managed paths. Check the diff and
   keep the BookStore constitution. Review other files changed by
   initialization. If initialization overwrote an application file,
   ask the trainer before continuing.
4. **Check the skills.** Start a fresh Copilot chat. Type `/` and look for
   `speckit-specify`, `speckit-plan`, and `speckit-tasks`. If a skill is
   missing, ask the trainer before continuing.

## Tasks

### 1. Agree on the words

The feature needs a shared language before a specification can describe
the behavior. You write a short glossary in a file that Copilot reads.

1. **Read the feature idea.** The app lets a visitor browse books and open
   one book to see its author.
2. **Create the glossary file.** In the `bookstore-web` workspace, create
   `.github/instructions/bookstore-glossary.instructions.md` with this
   start:

   ```markdown
   ---
   applyTo: "specs/**"
   ---
   # BookStore glossary
   ```

   The `applyTo` pattern tells Copilot to add the file when Copilot works
   on files under `specs/`.
3. **Write five terms.** Under the heading, define `book`, `author`,
   `visitor`, `review`, and `rating`. Use one line for each term.
4. **Check each meaning.** Compare the definitions with the running API
   and the constitution. Mark a definition as a question if you cannot
   confirm the meaning.
5. **Resolve one ambiguity.** Choose one marked question or one term that
   could have two meanings. Write the meaning you will use in the spec.

Use the running API as evidence where the API exposes a term. For example,
inspect a book response before defining which fields a book has in this
exercise. A name in source code is useful context, but an assumption
about the running service still needs a check. Write unresolved meanings
as questions. Do not present unresolved meanings as facts.

**Done when**: the glossary file defines five terms and each term has one
meaning for this feature.

### 2. Specify what and why

The glossary names the concepts. The specification states what a visitor
needs, without deciding how the code will implement the feature.

1. **Predict, then check.** Write your prediction in your notes: can
   Copilot choose a Spec Kit skill by itself, without a slash command?
   Then start a fresh chat and send:

   ```prompt
   Which of your skills would you use to write a feature specification? Answer only. Do not run anything.
   ```

   Compare the answer with your prediction. Spec Kit's documentation says
   that Copilot can load its skills without a slash command by default.
2. **Start the specification.** In a fresh Copilot chat, run:

   ```prompt
   /speckit-specify Build a BookStore web app where a visitor can browse books, open a book, and see its author. Cover empty results and failures. Describe what the visitor needs and why. Do not write application code.
   ```

3. **Check the glossary.** Open the **References** section of the
   response and look for `bookstore-glossary.instructions.md`. If the
   file is not listed, write that result in your notes. Then add the file
   with **Add Context** > **Instructions** and ask Copilot to check the
   spec against the glossary.
4. **Read the generated spec.** Find the generated `spec.md` under
   `specs/` in the `bookstore-web` workspace. Check the user stories and
   acceptance criteria.
5. **Mark implementation choices.** Mark every line that says how the
   code works. For example, a specific JavaScript function is a how.
6. **Clarify a gap.** Run `/speckit-clarify` and answer the questions
   relevant to the feature. Remove or move implementation choices from
   the specification.
7. **Check the result.** Pick one acceptance criterion and explain how a
   person could observe whether the criterion is met.

A statement that a visitor can see a book title describes an outcome. A
statement naming a JavaScript function chooses an implementation, and
the plan may choose that function later. Keep the specification focused
on behavior that a person can observe, including an empty result or
failure.

**Done when**: the specification describes what and why, and your notes
identify one observable acceptance criterion.

### 3. Check the plan against the API

The specification says what the visitor needs. The plan can now choose
how to meet the need, but API claims need evidence.

1. **Request a plan.** Continue the specification chat and run:

   ```prompt
   /speckit-plan Use vanilla HTML, CSS, and JavaScript with the existing Vite proxy. Check the BookStore constitution. List every assumed API path, response shape, and error response. Do not implement the application.
   ```

2. **List the claims.** Open the generated `plan.md` and supporting
   files. Write the API paths, response shapes, and error responses the
   plan depends on.
3. **Predict one response.** Write the status and response shape you
   expect for a book detail request.
4. **Inspect the running API.** Open `http://localhost:8080/api/books/1`
   in your browser. Inspect the returned fields. Also open a missing book
   ID and note the response.
5. **Correct the plan.** Compare the observed responses with the plan.
   Ask Copilot to correct an unsupported claim. Mark any untested claim
   as unconfirmed.

The response from your running backend is the evidence. The reference
spec shows only one example, so check your own copy.

Record a request path beside each observed response. Separate the HTTP
status from the JSON fields in the response. A successful book response
does not prove what a missing book returns. If the API is unavailable,
mark the affected claims unconfirmed and ask the trainer for help. Do not
fill the gap with a guessed response.

**Done when**: each API claim is confirmed, corrected, or explicitly
marked unconfirmed.

### 4. Review the task list

The plan has a proposed design. A task list divides the work and marks
tasks that might run in parallel.

1. **Generate tasks.** Run `/speckit-tasks` in the planning chat.
2. **Find parallel marks.** Open the generated `tasks.md`. Find tasks
   marked `[P]` that the list says can run in parallel.
3. **Check file ownership.** For each parallel pair, compare the files
   the tasks change. Remove a `[P]` mark if the tasks share a file or
   need each other's output.
4. **Run the analysis.** Run `/speckit-analyze` in the planning chat. The
   skill compares `spec.md`, `plan.md`, and `tasks.md` and reports
   inconsistencies. The skill does not change any file.
5. **Compare the findings.** Compare the analysis report with your own
   `[P]` review. Write one problem that only the report found, or one
   problem that only you found.
6. **Check the boundary.** Confirm the tasks respect the constitution
   and that no application code was written.

A `[P]` mark is only a proposal. Check whether one task needs a file or
result from another task. Also check files such as shared routing,
styles, and an API client. If two tasks share a file, make the shared
work a prerequisite or remove the parallel mark.

Check one proposed parallel pair at a time. Write the files each task
changes and any result each task needs first. If a task does not name its
files, ask Copilot to clarify the affected files before judging the pair.
If no task is marked `[P]`, write that there are no parallel pairs to
check. Do not invent a pair.

**Done when**: every remaining parallel pair has separate files and no
dependency on the other task, and your notes compare the analysis report
with your own review.

## Closing round

A glossary that Copilot reads and a specification record the need. A plan
and a task list turn the need into work that a person can review.

Share one line you would put in a spec before writing code.
