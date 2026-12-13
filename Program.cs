using music_hub.Data;
using music_hub.Models;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;


Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MusicHubContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexaoPadrao"))
);


builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";

        options.AccessDeniedPath = "/Login/AcessoNegado";

        options.ExpireTimeSpan = TimeSpan.FromHours(2);

        options.SlidingExpiration = true;


        // Verifica se o usuário continua ativo.
        options.Events.OnValidatePrincipal = async context =>
        {
            var idUsuarioTexto = context.Principal?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            bool usuarioAtivo = false;

            if (int.TryParse(idUsuarioTexto, out int idUsuario))
            {
                var banco = context.HttpContext.RequestServices
                    .GetRequiredService<MusicHubContext>();

                usuarioAtivo = await banco.Usuario.AnyAsync(u =>
                    u.IdUsuario == idUsuario && !u.Excluido);
            }

            // Se estiver inativo, invalida a autenticação.
            if (!usuarioAtivo)
            {
                context.RejectPrincipal();

                await context.HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme
                );
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

var app = builder.Build();

// var hasher = new PasswordHasher<Usuario>();

// var usuario = new Usuario();

// string hash = hasher.HashPassword(usuario, "admin123");

// Console.WriteLine("HASH GERADO: " + hash);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "perfil",
    pattern: "Perfil/{id:int}",
    defaults: new { controller = "Perfil", action = "Index" }
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}")
    .WithStaticAssets();
app.Run();

/*
 
Colaboradores:

Kevin Silva Lima : https://github.com/KevinNipinho




*/