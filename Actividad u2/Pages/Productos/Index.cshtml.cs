using Actividad_u2.Data;
using Actividad_u2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Actividad_u2.Pages.Productos
{
    public class IndexModel : PageModel
    {
        private readonly TiendaContext _context;

        public IndexModel(TiendaContext context)
        {
            _context = context;
        }

        public List<Producto> Productos { get; set; }

        public void OnGet()
        {
            Productos = _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .ToList();
        }
    }
}
