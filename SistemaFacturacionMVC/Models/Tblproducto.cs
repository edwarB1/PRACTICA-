using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFacturacionMVC.Models;

[Table("TBLPRODUCTOS")]
public class Tblproducto
{
    [Key]
    [Column("IDProducto")]
    public int IdProducto { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a cero")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Precio")]
    [DisplayFormat(DataFormatString = "{0:C0}", ApplyFormatInEditMode = false)]
    public decimal Precio { get; set; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
    [Display(Name = "Stock")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "Seleccione una categoría")]
    [Column("IDCategoria")]
    [Display(Name = "Categoría")]
    public int IdCategoria { get; set; }

    [ForeignKey(nameof(IdCategoria))]
    public virtual Tblcategoria? Categoria { get; set; }

    [Display(Name = "Activo")]
    public bool Estado { get; set; } = true;
}
