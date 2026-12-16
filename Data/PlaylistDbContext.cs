using Microsoft.EntityFrameworkCore;
using Playlist_meteo.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Playlist_meteo.Data;

public class PlaylistDbContext : IdentityDbContext<ApplicationUser>{
    // Le constructeur : c'est par ici qu'EF reçoit la connexion MySQL.
    public PlaylistDbContext(DbContextOptions<PlaylistDbContext> options)
        : base(options)
    {
    }

//tables dont chaque ligne est <>
    public DbSet<MeteoDuJour> MeteosDuJour { get; set; }
    public DbSet<Ambiance> Ambiances { get; set; }
    public DbSet<PlaylistDuJour> Playlists { get; set; }
    public DbSet<Morceau> Morceaux { get; set; }
    public DbSet<Favori> Favoris { get; set; }
}