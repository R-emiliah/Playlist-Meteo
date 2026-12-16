using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Playlist_meteo.Models;

[Table("playlists_du_jour")]
public class PlaylistDuJour {
    [Key]
    public int Id { get; set; }

    [Required]
    public DateOnly Date { get; set; }   

    // Lien vers l'ambiance du jour
    public int AmbianceId { get; set; }

    [ForeignKey("AmbianceId")]
    public Ambiance? Ambiance { get; set; }

    // Lien vers la météo du jour
    public int MeteoDuJourId { get; set; }

    [ForeignKey("MeteoDuJourId")]
    public MeteoDuJour? MeteoDuJour { get; set; }

    // Les morceaux de cette playlist
    public List<Morceau> Morceaux { get; set; } = new();
}
