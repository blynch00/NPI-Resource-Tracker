using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendApi.Models;

public class SavedProvider
{
    public string Id {get;set;} = Guid.NewGuid().ToString();

    [Required] [ForeignKey("Provider")]
    public required string Npi {get;set;}

    public Provider Provider{get;set;} = null!;

    [Required] public required string UserId {get;set;}
    public string? UserNote {get;set;}
    public DateTime SavedAt {get;set;} = DateTime.UtcNow;
}