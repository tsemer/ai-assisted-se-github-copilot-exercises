using Microsoft.Data.Sqlite;

namespace Bookstore.Store;

public sealed class ReviewStore(Database database)
{
    private static Review Read(SqliteDataReader row) =>
        new(row.GetInt64(0), row.GetInt64(1), row.GetInt32(2), row.GetString(3), row.GetString(4));

    public List<Review> ListByBook(long bookId)
    {
        using var db = database.Open();
        using var command = db.CreateCommand();
        command.CommandText = "SELECT id, book_id, rating, review_text, created_at FROM reviews WHERE book_id = $id";
        command.Parameters.AddWithValue("$id", bookId);
        using var rows = command.ExecuteReader();
        var reviews = new List<Review>();
        while (rows.Read()) reviews.Add(Read(rows));
        return reviews;
    }

    public Review? Create(long bookId, CreateReviewRequest review)
    {
        using var db = database.Open();
        using var command = db.CreateCommand();
        command.CommandText = """
            INSERT INTO reviews (book_id, rating, review_text)
            SELECT id, $rating, $text FROM books WHERE id = $id
            RETURNING id, book_id, rating, review_text, created_at
            """;
        command.Parameters.AddWithValue("$id", bookId);
        command.Parameters.AddWithValue("$rating", review.Rating);
        command.Parameters.AddWithValue("$text", review.ReviewText);
        using var row = command.ExecuteReader();
        return row.Read() ? Read(row) : null;
    }
}
