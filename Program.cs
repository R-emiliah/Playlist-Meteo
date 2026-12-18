using Microsoft.EntityFrameworkCore;
using Playlist_meteo.Data;
using Pomelo.EntityFrameworkCore.MySql;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

using Playlist_meteo.Services;
using Playlist_meteo.Models;

var builder = WebApplication.CreateBuilder(args);

// builder est créé
builder.Services.AddRazorPages();

// Branchement de la base
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<PlaylistDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// builder.Services.AddDefaultIdentity<ApplicationUser>()
//     .AddEntityFrameworkStores<PlaylistDbContext>();

builder.Services.AddDefaultIdentity<ApplicationUser>(options => {
    options.SignIn.RequireConfirmedAccount = true;
})
.AddEntityFrameworkStores<PlaylistDbContext>();

// Meteo Service 
builder.Services.AddHttpClient<MeteoService>();

// deezer service
builder.Services.AddHttpClient<DeezerService>();

builder.Services.AddScoped<AmbianceService>();

builder.Services.AddTransient<IEmailSender, EmailSender>();

// Création de l'app
var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();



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
