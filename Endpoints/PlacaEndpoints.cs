namespace Seminario.Endpoints;

public class PlacaEndpoints
{
    public void RegisterEndpoints(WebApplication app)
    {
        var placa = app.MapGroup("/api/placa");
        
        placa.MapGet("/ola-mundo", () => 
            "Olá Mundo!")
            .WithTags("Placa")
            .WithName("HelloWorldPlaca");
    }
}