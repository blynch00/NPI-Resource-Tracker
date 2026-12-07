using System;
using BackendApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Persistence;

public class AppDbContext(DbContextOptions options) : DbContext (options)
{
    public required DbSet<Provider> Providers {get;set;}
    public required DbSet<SavedProvider> SavedProviders {get;set;}
}
