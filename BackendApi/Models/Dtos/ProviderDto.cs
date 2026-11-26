namespace BackendApi.Models;


public record ProviderDto
{
    public required string NPI {get; init;}
    public required string FirstName {get;init;}
    public required string LastName {get; init;}
    public string? State {get; init;}
}