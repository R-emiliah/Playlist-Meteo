using System.Text.Json;
using System.Text.Json.Serialization;

namespace Playlist_meteo.Services;

public class MeteoService {
    private readonly HttpClient _http;
    public MeteoService(HttpClient http) {
        _http = http;
    }

    public async Task<MeteoDuJourSimple> GetMeteoAsync() {
        // Antananarivo : -18.91, 47.52
        var url = "https://api.open-meteo.com/v1/forecast?latitude=-18.91&longitude=47.52&current=temperature_2m,precipitation,weather_code&timezone=auto";
        var json = await _http.GetStringAsync(url);
        var reponse = JsonSerializer.Deserialize<MeteoReponse>(json);

        return new MeteoDuJourSimple{
            Temperature = reponse!.Current.Temperature,
            Precipitation = reponse.Current.Precipitation,
            CodeMeteo = reponse.Current.CodeMeteo
        };
    }

    // règle météo -> ambiance
    public (string Ambiance, string MotCle) ChoisirAmbiance(int code, double temperature) {
        if (code is >= 95 and <= 99) return ("Intense", "rock electro");
        if (code is >= 51 and <= 67 || code is 80 or 82) return ("Calme", "acoustic chill");
        if (code is 45 or 48 || temperature < 15) return ("Doux", "piano jazz");
        if (code is 0 or 1) return ("Énergique", "pop dance");
        return ("Chill", "lofi indie");
    }
}

// Ce que le service donne à la page 
public class MeteoDuJourSimple {
    public double Temperature { get; set; }
    public double Precipitation { get; set; }
    public int CodeMeteo { get; set; }
}

// pour lire la réponse JSON
public class MeteoReponse {
    [JsonPropertyName("current")]
    public MeteoActuelle Current { get; set; } = new();
}

public class MeteoActuelle {
    [JsonPropertyName("temperature_2m")]
    public double Temperature { get; set; }

    [JsonPropertyName("precipitation")]
    public double Precipitation { get; set; }

    [JsonPropertyName("weather_code")]
    public int CodeMeteo { get; set; }
}
