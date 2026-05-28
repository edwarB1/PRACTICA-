using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFacturacionMVC.Models;

[Table("TBLCATEGORIAS")]
public class Tblcategoria
{
    [Key]
    [Column("IDCategoria")]
    public int IdCategoria { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Descripcion { get; set; }

    public bool Estado { get; set; } = true;

    public virtual ICollection<Tblproducto> Productos { get; set; } = new List<Tblproducto>();
}
