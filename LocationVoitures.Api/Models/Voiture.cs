using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocationVoitures.Api.Models;

public class Voiture
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Marque")]
    public string Marque { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "Modèle")]
    public string Modele { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    [Display(Name = "Immatriculation")]
    public string Matricule { get; set; } = string.Empty;

    [Required]
    [Range(2000, 2030)]
    [Display(Name = "Année de fabrication")]
    public int Annee { get; set; } = DateTime.Now.Year;

    [Required]
    [Range(10.0, 10000.0)]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Tarif / Jour (TND)")]
    public decimal PrixJour { get; set; }

    [Display(Name = "Disponible immédiatement")]
    public bool EstDisponible { get; set; } = true;

    [Required]
    [Display(Name = "Catégorie")]
    public int CategoryVoitureId { get; set; }

    [ForeignKey(nameof(CategoryVoitureId))]
    public CategoryVoiture? CategoryVoiture { get; set; }
}