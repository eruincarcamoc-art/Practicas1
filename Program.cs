var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

var pedidos = new List<Pedido>

{
    new Pedido(1, "Ana", "Laptop", 2, 1500.00m),
    new Pedido(2, "Bruno", "Smartphone", 1, 800.00m),
    new Pedido(3, "Carla", "Tablet", 3, 400.00m),
};
app.MapGet("/api/pedidos", () => pedidos);
app.MapGet("/api/pedidos/{id:int}", (int id) =>
{
    var pedido = pedidos.FirstOrDefault(p => p.Id == id);
    if(pedido == null) return Results.NotFound();
    return Results.Ok(pedido);
});
app.MapGet("/api/pedidos/buscar/{nombre}", (string nombre) =>
{
    app.MapGet("/api/pedidos/buscar", (string nombre) =>
    pedidos.Where(p => p.Cliente.Contains(nombre, StringComparison.OrdinalIgnoreCase)));
});
app.MapPost("/api/pedidos", (Pedido nuevo) =>
{
    if (string.IsNullOrWhiteSpace(nuevo.Cliente) || nuevo.Precio <= 0)
        return Results.BadRequest("Datos inválidos");

    var id = pedidos.Count == 0 ? 1 : pedidos.Max(p => p.Id) + 1;
    var creado = nuevo with { Id = id };
    pedidos.Add(creado);
    return Results.Created($"/api/pedidos/{creado.Id}", creado);
});

app.Run();

record Pedido(int Id, string Cliente, string Producto, int Cantidad, decimal Precio);
