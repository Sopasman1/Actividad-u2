using Actividad_u2.Data;
using Actividad_u2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Actividad_u2.Pages.Create
{
    public class CreateModel : PageModel
    {
        private readonly TiendaContext _context;

        public CreateModel(TiendaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Producto Producto { get; set; }

        public SelectList ListaCategorias { get; set; }
        public SelectList ListaProveedores { get; set; }

        public void OnGet()
        {
            ListaCategorias = new SelectList(_context.Categorias,
                                             "CategoriaId",
                                             "Nombre");

            ListaProveedores = new SelectList(_context.Proveedores,
                                              "ProveedorId",
                                              "NombreEmpresa");
        }

        public IActionResult OnPost()
        {
            // Validación con sentencias (estructura condicional)
            if (Producto.Precio <= 0)
            {
                ModelState.AddModelError("", "El precio debe ser mayor a 0");
            }

            if (!ModelState.IsValid)
            {
                OnGet(); // recargar listas
                return Page();
            }

            _context.Productos.Add(Producto);
            _context.SaveChanges();

            return RedirectToPage("Index");
        }
    }
}
