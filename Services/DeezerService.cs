using System.Text.Json;
using System.Text.Json.Serialization;
using Playlist_meteo.Models;

namespace Playlist_meteo.Services;

//cherche des morceaux avec un mot clé
public class DeezerService {
    private readonly HttpClient _http;
    public DeezerService(HttpClient http) {
        _http = http;
    }

    // Cherche 10 morceaux
    public async Task<List<Morceau>> RechercherMorceauxAsync(string motCle) {
        // On transforme le mot-clé pour le mettre dans l'adresse 
        // "acoustic chill" devient "acoustic%20chill".
        var url = "https://api.deezer.com/search?q=" + Uri.EscapeDataString(motCle) + "&limit=10";
        var json = await _http.GetStringAsync(url);
        var reponse = JsonSerializer.Deserialize<DeezerReponse>(json);

        var morceaux = new List<Morceau>();

        // Si Deezer ne répond rien,liste vide, pas d'erreur.
        if (reponse?.Data == null) return morceaux;

        foreach (var item in reponse.Data) {
            morceaux.Add(new Morceau {
                Titre = item.Titre,
                Artiste = item.Artiste?.Nom ?? "",
                Pochette = item.Album?.Pochette ?? "",
                LienDeezer = item.Lien,
                ImageArtiste = item.Artiste?.Image ?? "",
                Apercu = item.Apercu,
            });
        }

        return morceaux;
    }
}

public class DeezerReponse{
    [JsonPropertyName("data")]
    public List<DeezerMorceauJson> Data { get; set; } = new();
}

public class DeezerMorceauJson {
    [JsonPropertyName("title")]
    public string Titre { get; set; } = "";

    [JsonPropertyName("artist")]
    public DeezerArtiste Artiste { get; set; } = new();

    [JsonPropertyName("album")]
    public DeezerAlbum Album { get; set; } = new();

    [JsonPropertyName("link")]
    public string Lien { get; set; } = "";
    [JsonPropertyName("preview")]
    public string Apercu { get; set; } = "";
    
}

public class DeezerArtiste {
    [JsonPropertyName("name")]
    public string Nom { get; set; } = "";
    [JsonPropertyName("picture_medium")]
    public string Image { get; set; } = "";
}

public class DeezerAlbum {
    [JsonPropertyName("cover")]
    public string Pochette { get; set; } = "";
}
