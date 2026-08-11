using System.Net;
using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using GenesisDb.Data;
using GenesisDb.Filters;
using GenesisDb.Models;
using GenesisDb.Repositories.Implementation;
using GenesisDb.Repositories.Interface;
using GenesisDb.Services.Implementation;
using GenesisDb.Services.Interface;
using GenesisDb.Utils;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<GenesisDbContext>(options =>
    options.UseSqlServer(connectionString));


// Adding repositories ...
builder.Services.AddScoped<IAdresseRepository, AdresseRepository>();
builder.Services.AddScoped<ICategorieRepository, CategorieRepository>();
builder.Services.AddScoped<IParticiperRepository, ParticiperRepository>();
builder.Services.AddScoped<IPasseportRepository, PasseportRepository>();
builder.Services.AddScoped<IPersonneRepository, PersonneRepository>();
builder.Services.AddScoped<IProjetRepository, ProjetRepository>();
builder.Services.AddScoped<IVueParticipationProjetRepository, VueParticipationProjetRepository>();
builder.Services.AddScoped<IVuePersonnesAdresseRepository, VuePersonnesAdresseRepository>();
builder.Services.AddScoped<IVuePersonnesPasseportRepository, VuePersonnesPasseportRepository>();

// Adding services ...
builder.Services.AddScoped<IAdresseService, AdresseService>();
builder.Services.AddScoped<ICategorieService, CategorieService>();
builder.Services.AddScoped<IParticiperService, ParticiperService>();
builder.Services.AddScoped<IPasseportService, PasseportService>();
builder.Services.AddScoped<IPersonneService, PersonneService>();
builder.Services.AddScoped<IProjetService, ProjetService>();
builder.Services.AddScoped<IVueParticipationProjetService, VueParticipationProjetService>();
builder.Services.AddScoped<IVuePersonnesAdresseService, VuePersonnesAdresseService>();
builder.Services.AddScoped<IVuePersonnesPasseportService, VuePersonnesPasseportService>();

// Adding controllers ...
builder.Services.AddControllersWithViews(options =>
{
    // Adding the global exception filter to all controllers
    options.Filters.Add<GlobalExceptionFilter>();
});

builder.Services.AddScoped<EntityUtils>();  

var app = builder.Build();

app.UseStatusCodePagesWithReExecute("/Error/{0}");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error/500");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();


app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
pattern: "{controller=Adresse}/{action=Index}/{id?}");

app.Run();
