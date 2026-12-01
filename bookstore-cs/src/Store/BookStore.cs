using Microsoft.Data.Sqlite;

namespace Bookstore.Store;

public sealed class BookStore(Database database, AuthorStore authors)
{
    internal static Book Read(SqliteDataReader row) =>
        new(row.GetInt64(0), row.GetString(1), row.GetInt64(2), row.GetString(3), row.GetInt32(4), row.GetString(5));

    public List<BookWithAuthor> Search(string query)
    {
        using var db = database.Open();
        using var command = db.CreateCommand();
        command.CommandText = "SELECT id, title, author_id, isbn, year, created_at FROM books WHERE title LIKE $query";
        command.Parameters.AddWithValue("$query", $"%{query}%");
        using var rows = command.ExecuteReader();
        var results = new List<BookWithAuthor>();
        while (rows.Read())
        {
            var book = Read(rows);
            results.Add(new BookWithAuthor(book, authors.Get(book.AuthorId)));
        }
        return results;
    }

    public List<Book> List(int limit, long offset)
    {
        using var db = database.Open();
        using var command = db.CreateCommand();
        command.CommandText = "SELECT id, title, author_id, isbn, year, created_at FROM books LIMIT $limit OFFSET $offset";
        command.Parameters.AddWithValue("$limit", limit);
        command.Parameters.AddWithValue("$offset", offset);
        using var rows = command.ExecuteReader();
        var books = new List<Book>();
        while (rows.Read()) books.Add(Read(rows));
        return books;
    }

    public Book? Get(long id)
    {
        using var db = database.Open();
        using var command = db.CreateCommand();
        command.CommandText = "SELECT id, title, author_id, isbn, year, created_at FROM books WHERE id = $id";
        command.Parameters.AddWithValue("$id", id);
        using var row = command.ExecuteReader();
        return row.Read() ? Read(row) : null;
    }

    public Book Create(CreateBookRequest book)
    {
        using var db = database.Open();
        using var command = db.CreateCommand();
        command.CommandText = """
            INSERT INTO books (title, author_id, isbn, year) VALUES ($title, $author, $isbn, $year);
            SELECT last_insert_rowid();
            """;
        command.Parameters.AddWithValue("$title", book.Title);
        command.Parameters.AddWithValue("$author", book.AuthorId);
        command.Parameters.AddWithValue("$isbn", book.Isbn);
        command.Parameters.AddWithValue("$year", book.Year);
        var id = (long)command.ExecuteScalar()!;
        return Get(id) ?? throw new InvalidOperationException("Created book not found.");
    }

    public void Delete(long id)
    {
        using var db = database.Open();
        using var command = db.CreateCommand();
        command.CommandText = "DELETE FROM books WHERE id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}
