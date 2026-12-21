using App.Models;
using Microsoft.AspNetCore.Mvc;
using VendaERP.Core;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<DBSettings>(builder.Configuration.GetSection("MongoConnection"));

builder.Services.AddSingleton<DBAccess>();

// Modo de exemplo: só em desenvolvimento e com DADOS_DE_EXEMPLO=1
var modoExemplo = builder.Environment.IsDevelopment()
    && Environment.GetEnvironmentVariable("DADOS_DE_EXEMPLO") == "1";

if (modoExemplo)
    builder.Services.AddSingleton<IGuardaChegada, GuardaEmMemoria>();
else
    builder.Services.AddSingleton<IGuardaChegada, GuardaNoBanco>();

// Add services to the container.
builder.Services.AddControllersWithViews(opcoes =>
{
    // A prévia do VS Code não manda cookie, então no modo de exemplo não há antiforgery.
    if (!modoExemplo)
        opcoes.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(erro => erro.Run(contexto =>
    {
        contexto.Response.ContentType = "text/plain; charset=utf-8";
        return contexto.Response.WriteAsync("Algo deu errado. Volte e tente de novo.");
    }));
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Chegada}/{action=Index}/{id?}");

app.Run();
