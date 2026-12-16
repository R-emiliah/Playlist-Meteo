using Microsoft.EntityFrameworkCore;
using Playlist_meteo.Data;
using Pomelo.EntityFrameworkCore.MySql;

using Playlist_meteo.Services;

var builder = WebApplication.CreateBuilder(args);

// builder est créé
builder.Services.AddRazorPages();

// Branchement de la base
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<PlaylistDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Meteo Service 
builder.Services.AddHttpClient<MeteoService>();

// deezer service
builder.Services.AddHttpClient<DeezerService>();

builder.Services.AddScoped<AmbianceService>();

// Création de l'app
var app = builder.Build();



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
