using System.ComponentModel.DataAnnotations;

namespace Library.Domain;

public record Member(long Id, string Name, string Email);

public record NewMember(
    [property: Required]
    [property: StringLength(100)]
    string Name,
    [property: Required]
    [property: EmailAddress]
    string Email);
