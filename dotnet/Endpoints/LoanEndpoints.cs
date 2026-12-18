using Library.Domain;
using Library.Services;

namespace Library.Endpoints;

public static class LoanEndpoints
{
    public static IEndpointRouteBuilder MapLoans(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/loans").WithTags("Loans");
        group.MapPost("/", (NewLoan request, LoanService loans) =>
        {
            var loan = loans.Borrow(request.BookId, request.MemberId);
            return Results.Created($"/api/loans/{loan.Id}", loan);
        });
        group.MapPost("/{id:long}/return", (long id, LoanService loans) =>
            Results.Ok(loans.GiveBack(id)));
        return app;
    }
}
