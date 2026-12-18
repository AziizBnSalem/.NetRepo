using Microsoft.AspNetCore.Mvc;

namespace Library.Endpoints;

internal static class ProblemResponses
{
    public static IResult NotFound(string detail) =>
        Results.Json(
            new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not Found",
                Detail = detail
            },
            contentType: "application/problem+json",
            statusCode: StatusCodes.Status404NotFound);
}
