using Library.Domain;
using Library.Services;

namespace Library.Endpoints;

public static class BookEndpoints
{
    public static IEndpointRouteBuilder MapBooks(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/books").WithTags("Books");
        group.MapGet("/", (IBookStore store) => store.All());
        group.MapGet("/{id:long}", (long id, IBookStore store) =>
            store.Find(id) is { } book ? Results.Ok(book) : ProblemResponses.NotFound($"Book {id} not found"));
        group.MapPost("/", (NewBook book, IBookStore store) =>
        {
            var created = store.Add(book);
            return Results.Created($"/api/books/{created.Id}", created);
        });
        group.MapPut("/{id:long}", (long id, NewBook book, IBookStore store) =>
        {
            if (store.Find(id) is not { } existing)
                return ProblemResponses.NotFound($"Book {id} not found");
            var updated = store.Save(existing with
            {
                Title = book.Title,
                Author = book.Author,
                Isbn = book.Isbn
            });
            return Results.Ok(updated);
        });
        group.MapDelete("/{id:long}", (long id, IBookStore store) =>
            store.Delete(id) ? Results.NoContent() : ProblemResponses.NotFound($"Book {id} not found"));
        return app;
    }
}
