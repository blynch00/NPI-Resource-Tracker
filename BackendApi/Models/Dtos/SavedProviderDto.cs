using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendApi.Models;

public record SavedProviderDto
{
    public required string Id { get; init; }
    public required string Npi { get; init; }
    public string? ProviderName { get; init; } 
    public string? UserId { get; init; }
    public required DateTime SavedAt { get; init; }
    public string? UserNote { get; init; }

}
