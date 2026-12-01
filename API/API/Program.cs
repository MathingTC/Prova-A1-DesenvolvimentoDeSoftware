using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDataContext>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AcessoTotal", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseCors("AcessoTotal");
app.MapGet("/", () => "Matheus Teclak Camilo");

//ENDPOINTS DE CHAMADO
//GET: http://localhost:5000/api/chamado/listar
app.MapGet("/api/chamado/listar", ([FromServices] AppDataContext ctx) =>
{
    if (ctx.Chamados.Any())
    {
        return Results.Ok(ctx.Chamados.ToList());
    }
    return Results.NotFound("Nenhum chamado encontrado");
});

//POST: http://localhost:5000/api/chamado/cadastrar
app.MapPost("/api/chamado/cadastrar", ([FromServices] AppDataContext ctx, [FromBody] Chamado chamado) =>
{
    ctx.Chamados.Add(chamado);
    ctx.SaveChanges();
    return Results.Created("", chamado);
});

//PATCH: http://localhost:5000/api/chamado/alterar/{id}
app.MapPatch("/api/chamado/alterar/{id}", (
    [FromServices] AppDataContext ctx, 
    [FromRoute] int id, 
    [FromBody] Chamado chamadoAlterado) =>
{
    //Implementar a alteração do status do chamado

    Chamado? chamado = ctx.Chamados.Find(id);

    if(chamado is null)
    {
        return Results.NotFound("Chamado não encontrado");
    }

    //chamado.Descricao = chamadoAlterado.Descricao;
    /*if ()
    {
        chamado.Status = chamadoAlterado.Status;
    };*/
    
    chamado.Status = chamadoAlterado.Status;

    ctx.Chamados.Update(chamado);
    ctx.SaveChanges();
    return Results.Ok(chamado);

});

//GET: http://localhost:5000/api/chamado/naoresolvidos
app.MapGet("/api/chamado/naoresolvidos", (
    [FromServices] AppDataContext ctx, 
    [FromBody] Chamado chamado) =>//isso é o corpo????
{
    //Implementar a listagem dos chamados não resolvidos
    if(chamado.Status == "Aberto" && chamado.Status == "Em atendimento")
    {
        return Results.Ok(ctx.Chamados.ToList());
    };

    return Results.NotFound("Todos os chamados atendidos");

});

//GET: http://localhost:5000/api/chamado/resolvidos
app.MapGet("/api/chamado/resolvidos", (
    [FromServices] AppDataContext ctx,
    [FromBody] Chamado chamado) =>
{
    //Implementar a listagem dos chamados resolvidos
    if(chamado.Status == "Resolvido")
    {
        return Results.Ok(ctx.Chamados.ToList());
    };

    return Results.NotFound("Nenhum chamado fechado até o momento!");

});

app.Run();
