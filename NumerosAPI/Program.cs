using Dapper;
using Repository.Infrastructure;
using Repository.Interfaces;
using Repository.Repositories;
using Scalar.AspNetCore;

// Registrar TypeHandlers para Dapper
SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());

var builder = WebApplication.CreateBuilder(args);

// --- Servicios ---
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Conversor para DateOnly en JSON
        options.JsonSerializerOptions.Converters.Add(new DateOnlyJsonConverter());
    });

builder.Services.AddOpenApi();

// Inyección de dependencias
builder.Services.AddSingleton<IDapperHelper,                DapperHelper>();
builder.Services.AddScoped<IUsuarioRepository,              UsuarioRepository>();
builder.Services.AddScoped<IHabitoRepository,               HabitoRepository>();
builder.Services.AddScoped<IRegistroHabitoRepository,       RegistroHabitoRepository>();
builder.Services.AddScoped<IEstadisticaHabitoRepository,    EstadisticaHabitoRepository>();

var app = builder.Build();

// --- Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "Habitos API";
        options.Theme = ScalarTheme.BluePlanet;
    });
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();