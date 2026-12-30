
using System.ComponentModel.DataAnnotations;

namespace BackendApi.Models;


public record SavedRequest
{
    [Required]
    public required string ProviderNpi { get; init; }

    public required int UserId {get; init;}
}

// will be used to add notes column to saved providers- for now, ignored
// public record UpdateRequest
// {
//     [MaxLength(500)] public string UserNote {get;init;} = "";
// }