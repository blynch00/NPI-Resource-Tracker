namespace BackendApi.Models;

public record ProviderDto
{
    public required string Npi { get; init; }
    public string? FirstName { get; init; }
    public required string LastName { get; init; }
    public string? Credential { get; init; }
    public string? TaxonomyCode { get; init; }
    public string? Specialty { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? PostalCode { get; init; }
    public string? Phone { get; init; }
}