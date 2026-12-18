using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Playlist_meteo.Data;
using Playlist_meteo.Models;

namespace Playlist_meteo.Pages;

public class HistoriqueModel : PageModel {
    private readonly PlaylistDbContext _context;

    public HistoriqueModel(PlaylistDbContext context) {
        _context = context;
    }

    // de la plus récente à la plus ancienne.
    public List<PlaylistDuJour> Playlists { get; set; } = new();

    public async Task OnGetAsync() {
        Playlists = await _context.Playlists
            .Include(p => p.Ambiance)
            .Include(p => p.MeteoDuJour)
            .Include(p => p.Morceaux)
            .OrderByDescending(p => p.Date)
            .ToListAsync();
    }
}
