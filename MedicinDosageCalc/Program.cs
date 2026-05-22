using MedicinDosageCalc.Models;
using MedicinDosageCalc.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Registrer service så den kan bruges overalt i appen
builder.Services.AddScoped<DosageCalculatorService>();

// Swagger - giver en webside - teste API'en fra
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(); // Tilgængelig på /swagger når appen kører

// POST /api/dosage  - eneste API endpoint ind til videre
app.MapPost("/api/dosage", (DosageRequest request, DosageCalculatorService service) =>
{
    try
    {
        var result = service.CalculateDose(request.Medication, request.WeightKg, request.AgeYears);
        return Results.Ok(result); // HTTP 200 med resultat
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message }); // HTTP 400 ved fejl
    }
});

// Virkede ikke på egen computer, så hardcodet URL for at kunne teste API'en i Swagger
app.Urls.Add("http://localhost:5050");

app.Run();