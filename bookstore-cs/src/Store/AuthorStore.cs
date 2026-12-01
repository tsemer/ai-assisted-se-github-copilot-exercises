using Microsoft.Data.Sqlite;

namespace Bookstore.Store;

public sealed class AuthorStore(Database database)
{
    internal static Author Read(SqliteDataReader row) => new(row.GetInt64(0), row.GetString(1), row.GetString(2));

    public List<Author> List()
    {
        using var db = database.Open();
        using var command = db.CreateCommand();
        command.CommandText = "SELECT id, name, bio FROM authors";
        using var rows = command.ExecuteReader();
        var authors = new List<Author>();
        while (rows.Read()) authors.Add(Read(rows));
        return authors;
    }

    public Author? Get(long id)
    {
        using var db = database.Open();
        using var command = db.CreateCommand();
        command.CommandText = "SELECT id, name, bio FROM authors WHERE id = $id";
        command.Parameters.AddWithValue("$id", id);
        using var row = command.ExecuteReader();
        return row.Read() ? Read(row) : null;
    }

    public Author Create(string name, string bio)
    {
        using var db = database.Open();
        using var command = db.CreateCommand();
        command.CommandText = "INSERT INTO authors (name, bio) VALUES ($name, $bio); SELECT last_insert_rowid();";
        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$bio", bio);
        var id = (long)command.ExecuteScalar()!;
        return Get(id) ?? throw new InvalidOperationException("Created author not found.");
    }

    public List<Book> BooksByAuthor(long id)
    {
        using var db = database.Open();
        using var command = db.CreateCommand();
        command.CommandText = "SELECT id, title, author_id, isbn, year, created_at FROM books WHERE author_id = $id";
        command.Parameters.AddWithValue("$id", id);
        using var rows = command.ExecuteReader();
        var books = new List<Book>();
        while (rows.Read()) books.Add(BookStore.Read(rows));
        return books;
    }
}
