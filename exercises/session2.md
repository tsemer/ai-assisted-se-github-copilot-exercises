# Exercise 2: Steer Before the Change

**Session**: 2 — Coding-Agent Techniques\
**Duration**: 25 minutes, plus a 5-minute closing round\
**Project**: A clean copy of the BookStore API.

## Goal

You learn to guide a coding agent with a clear request, a plan, and a test.

## Start here

- Follow the [shared setup](README.md) for your chosen language.
- Open a clean `bookstore` folder in VS Code. Open a terminal in that folder.
- Set the agent harness to **Copilot**, not **Local**. `AGENTS.md` asks Copilot to coach you. Say *just tell me* for a direct answer.
- Write your observations outside the project. Review proposed changes before accepting the changes.

## 1. Write a request

1. Read the short request: `Add validation to creating a review.` Do not send the short request.
2. Write three questions the request leaves open. For example: which ratings are valid?
3. Write a new request using **Context**, **Task**, and **Outcome**. Ask for integer ratings from 1 to 5 and review text of 10 to 500 Unicode code points. Invalid input must return HTTP 400. Valid input must keep its existing behavior. Ask for tests and for decisions you need to make before implementation.

**Done when**: your request describes the behavior and how to check the result.

## 2. Review a plan

1. Start a new chat. Choose a reasoning model. Note its cost tier in the model picker.
2. Send `/plan` followed by your request. Answer any questions from Copilot.
3. Check the plan for the files, rating and text boundaries, and tests. Ask Copilot to revise one part that needs work.
4. Choose **Approve Plan Only** if available. Otherwise, leave the plan unapproved. Do not start implementation yet.
5. Hover over the response and write the credits used. Write `not shown` if credits are unavailable.

**Done when**: you have reviewed the plan, requested a revision, and recorded the planning credits or `not shown`.

## 3. Test and implement

1. Stay in the planning chat. Select a lower-cost model if available, then switch to **Interactive** mode. If only Copilot Fusion is available, keep using that model.
2. Ask Copilot for a test first:

   ```prompt
   Add a new test for POST /api/books/{id}/reviews. A rating of 6 with otherwise valid input must return HTTP 400. Do not change production code or existing tests. Tell me the command that runs only the new test.
   ```

3. Review the new test. Check that the book exists and the review text is valid. Check that the rating is the only invalid input. Use `git status --short` to find new files and `git diff` to check existing files.
4. Predict the test result. Run Copilot's test command. The test should fail because the response is not HTTP 400. If the test fails for another reason, record the error and ask the trainer for help.
5. Ask Copilot to implement the plan without changing existing tests or the new test. Review the changes. Note the credits for implementation, including any extra turns. Write `not shown` if credits are unavailable.
6. Run the new test again. Run the existing validation test for your
   language too:

   | Language | Command from the backend folder |
   | --- | --- |
   | TypeScript | `bun test tests/handler/review.test.ts -t "CreateReview validation"` |
   | C# | `dotnet test tests --filter FullyQualifiedName~CreateReviewValidation` |
   | Go | `go test ./internal/handler -run TestCreateReviewValidation -v` |
   | Python | `uv run --no-project python -m unittest tests.handler.test_review.TestReviewHandler.test_create_review_validation -v` |
   | Kotlin | `./gradlew test --tests "*ReviewHandlerTest.createReviewValidation*"` |

7. Check that the new test still expects HTTP 400 for rating 6 and that existing tests are unchanged. Record the results and compare the planning and implementation credits.

**Done when**: the new test fails for the expected reason, then passes. The existing validation test passes and existing tests are unchanged. Record any failure you could not resolve.

## Closing round

Share one decision the short request left open.