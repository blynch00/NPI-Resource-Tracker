using BackendApi.Application.Providers.Queries;
using BackendApi.Persistence;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddMediatR(x => x.RegisterServicesFromAssemblyContaining<GetProviderList.Handler>());
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference( options =>
    {
    options.HideModels = true;
    });
}

app.UseHttpsRedirection();


app.MapControllers();

// Create Scope for database, then fill with seed data
using (var scope = app.Services.CreateScope()){
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();
        await DbInit.SeedData(context);
    }
    catch (Exception x) 
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(x,  "An Error Occured During Migration");
        Console.WriteLine(x);
    }
}
app.Run();
