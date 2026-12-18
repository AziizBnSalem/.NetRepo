using System.ComponentModel.DataAnnotations;

namespace Library.Domain;

public record Member(long Id, string Name, string Email);

public record NewMember(
    [property: Required]
    [property: StringLength(100)]
    [property: RegularExpression(@"[\s\S]*\S[\s\S]*", ErrorMessage = "Name cannot be blank")]
    string Name,
    [property: Required]
    [property: EmailAddress]
    string Email);
