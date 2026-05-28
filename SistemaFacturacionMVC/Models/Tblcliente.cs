using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFacturacionMVC.Models;

[Table("TBLCLIENTES")]
public class Tblcliente
{
    [Key]
    [Column("IDCliente")]
    public int IdCliente { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El documento es obligatorio")]
    [StringLength(50)]
    [Display(Name = "Documento")]
    public string Documento { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [StringLength(200)]
    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    [StringLength(150)]
    [EmailAddress(ErrorMessage = "Correo no válido")]
    [Display(Name = "Correo")]
    public string? Correo { get; set; }

    [Display(Name = "Activo")]
    public bool Estado { get; set; } = true;
}
