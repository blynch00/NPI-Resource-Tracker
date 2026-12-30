using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Models;

[Table("saved")]
[Index(nameof(UserId), nameof(ProviderNpi), IsUnique = true, Name = "ux_saved_user_provider")]
[Index(nameof(ProviderNpi), Name = "ix_saved_provider_npi")]
public class SavedProvider
{
    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Column("user_id")]
    public required int UserId { get; init; }

    [Column("provider_npi")]
    public required string ProviderNpi { get; init; }

    [ForeignKey(nameof(ProviderNpi))]
    public Provider Provider { get; set; } = null!;

    [Column("saved_at")]
    public DateTime SavedAt { get; init; } = DateTime.UtcNow;
}