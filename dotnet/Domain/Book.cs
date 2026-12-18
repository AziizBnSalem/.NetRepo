using System.ComponentModel.DataAnnotations;

namespace Library.Domain;

public record Book(long Id, string Title, string Author, string Isbn, bool Available);

public record NewBook(
    [property: Required]
    [property: StringLength(200, MinimumLength = 1)]
    [property: RegularExpression(@".*\S.*", ErrorMessage = "Title cannot be blank")]
    string Title,
    [property: Required]
    string Author,
    [property: Required]
    [property: RegularExpression(@"^\d{13}$", ErrorMessage = "ISBN must be exactly 13 digits")]
    string Isbn);
