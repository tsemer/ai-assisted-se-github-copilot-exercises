using Bookstore.Store;

namespace Bookstore.Handler;

public static class ReviewHandler
{
    public static IResult ListReviews(string id, ReviewStore reviews)
    {
        if (!long.TryParse(id, out var bookId)) return Errors.InvalidId("invalid book id");
        return Results.Ok(reviews.ListByBook(bookId));
    }

    public static IResult CreateReview(string id, CreateReviewRequest request, ReviewStore reviews)
    {
        if (!long.TryParse(id, out var bookId)) return Errors.InvalidId("invalid book id");
        var review = reviews.Create(bookId, request);
        return review is null
            ? Errors.NotFound("book not found")
            : Results.Json(review, statusCode: 201);
    }
}
