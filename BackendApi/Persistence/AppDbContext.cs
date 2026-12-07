using System;
using BackendApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Persistence;

public class AppDbContext(DbContextOptions options) : DbContext (options)
{
    public DbSet<Provider> Providers {get;set;} = null!;
    public DbSet<SavedProvider> SavedProviders {get;set;} = null!;
}
