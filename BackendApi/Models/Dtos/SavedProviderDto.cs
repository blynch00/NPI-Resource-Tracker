namespace BackendApi.Models;

public record SavedProviderDto
{
    public required int Id { get; init; }
    public required DateTime SavedAt { get; init; }
    public required ProviderDto Provider { get; init; }
}