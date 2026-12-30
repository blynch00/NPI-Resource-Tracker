using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace BackendApi.Models;

[Table("providers")]
[Index(nameof(LastName), nameof(State), Name = "ix_providers_last_name_state")]
public class Provider
{
    [Key]
    [Column("npi")]
    public required string Npi { get; init; }

    [Column("first_name")]
    public string? FirstName { get; init; }

    [Column("last_name")]
    public required string LastName { get; init; }

    [Column("credential")]
    public string? Credential { get; init; }

    [Column("taxonomy_code")]
    public string? TaxonomyCode { get; init; }

    [Column("specialty")]
    public string? Specialty { get; init; }

    [Column("city")]
    public string? City { get; init; }

    [Column("state")]
    public string? State { get; init; }

    [Column("postal_code")]
    public string? PostalCode { get; init; }

    [Column("phone")]
    public string? Phone { get; init; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }
}