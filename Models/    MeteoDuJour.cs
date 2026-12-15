using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Playlist_meteo.Models;

[Table("meteo_du_jour")]
public class MeteoDuJour
{
    [Key]
    public int Id { get; set; }

    [Required]
    public DateOnly Date { get; set; }   // juste la date, sans l'heure

    [Required]
    [MaxLength(100)]
    public string Ville { get; set; } = "Antananarivo";

    public double Temperature { get; set; }   // en °C
    public double Precipitation { get; set; } // en mm
    public int CodeMeteo { get; set; }        // code WMO : 0 = ciel dégagé, 51-67 = pluie...
}
