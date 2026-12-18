using Library.Domain;
using Library.Services;

namespace Library.Endpoints;

public static class MemberEndpoints
{
    public static IEndpointRouteBuilder MapMembers(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/members").WithTags("Members");
        group.MapGet("/", (IMemberStore store) => store.All());
        group.MapPost("/", (NewMember member, IMemberStore store) =>
        {
            var created = store.Add(member);
            return Results.Created($"/api/members/{created.Id}", created);
        });
        return app;
    }
}
