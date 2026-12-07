using System;
using System.ComponentModel.DataAnnotations;

namespace BackendApi.Models;

public record SavedRequest
{
    [Required] public required string Npi {get;init;}
    [Required] public required string UserId {get;init;}

    [MaxLength(500)] public string UserNote {get;init;} = "";
}

public record UpdateRequest
{
    [MaxLength(500)] public string UserNote {get;init;} = "";
}