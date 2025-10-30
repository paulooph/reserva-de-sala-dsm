using Microsoft.EntityFrameworkCore;
using reserva_de_sala_dsm.Data;
using reserva_de_sala_dsm.Interfaces;
using reserva_de_sala_dsm.Repositories;
using reserva_de_sala_dsm.Services;
using reserva_de_sala_dsm.Services.Strategy;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<BancoContext>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<ISalaRepository, SalaRepository>();

builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<ISalaService, SalaService>();

builder.Services.AddScoped<IReservaRepository, ReservaRepository>();

builder.Services.AddScoped<ValidadorDeReservaCapacidade>();
builder.Services.AddScoped<ValidadorDeReservaHorario>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
