using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Playlist_meteo.Data;
using Playlist_meteo.Models;

namespace Playlist_meteo.Pages;

public class RechercheModel : PageModel {
    private readonly PlaylistDbContext _context;

    public RechercheModel(PlaylistDbContext context) {
        _context = context;
    }

    [BindProperty(SupportsGet = true)]
    public DateTime? DateRecherchee { get; set; }
    public PlaylistDuJour? Resultat { get; set; }

    public async Task OnGetAsync() {
        if (DateRecherchee == null) return;

        var date = DateOnly.FromDateTime(DateRecherchee.Value);
        Resultat = await _context.Playlists
            .Include(p => p.Ambiance)
            .Include(p => p.MeteoDuJour)
            .Include(p => p.Morceaux)
            .FirstOrDefaultAsync(p => p.Date == date);
    }
}
