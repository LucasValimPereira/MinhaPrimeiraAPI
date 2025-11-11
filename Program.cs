//dotnet new webapi --name NomeDaMinhaApi
using MinhaPrimeiraAPI;

var builder = WebApplication.CreateBuilder(args);
//nome da lista de Tarefa é tarefas
List<Tarefa> tarefas = new List<Tarefa>();
int NextId = 1;
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
//metodo para retornar toda lista
//parametros para receber, vai retornar todas as tarefas
// Get all(retorna todas)
app.MapGet("/tarefas", () =>
{
    return Results.Ok(tarefas);//consulta e retornar a lista de tarefas
    //vai retornar tarefas
});
//GetId retornar pelo Id
app.MapGet("/tarefas/{id:int}", (int id) =>
{
    Tarefa encontrada = null;
    //percorre toda a lista
    for (int i = 0; i < tarefas.Count; i++)
    {
        if (tarefas[i].Id == id)
        {
            encontrada = tarefas[i];
            break;
        }
    }
    if (encontrada != null)
    {
        return Results.Ok(encontrada);
    }
    else
    {
        return Results.NotFound();
    }
});

//put
app.MapPut("/tarefas/{id}", (int id, Tarefa tarefaAtualizada) =>
{
    var tarefaExistente = tarefas.FirstOrDefault(t => t.Id == id);
    if (tarefaExistente is null)
    {
        return Results.NotFound();
    }
    tarefaExistente.Titulo = tarefaAtualizada.Titulo;
    tarefaExistente.Concluida = tarefaAtualizada.Concluida;
    return Results.Ok(tarefaExistente);
});

//Delete
app.MapDelete("/tarefas/{Id:int}", (int id) =>
{
    var encontrada = tarefas.FirstOrDefault(p => p.Id == id);
    if (encontrada == null)
    {
        return Results.NotFound();
    }
    else
    {
        tarefas.Remove(encontrada);
        return Results.NoContent();
    }
});
//Post create
app.MapPost("/tarefas", (Tarefa entrada) => //receber tarefa para fazer uma tarefa
{
    if (entrada.Titulo == null)
    {
        return Results.BadRequest(new {erro = "Bota o titulo."});
    } 
    Tarefa NovaTarefa = new Tarefa();//aqui ficou com erro não sei porque
    NovaTarefa.Id = NextId++;
    NovaTarefa.Titulo = entrada.Titulo;
    NovaTarefa.Concluida = entrada.Concluida;
    tarefas.Add(NovaTarefa);
    return Results.Created($"/tarefas/{NovaTarefa.Id}",
    NovaTarefa);
});


app.Run();

public record Tarefa
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public bool Concluida { get; set; }

}