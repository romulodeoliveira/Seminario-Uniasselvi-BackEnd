using Microsoft.OpenApi;
using Seminario.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// >>> Documentação da API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1",
        new OpenApiInfo
        {
            Title = "API Geradora de Dados",
            Description = "API desenvolvida para a disciplina Imersão Profissional: Implementação de uma Aplicação", 
            Version = "v1",
            Contact = new OpenApiContact()
            {
                Name = "Romulo de Oliveira",
                Email = "devromulodeoliveira@gmail.com",
                Url = new Uri("https://github.com/romulodeoliveira"),
            },
        });
});

// >>> Configuração de solicitações HTTP
builder.Services.AddCors();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Seminario v1");
    });
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

// >>> Registrando os endpoints
var cpfEndpoints = new CpfEndpoints();
cpfEndpoints.RegisterEndpoints(app);

var cnhEndpoints = new CnhEndpoints();
cnhEndpoints.RegisterEndpoints(app);

var cnpjEndpoints = new CnpjEndpoints();
cnpjEndpoints.RegisterEndpoints(app);

var rgEndpoints = new RgEndpoints();
rgEndpoints.RegisterEndpoints(app);

var placaEndpoints = new PlacaEndpoints();
placaEndpoints.RegisterEndpoints(app);

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
