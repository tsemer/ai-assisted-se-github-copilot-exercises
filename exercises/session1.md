# Exercise 1: See What Copilot Does

**Session**: 1 — How Copilot Works Under the Hood\
**Duration**: 25 minutes, plus a 5-minute closing round\
**Project**: A clean copy of the BookStore API.

## Goal

You learn to see the requests, tools, and context behind Copilot's work. You compare three tasks that grow in size: explain one function, change it, and answer a question about the whole API.

## Start here

- Choose your language using the [shared setup and language reference](README.md).
  The examples below use TypeScript. For another language, replace every
  TypeScript source and test path in the prompts and steps below with the
  matching paths from that reference. Use its search method name and test
  command too.
- Open a clean `bookstore` folder in VS Code. Keep other sessions in separate folders.
- Set the agent harness to **Copilot**, not **Local**, and choose an available model.
- `AGENTS.md` asks Copilot to coach you. Say *just tell me* for a direct answer.
- Enable `chat.agentHost.agentDebugLog.enabled` in VS Code settings before sending the first prompt.
- Write your observations in notes outside the project. Check logs for sensitive content before sharing.
- For each task, write the same four things: files read, tools used, model requests, and token usage. Write `none` when nothing was used and `unavailable` for a number you cannot see.

## 1. Explain one function

1. **Predict.** Start a new Copilot chat. Write which files, skills, and tools you expect Copilot to use. Then send:

   ```prompt
   Explain how the search function in src/store/book.ts gets books and authors. Do not edit files. Name the files and lines you use.
   ```

2. **Check the activity.** Open **Developer: Open Agent Debug Logs** from the Command Palette and select the chat. Find the files read, skills loaded, and tools used. Compare the activity with your prediction.
3. **Count requests.** Count the model requests for your prompt in the log. A single chat message can lead to several model requests and tool calls.
4. **Check usage.** Select the session description in the log breadcrumb to open the Summary view. Write the token usage shown. Hover over the context window control in the chat input and write the context size shown.
5. **Inspect one request.** Open **Developer: Show Chat Debug View** from the Command Palette. Select a request after a tool call. Find your prompt and the tool response. Write one other piece of context you see.
6. **Check the explanation.** Open your language's search source file from
   the reference. Write *yes* if Copilot's answer says that `search` runs
   one extra author query for each book it finds. Write *no* if it does not.

**Done when**: your notes compare predicted and observed activity, and hold the request count, the usage, and *yes* or *no*.

## 2. Change the function and let Copilot check it

In task 1 Copilot only read code. Now Copilot edits a file and runs a command, so the log shows more kinds of tools.

1. **Predict.** Start a new chat. Write whether Copilot will run the tests by itself, and how many model requests it will need compared with task 1.
2. **Ask for the change.** Send:

   ```prompt
   Just tell me: rewrite search in src/store/book.ts so it uses a single SQL query with a JOIN instead of one author query per book. Keep the return type and behavior the same. Run the existing tests in tests/store/book.test.ts and report the result.
   ```

   Allow the edit and the test command when Copilot asks. Read the command before you allow it.
3. **Read the log.** Open the Agent Debug Log for this chat. Write which tool edited `src/store/book.ts` and which tool ran the tests. Write whether Copilot read the test file before or after the edit. Count the model requests and write the token usage.
4. **Check the change yourself.** Run your language's book store tests in
   your own terminal. For TypeScript:

   ```bash
   bun test tests/store/book.test.ts
   ```

   Then open your language's book store source. Write whether the query
   uses `LEFT JOIN` or `INNER JOIN` (or plain `JOIN`). The old code keeps
   a book even when its author row is missing. In the C#, TypeScript, Python,
   and Kotlin implementations, the author is null; in Go, it is
   zero-valued. An inner join drops that book. Write whether the existing
   tests check this case.

**Done when**: your notes name the edit tool and the test tool, hold the request count and usage, and say which join Copilot used and whether a test checks a book without an author. You do not need to fix the code.

## 3. Ask about the whole API

Tasks 1 and 2 were about one function. This question covers the whole project, so Copilot must search before it can answer.

1. **Predict.** Start a new chat. Write how many files you expect Copilot to read.
2. **Ask the question.** Send:

   ```prompt
   Just tell me: list every HTTP route in this API, the handler function that serves it, and whether a handler test covers it. Do not edit files.
   ```

3. **Read the log.** Count the distinct files Copilot read. Count a file once, even if Copilot read it twice. Write which search tools it used. Count the model requests and write the token usage.
4. **Check one row.** Pick one route that Copilot says has no test. Open
   your language's routes file and handler tests from the language
   reference. Write whether the code confirms Copilot's answer.
5. **Compare the tasks.** Make a small table in your notes with one row per task: predicted requests, observed requests, tools, and tokens. Write one sentence about what made the numbers grow.

**Done when**: your notes hold the file count, the checked row, and the table for all three tasks.

## If logs are unavailable

Use the visible chat activity to check files and tools. Run `/context` and `/usage` in Copilot CLI from the `bookstore` folder after each task. Mark request details and numbers you cannot observe as `unavailable`. The CLI views do not provide equivalent per-request detail.

## Closing round

Share your table. Which task needed the most requests, and why? Did Copilot run the tests by itself? Did the passing tests prove that `search` kept its behavior?
