using CleanArchitectureRestaurant.API.Exceptions;
using CleanArchitectureRestaurant.Application.Interfaces;
using CleanArchitectureRestaurant.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

#region Registreer de Exception handler in de DI-container
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
#endregion

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

# region Add the restaurants objects into the Database before the app is up and running.
var scope = app.Services.CreateScope();
// Gets all the methods from the IRestaurantSeeder interface.
var seeder = scope.ServiceProvider.GetRequiredService<IRestaurantSeeder>();
// Execute the Seed method to save restaurants into the Database.
await seeder.Seed();
#endregion

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

#region Middleware aan de pijplijn toevoegen
app.UseExceptionHandler();
#endregion

app.MapControllers();

app.Run();
