using Microsoft.EntityFrameworkCore;
using Playlist_meteo.Data;
using Playlist_meteo.Models;

namespace Playlist_meteo.Services;

// choisit l'ambiance du jour à partir de la météo,

public class AmbianceService {
    private readonly PlaylistDbContext _context;

    public AmbianceService(PlaylistDbContext context) {
        _context = context;
    }

    // règle météo -> ambiance
    // Donne le nom et le mot-clé Deezer.
    public (string Nom, string MotCle) ChoisirAmbiance(int code, double temperature) {
        if (code is >= 95 and <= 99) return ("Intense", "rock electro");
        if (code is >= 51 and <= 67 || code is 80 or 82) return ("Calme", "acoustic chill");
        if (code is 45 or 48 || temperature < 15) return ("Doux", "piano jazz");
        if (code is 0 or 1) return ("Énergique", "pop dance");
        return ("Chill", "lofi indie");
    }

    // Trouve l'ambiance en base, par son nom. Exemple : "Calme".
    // Si elle n'existe pas encore, on la crée.
    public async Task<Ambiance> GetOuCreerAmbianceAsync(string nom, string motCle) {
        var ambiance = await _context.Ambiances
            .FirstOrDefaultAsync(a => a.Nom == nom);

        if (ambiance != null) return ambiance;

        ambiance = new Ambiance {
            Nom = nom,
            MotCleDeezer = motCle,
            Description = "Ambiance du jour selon la météo"
        };

        _context.Ambiances.Add(ambiance);
        await _context.SaveChangesAsync();
        return ambiance;
    }

    // Toutes les ambiances, pour les afficher dans une liste par exemple.
    public async Task<List<Ambiance>> GetAmbiancesAsync() {
        return await _context.Ambiances
            .OrderBy(a => a.Nom)
            .ToListAsync();
    }
}
