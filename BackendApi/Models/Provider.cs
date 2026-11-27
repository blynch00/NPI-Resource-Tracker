using System.ComponentModel.DataAnnotations;

namespace BackendApi.Models;

public class Provider
{
    [Key]
    public required string  Npi {get;set;}
    public required string  FirstName {get;set;}
    public  required string  LastName {get;set;}
    public required string State {get;set;}
}