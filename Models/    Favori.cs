using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Playlist_meteo.Models;

[Table("favoris")]
public class Favori
{
    [Key]
    public int Id { get; set; }

    // Le morceau aimé
    public int MorceauId { get; set; }

    [ForeignKey("MorceauId")]
    public Morceau? Morceau { get; set; }

    public DateTime DateAjout { get; set; } = DateTime.Now;
}
