using System.Net;
using System.Net.Http.Json;
using Library.Domain;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Library.Tests;

public class ContractTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<Book> CreateBook(string title = "The Botany of Desire")
    {
        var response = await _client.PostAsJsonAsync("/api/books",
            new { title, author = "Michael Pollan", isbn = "9780375760396" });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Book>())!;
    }

    private async Task<Member> CreateMember()
    {
        var response = await _client.PostAsJsonAsync("/api/members",
            new { name = "Ada Lovelace", email = "ada@campus.edu" });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Member>())!;
    }

    [Fact]
    public async Task CreateValidBookReturns201AndLocation()
    {
        var response = await _client.PostAsJsonAsync("/api/books",
            new { title = "The Botany of Desire", author = "Michael Pollan", isbn = "9780375760396" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var book = await response.Content.ReadFromJsonAsync<Book>();
        Assert.Equal($"/api/books/{book!.Id}", response.Headers.Location?.ToString());
        Assert.True(book.Available);
    }

    [Fact]
    public async Task BlankTitleReturns400ProblemDetails()
    {
        var response = await _client.PostAsJsonAsync("/api/books",
            new { title = "", author = "x", isbn = "9780375760396" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("\"errors\"", body);
        Assert.Contains("Title", body);
    }

    [Fact]
    public async Task WhitespaceTitleReturns400ProblemDetails()
    {
        var response = await _client.PostAsJsonAsync("/api/books",
            new { title = "   ", author = "x", isbn = "9780375760396" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task WhitespaceAuthorReturns400ProblemDetails()
    {
        var response = await _client.PostAsJsonAsync("/api/books",
            new { title = "A book", author = " \t ", isbn = "9780375760396" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("\"errors\"", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task WhitespaceMemberNameReturns400ProblemDetails()
    {
        var response = await _client.PostAsJsonAsync("/api/members",
            new { name = " \t ", email = "ada@campus.edu" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("\"errors\"", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task UnknownIdReturns404ProblemDetails()
    {
        var response = await _client.GetAsync("/api/books/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task DeleteReturns204AndBookIsGone()
    {
        var book = await CreateBook();

        var response = await _client.DeleteAsync($"/api/books/{book.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/books/{book.Id}")).StatusCode);
    }

    [Fact]
    public async Task BorrowAvailableBookReturns201()
    {
        var book = await CreateBook();
        var member = await CreateMember();

        var response = await _client.PostAsJsonAsync("/api/loans",
            new { bookId = book.Id, memberId = member.Id });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var loan = await response.Content.ReadFromJsonAsync<Loan>();
        Assert.Equal(book.Id, loan!.BookId);
        Assert.Null(loan.ReturnedAt);
    }

    [Fact]
    public async Task BorrowSameBookTwiceReturns409()
    {
        var book = await CreateBook();
        var member = await CreateMember();
        await _client.PostAsJsonAsync("/api/loans", new { bookId = book.Id, memberId = member.Id });

        var response = await _client.PostAsJsonAsync("/api/loans",
            new { bookId = book.Id, memberId = member.Id });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task FourthLoanForMemberReturns409()
    {
        var member = await CreateMember();
        for (var i = 0; i < 3; i++)
        {
            var book = await CreateBook($"Book {i}");
            Assert.Equal(HttpStatusCode.Created,
                (await _client.PostAsJsonAsync("/api/loans",
                    new { bookId = book.Id, memberId = member.Id })).StatusCode);
        }
        var fourth = await CreateBook("Book 4");

        var response = await _client.PostAsJsonAsync("/api/loans",
            new { bookId = fourth.Id, memberId = member.Id });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task ReturnLoanReturns200AndBookIsAvailableAgain()
    {
        var book = await CreateBook();
        var member = await CreateMember();
        var borrowResponse = await _client.PostAsJsonAsync("/api/loans",
            new { bookId = book.Id, memberId = member.Id });
        var loan = await borrowResponse.Content.ReadFromJsonAsync<Loan>();

        var response = await _client.PostAsync($"/api/loans/{loan!.Id}/return", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var returned = await response.Content.ReadFromJsonAsync<Loan>();
        Assert.NotNull(returned!.ReturnedAt);
        var again = await _client.GetFromJsonAsync<Book>($"/api/books/{book.Id}");
        Assert.True(again!.Available);
    }
}
