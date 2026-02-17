using Microsoft.AspNetCore.Mvc;
using ShortURL.DTOs;
using ShortURL.Context;
using Microsoft.EntityFrameworkCore;
using ShortURL.Interfaces;
using ShortURL.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string connectionString = builder.Configuration.GetConnectionString("Default") ?? "placeholderconnectionstring";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

builder.Services.AddScoped<IUrlInterface, UrlService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/shorten", async ([FromBody] NewUrlDTO urlDTO, [FromServices] IUrlInterface _service) =>
{
    var res = await _service.UploadUrl(urlDTO);

    if (res is null)
    {
        return Results.BadRequest();
    }

    return Results.Created($"/shorten/{res.ShortCode}", res);
});

app.MapGet("/shorten/{code}", async (string code, [FromServices] IUrlInterface _service) =>
{
    var dto = await _service.GetUrl(code);

    if (dto is null)
    {
        return Results.BadRequest();
    }

    return Results.Redirect(dto.Url);
});

app.MapPut("/shorten/{code}", async ([FromBody] NewUrlDTO dto, string code, [FromServices] IUrlInterface _service) =>
{
    var res = await _service.UpdateUrl(dto, code);

    if (!res)
    {
        return Results.BadRequest();
    }

    return Results.Ok();

});

app.MapDelete("/shorten/{code}", async (string code, [FromServices] IUrlInterface _service) =>
{
    var res = await _service.DeleteUrl(code);

    if (!res)
    {
        return Results.NotFound();
    }

    return Results.NoContent();
});

app.MapGet("/shorten/{code}/stats", async (string code, [FromServices] IUrlInterface _service) =>
{
    var dto = await _service.GetUrlStats(code);

    if (dto is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(dto);
});


app.Run();
