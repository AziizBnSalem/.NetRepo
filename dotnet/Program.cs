using Library.Endpoints;
using Library.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IBookStore, InMemoryBookStore>();
builder.Services.AddSingleton<IMemberStore, InMemoryMemberStore>();
builder.Services.AddSingleton<ILoanStore, InMemoryLoanStore>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<LoanService>();
builder.Services.AddTransient<IRequestMarker, RequestMarker>();

builder.Services.AddValidation();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<LoanConflictHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.Use(async (context, next) =>
{
    var requestMarker = context.RequestServices.GetRequiredService<IRequestMarker>();
    var correlationId = context.Request.Headers["X-Correlation-Id"].FirstOrDefault()
        ?? Guid.NewGuid().ToString();
    context.Items["CorrelationId"] = correlationId;
    context.Response.OnStarting(() =>
    {
        context.Response.Headers["X-Correlation-Id"] = correlationId;
        return Task.CompletedTask;
    });
    app.Logger.LogInformation("{Method} {Path} correlation-id={CorrelationId} request-marker={RequestMarker}",
        context.Request.Method, context.Request.Path, correlationId, requestMarker.Id);
    await next();
});

app.MapGet("/api/hello", (string? name) => new Greeting($"Hello, {name ?? "world"}"));
app.MapBooks();
app.MapMembers();
app.MapLoans();

app.Run();

public record Greeting(string Message);

public partial class Program { }
