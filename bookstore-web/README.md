# BookStore Web

This folder is an intentionally empty frontend for the BookStore API.
[Session 6](../exercises/session6.md) uses Spec Kit to plan a frontend.
The web option in [Session 8](../exercises/session8.md) builds a small book
list from a fresh copy.

## Run the backend and web server

Start the backend from your chosen language folder using the
[shared language reference](../exercises/README.md#language-reference).
The backend listens on port 8080.

In another terminal, open `bookstore-web` and run:

```bash
npm ci
npm run dev
```

Open `http://localhost:5173`. Vite forwards `/api` requests to the backend.
The empty starting page is expected until you add an application.

## API and project rules

The API lists books at `GET /api/books` and returns a book and its author
at `GET /api/books/{id}`. Check response shapes and errors against your
running backend before relying on them.

Read `.specify/memory/constitution.md` before planning or implementing.
The constitution requires vanilla HTML, CSS, and JavaScript, and says
what a specification must cover before production code is written.

`specs-reference/` is a hand-written example, not the current API contract.
Do not treat an example claim as a substitute for an observed response.
Session 6 explains how to initialize Spec Kit in this folder and preserve
the constitution.
