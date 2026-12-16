using Microsoft.AspNetCore.Mvc.RazorPages;
using Playlist_meteo.Models;
using Playlist_meteo.Services;

namespace Playlist_meteo.Pages;

public class IndexModel : PageModel {
    private readonly MeteoService _meteo;
    private readonly DeezerService _deezer;
    private readonly AmbianceService _ambiance;

    public IndexModel(MeteoService meteo, DeezerService deezer, AmbianceService ambiance) {
        _meteo = meteo;
        _deezer = deezer;
        _ambiance = ambiance;
    }

    // Données affichées par Index.cshtml
    public double Temperature { get; set; }
    public int CodeMeteo { get; set; }
    public string Ambiance { get; set; } = "";
    public string MotCle { get; set; } = "";
    public List<Morceau> Morceaux { get; set; } = new();

    public async Task OnGetAsync() {
        // Météo du jour, avec le service météo
        var meteo = await _meteo.GetMeteoAsync();
        Temperature = meteo.Temperature;
        CodeMeteo = meteo.CodeMeteo;

        // Ambiance, avec règle météo -> ambiance
        (Ambiance, MotCle) = _ambiance.ChoisirAmbiance(CodeMeteo, Temperature);

        // Morceaux du jour, avec le service Deezer
        Morceaux = await _deezer.RechercherMorceauxAsync(MotCle);
    }
}
