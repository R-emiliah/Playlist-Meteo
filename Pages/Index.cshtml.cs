using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Playlist_meteo.Data;
using Playlist_meteo.Models;
using Playlist_meteo.Services;

namespace Playlist_meteo.Pages;

public class IndexModel : PageModel {
    private readonly MeteoService _meteo;
    private readonly AmbianceService _ambiance;
    private readonly DeezerService _deezer;
    private readonly PlaylistDbContext _context;

    public IndexModel(MeteoService meteo, AmbianceService ambiance, DeezerService deezer, PlaylistDbContext context) {
        _meteo = meteo;
        _ambiance = ambiance;
        _deezer = deezer;
        _context = context;
    }

    public double Temperature { get; set; }
    public double Precipitation { get; set; }
    public int CodeMeteo { get; set; }
    public string Ambiance { get; set; } = "";
    public string MotCle { get; set; } = "";
    public List<Morceau> Morceaux { get; set; } = new();
    public string? Recherche { get; set; }

    public async Task OnGetAsync(string? q) {
        Recherche = q;
        //meteo
        var meteo = await _meteo.GetMeteoAsync();
        Temperature = meteo.Temperature;
        Precipitation = meteo.Precipitation;
        CodeMeteo = meteo.CodeMeteo;

        // ambiance
        (Ambiance, MotCle) = _ambiance.ChoisirAmbiance(CodeMeteo, Temperature);

        // morceau
        if (string.IsNullOrWhiteSpace(q)) {
            Morceaux = await _deezer.RechercherMorceauxAsync(MotCle);

            await SauverPlaylistDuJourAsync();
        }
        else {
            Morceaux = await _deezer.RechercherMorceauxAsync(q);
        }
    }

    private async Task SauverPlaylistDuJourAsync() {
        var aujourdHui = DateOnly.FromDateTime(DateTime.Today);

        var existante = await _context.Playlists
            .FirstOrDefaultAsync(p => p.Date == aujourdHui);
        if (existante != null) return;

        // L'ambiance:on la trouve,on la crée si elle n'existe pas
        var ambianceBdd = await _ambiance.GetOuCreerAmbianceAsync(Ambiance, MotCle);

        // La météo du jour
        var meteoBdd = new MeteoDuJour {
            Date = aujourdHui,
            Ville = "Antananarivo",
            Temperature = Temperature,
            Precipitation = Precipitation,
            CodeMeteo = CodeMeteo
        };

        // La playlist du jour, avec ses morceaux.
        var playlist = new PlaylistDuJour {
            Date = aujourdHui,
            AmbianceId = ambianceBdd.Id,
            MeteoDuJour = meteoBdd,
            Morceaux = Morceaux.Select(m => new Morceau {
                Titre = m.Titre,
                Artiste = m.Artiste,
                Pochette = m.Pochette,
                LienDeezer = m.LienDeezer
            }).ToList()
        };

        _context.Playlists.Add(playlist);
        await _context.SaveChangesAsync();
    }
}
