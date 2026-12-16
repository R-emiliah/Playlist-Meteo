using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Playlist_meteo.Data;
using Playlist_meteo.Models;

namespace Playlist_meteo.Pages;

public class PlaylistModel : PageModel
{
    private readonly PlaylistDbContext _context;

    public PlaylistModel(PlaylistDbContext context)
    {
        _context = context;
    }

    // La playlist à afficher, chargée depuis MySQL
    public PlaylistDuJour? Playlist { get; set; }

    // On arrive ici avec /Playlist?id=1
    public async Task<IActionResult> OnGetAsync(int id)
    {
        Playlist = await _context.Playlists
            .Include(p => p.Ambiance)
            .Include(p => p.MeteoDuJour)
            .Include(p => p.Morceaux)
            .FirstOrDefaultAsync(p => p.Id == id);

        // Si l'id n'existe pas, on montre une page 404
        if (Playlist == null) return NotFound();

        return Page();
    }
}
