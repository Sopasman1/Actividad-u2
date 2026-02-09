using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Actividad_u2.Models
{
    public class Producto
    {
        public int ProductoId { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }

        public int Stock { get; set; }

        public int? CategoriaId { get; set; }
        public Categoria Categoria { get; set; }

        public int? ProveedorId { get; set; }
        public Proveedor Proveedor { get; set; }
    }
}