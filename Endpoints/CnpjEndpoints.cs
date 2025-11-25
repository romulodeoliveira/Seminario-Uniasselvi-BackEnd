namespace Seminario.Endpoints;

public class CnpjEndpoints
{
    public void RegisterEndpoints(WebApplication app)
    {
        var cnpj = app.MapGroup("/api/cnpj");
        
        cnpj.MapGet("/ola-mundo", () => 
            "Olá Mundo!")
            .WithTags("CNPJ")
            .WithName("HelloWorldCNPJ");
    }
}