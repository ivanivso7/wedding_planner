using Microsoft.EntityFrameworkCore;
using Vjezbe2.Data;


var builder = WebApplication.CreateBuilder(args);

// Dodaj Web API kontrolere
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Ignoriraj kružne reference pri serijalizaciji u JSON
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
// OpenAPI/Swagger — dokumentacija API-ja
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Konekcija na bazu — isti connection string kao u glavnom projektu
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Swagger UI — dostupan na /swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers(); // Registriraj sve API Controllere

app.Run();
