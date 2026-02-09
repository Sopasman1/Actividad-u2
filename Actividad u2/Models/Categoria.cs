
using System.ComponentModel.DataAnnotations;
namespace Actividad_u2.Models
{
    public class Categoria
    {
        public int CategoriaId { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public List<Producto> Productos { get; set; }
    }
}
