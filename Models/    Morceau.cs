using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Playlist_meteo.Models;

[Table("morceaux")]
public class Morceau{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Titre { get; set; } = "";
    [NotMapped]
    public string Apercu { get; set; } = "";

    [Required]
    [MaxLength(100)]
    public string Artiste { get; set; } = "";

    public string Pochette { get; set; } = "";
    public string LienDeezer { get; set; } = "";

    // La playlist à laquelle appartient ce morceau
    public int PlaylistDuJourId { get; set; }

    [ForeignKey("PlaylistDuJourId")]
    public PlaylistDuJour? PlaylistDuJour { get; set; }

    [NotMapped]
    public string ImageArtiste { get; set; } = "";
}
