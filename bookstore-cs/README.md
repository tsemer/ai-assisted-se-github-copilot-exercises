# BookStore API (C# / .NET)

A deliberately simple ASP.NET Core REST API with SQLite, matching the other
BookStore backends. It manages books, authors, and reviews and includes
intentional issues for the training exercises. Requires the .NET 10 SDK.

Run from this folder:

```bash
dotnet run --project src
dotnet run --project src -- --seed
dotnet test tests
```

The server listens on `http://localhost:8080`. It creates `store.db` and
seeds it when the authors table is empty. `--seed` clears and reseeds it.
The review validation test intentionally fails on the unmodified project.

Please read [preparation.md](preparation.md).
