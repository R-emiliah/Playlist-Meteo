using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Playlist_meteo.Models;

[Table("ambiances")]
public class Ambiance {
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Nom { get; set; } = "";   // Calme,Énergique,Chill,Intense,Doux

    [MaxLength(200)]
    public string Description { get; set; } = "";

    [Required]
    [MaxLength(100)]
    public string MotCleDeezer { get; set; } = "";  //"acoustic chill", "pop dance"
}