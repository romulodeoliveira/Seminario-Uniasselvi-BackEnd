namespace Seminario.Endpoints;

public class RgEndpoints
{
    public void RegisterEndpoints(WebApplication app)
    {
        var rg = app.MapGroup("/api/rg");
        
        rg.MapGet("/ola-mundo", () => 
            "Olá Mundo!")
            .WithTags("RG")
            .WithName("HelloWorldRG");
    }
}