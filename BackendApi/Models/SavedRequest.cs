using System;
using System.ComponentModel.DataAnnotations;

namespace BackendApi.Models;

public record SavedRequest
{
    public required string Id {get;set;} = Guid.NewGuid().ToString();
    [Required] public required string Npi {get;init;}
    [Required] public required string UserId {get;init;}

    [MaxLength(500)] public string UserNote {get;init;} = "";
}

public record UpdateRequest
{
    [MaxLength(500)] public string UserNote {get;init;} = "";
}