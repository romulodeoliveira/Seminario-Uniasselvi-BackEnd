namespace Seminario.Endpoints;

public class CnhEndpoints
{
    public void RegisterEndpoints(WebApplication app)
    {
        var cnh = app.MapGroup("/api/cnh");
        
        cnh.MapGet("/ola-mundo", () => 
            "Olá Mundo!")
            .WithTags("CNH")
            .WithName("HelloWorldCNH");
    }
}