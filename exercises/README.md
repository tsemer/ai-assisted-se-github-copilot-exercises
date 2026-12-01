# Shared BookStore exercises

These eight exercise sheets are the single source of truth for all five
languages. They use the TypeScript examples as a base. Use the paths and
commands for your chosen language below; the tasks and outcomes are the same.

## Workspace and paths

- Read your language project's `preparation.md` before the course.
- Start every session from a fresh clone in a new folder. Keep earlier work
  and your notes separately.
- Open only your chosen backend folder in VS Code, not the repository root.
  The sheets call this folder `bookstore`. Run backend commands there.
- Read the shared sheets from this repository's `exercises/` folder, or on
  GitHub. From your backend folder, that folder is `../exercises/`.
- Set the agent harness to **Copilot**, not **Local**.
- Session 6 uses the sibling `bookstore-web/` folder as its workspace.
- Shared helpers stay at the repository root: `headless/` for the review
  gate and `mcp-sqlite/` for the MCP server. From a backend terminal, use
  `../headless/` and `../mcp-sqlite/`. Review shared files before approving
  access outside the backend workspace.
- Git branches and commits belong to the whole repository, even when your
  terminal is in one backend folder.

Commands marked `bash` use Git Bash on Windows. In PowerShell, use
`.\gradlew.bat` instead of `./gradlew` for Kotlin.

## Sessions

1. [See What Copilot Does](session1.md)
2. [Steer Before the Change](session2.md)
3. [Give Copilot Team Decisions](session3.md)
4. [Skills, Hooks, and a Sandbox](session4.md)
5. [Parallel Work and a Review Gate](session5.md)
6. [From Idea to Task List](session6.md)
7. [Connect and Limit an MCP Server](session7.md)
8. [One Task, the Whole Harness](session8.md)

## Language reference

All source paths below are relative to the chosen backend folder.

### C#

- Backend folder: `bookstore-cs/`
- Search method: `Search` in `src/Store/BookStore.cs`
- Store tests: `tests/BookStoreTests.cs`
- Routes: `src/Program.cs`
- Handler tests: `tests/HandlerTests.cs`

Start the backend:

```bash
dotnet run --project src
```

Run the book store tests:

```bash
dotnet test tests --filter FullyQualifiedName~BookStoreTests
```

### TypeScript

- Backend folder: `bookstore-ts/`
- Search function: `search` in `src/store/book.ts`
- Store tests: `tests/store/book.test.ts`
- Routes: `src/server.ts`
- Handler tests: `tests/handler/`

Start the backend:

```bash
bun run start
```

Run the book store tests:

```bash
bun test tests/store/book.test.ts
```

### Go

- Backend folder: `bookstore-go/`
- Search method: `Search` in `internal/store/book.go`
- Store tests: `internal/store/book_test.go`
- Routes: `main.go`
- Handler tests: `internal/handler/`

Start the backend:

```bash
go run .
```

Run the book store tests:

```bash
go test ./internal/store -run "^TestBook" -v
```

### Python

- Backend folder: `bookstore-py/`
- Search method: `search` in `bookstore/store/book.py`
- Store tests: `tests/store/test_book.py`
- Routes: `bookstore/server.py`
- Handler tests: `tests/handler/`

Start the backend:

```bash
uv run --no-project python main.py
```

Run the book store tests:

```bash
uv run --no-project python -m unittest tests.store.test_book -v
```

### Kotlin

- Backend folder: `bookstore-kt/`
- Search method: `search` in `src/main/kotlin/bookstore/store/BookStore.kt`
- Store tests: `src/test/kotlin/bookstore/store/BookStoreTest.kt`
- Routes: `src/main/kotlin/bookstore/Server.kt`
- Handler tests: `src/test/kotlin/bookstore/handler/`

Start the backend:

```bash
./gradlew run
```

Run the book store tests:

```bash
./gradlew test --tests "bookstore.store.BookStoreTest"
```
