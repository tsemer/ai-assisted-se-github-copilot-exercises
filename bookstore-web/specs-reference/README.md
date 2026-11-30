# Reference spec — example for Session 6

Trainer note. This folder is **not** produced by Spec Kit. It was written by
hand in Spec Kit's file layout as an example of a specification. Facts about the API (paging starts at 1,
detail endpoints return an envelope, error bodies are `{"error": "..."}`)
were checked against `bookstore-ts` source and match all four backends.

Use the running backend to check the example before relying on its claims.
The example shows two possible design decisions:

1. Route registration for **both** pages lives in the foundation
   (`src/main.js` imports both page modules, which the foundation creates as
   stubs). Otherwise both stories must edit `main.js`, which breaks
   constitution principle IV.
2. Each story owns exactly one file under `src/pages/`.
