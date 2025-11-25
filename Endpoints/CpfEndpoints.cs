using Seminario.Handlers;

namespace Seminario.Endpoints;

public class CpfEndpoints
{
    public void RegisterEndpoints(WebApplication app)
    {
        var cpf = app.MapGroup("/api/cpf");
        
        cpf.MapGet("/ola-mundo", () => 
            "Olá Mundo!")
            .WithTags("CPF")
            .WithName("HelloWorldCPF");

        
        cpf.MapGet("/generator", (bool convertToFormatted) =>
            {
                var handler = new CpfHandler();
                var result = handler.GenerateHandle(convertToFormatted);
                return Results.Ok(result);
            })
            .WithTags("CPF")
            .WithName("GenerateCPF");

        cpf.MapGet("/valid", (string request) =>
            {
                var handler = new CpfHandler();
                var result = handler.ValidateHandle(request);
                return Results.Ok(result);
            })
            .WithTags("CPF")
            .WithName("ValidateCPF");
    }
}