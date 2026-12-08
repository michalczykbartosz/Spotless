using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Spotless.Api.Data;

using Spotless.Api.Modules.Access;
using Spotless.Api.Modules.Search;
using Spotless.Api.Modules.Support;
using Spotless.Api.Modules.Companies;
using Spotless.Api.Modules.Owners;

var builder = WebApplication.CreateBuilder(args);

// Baza danych: PostgreSQL + PostGIS
builder.Services.AddDbContext<SpotlessDbContext>((sp, options) =>
    options.UseNpgsql(
            builder.Configuration.GetConnectionString("Default"),
            npgsql => npgsql.UseNetTopologySuite())
        .AddInterceptors(sp.GetRequiredService<EntryEventAppendOnlyInterceptor>()));

builder.Services.AddAccessModule(builder.Configuration);

// TODO: logowanie i role (notatka 19.11)

// Moduły
builder.Services.AddSearchModule();                          // Osoba 1 – Wiktor
builder.Services.AddSupportModule(builder.Configuration);   // Osoba 5 – Mateusz
builder.Services.AddCompaniesModule(builder.Configuration); // Osoba 3 – Oskar
builder.Services.AddOwnersModule(builder.Configuration);    // Osoba 2 – Adrian

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // W trybie dev baza sama aktualizuje się do najnowszej migracji przy starcie.
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<SpotlessDbContext>().Database.Migrate();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
