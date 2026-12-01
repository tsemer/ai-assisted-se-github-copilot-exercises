using Microsoft.Data.Sqlite;

namespace Bookstore.Store;

public sealed class Database(string path)
{
    private readonly string connectionString = new SqliteConnectionStringBuilder
    {
        DataSource = path,
        ForeignKeys = false,
        Pooling = false
    }.ToString();

    public SqliteConnection Open()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    public void Initialize(bool reseed = false)
    {
        using var db = Open();
        using var transaction = db.BeginTransaction();
        using var command = db.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS authors (
                id INTEGER PRIMARY KEY AUTOINCREMENT, name TEXT NOT NULL, bio TEXT NOT NULL DEFAULT ''
            );
            CREATE TABLE IF NOT EXISTS books (
                id INTEGER PRIMARY KEY AUTOINCREMENT, title TEXT NOT NULL,
                author_id INTEGER NOT NULL REFERENCES authors(id), isbn TEXT NOT NULL DEFAULT '',
                year INTEGER NOT NULL DEFAULT 0, created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
            );
            CREATE TABLE IF NOT EXISTS reviews (
                id INTEGER PRIMARY KEY AUTOINCREMENT, book_id INTEGER NOT NULL REFERENCES books(id),
                rating INTEGER NOT NULL, review_text TEXT NOT NULL DEFAULT '',
                created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
            );
            """;
        command.ExecuteNonQuery();
        if (reseed)
        {
            command.CommandText = "DELETE FROM reviews; DELETE FROM books; DELETE FROM authors;";
            command.ExecuteNonQuery();
        }
        command.CommandText = "SELECT COUNT(*) FROM authors";
        if ((long)command.ExecuteScalar()! == 0)
            Seed.Run(db, transaction);
        transaction.Commit();
    }
}
