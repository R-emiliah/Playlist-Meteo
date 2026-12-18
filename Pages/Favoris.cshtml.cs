using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Playlist_meteo.Data;
using Playlist_meteo.Models;

namespace Playlist_meteo.Pages;

public class FavorisModel : PageModel {
    private readonly PlaylistDbContext _context;

    public FavorisModel(PlaylistDbContext context) {
        _context = context;
    }

    public List<Favori> Favoris { get; set; } = new();

    public async Task OnGetAsync() {
        Favoris = await _context.Favoris
            .Include(f => f.Morceau)
            .OrderByDescending(f => f.DateAjout)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAjouterAsync(int morceauId) {
        // Si le morceau est déjà en favori, on ne l'ajoute pas 2 fois.
        var existe = await _context.Favoris
            .AnyAsync(f => f.MorceauId == morceauId);
        if (!existe) {
            _context.Favoris.Add(new Favori{
                MorceauId = morceauId,
                DateAjout = DateTime.Now
            });
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("/Favoris");
    }

    // Bouton "Retirer" sur la page Favoris.
    // id : l'id du favori à enlever, pas l'id du morceau.
    public async Task<IActionResult> OnPostSupprimerAsync(int id) {
        var favori = await _context.Favoris
            .FirstOrDefaultAsync(f => f.Id == id);
        if (favori != null)
        {
            _context.Favoris.Remove(favori);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage();
    }
}
