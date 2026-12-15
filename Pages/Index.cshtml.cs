using Microsoft.AspNetCore.Mvc.RazorPages;
using Playlist_meteo.Models;
using Playlist_meteo.Services;

namespace Playlist_meteo.Pages;

public class IndexModel : PageModel {
    private readonly MeteoService _meteo;

    public IndexModel(MeteoService meteo) {
        _meteo = meteo;
    }

    // Données affichées 
    public double Temperature { get; set; }
    public int CodeMeteo { get; set; }
    public string Ambiance { get; set; } = "";
    public string MotCle { get; set; } = "";
    public List<Morceau> Morceaux { get; set; } = new();

    public async Task OnGetAsync() {
        // Météo du jour avec le service météo
        var meteo = await _meteo.GetMeteoAsync();
        Temperature = meteo.Temperature;
        CodeMeteo = meteo.CodeMeteo;

        // Ambiance, avec ta règle météo -> ambiance
        (Ambiance, MotCle) = _meteo.ChoisirAmbiance(CodeMeteo, Temperature);

        // pas encore de morceaux : deezer à ajouter
        Morceaux = new List<Morceau>();
    }
}