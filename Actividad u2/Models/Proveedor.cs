using System.ComponentModel.DataAnnotations;
namespace Actividad_u2.Models
{
    public class Proveedor
    {
        public int ProveedorId { get; set; }

        [Required]
        public string NombreEmpresa { get; set; }

        public string Contacto { get; set; }

        public string Telefono { get; set; }

        public List<Producto> Productos { get; set; }
    }

}
