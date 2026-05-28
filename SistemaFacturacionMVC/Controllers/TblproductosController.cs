using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaFacturacionMVC.Data;
using SistemaFacturacionMVC.Models;

namespace SistemaFacturacionMVC.Controllers;

public class TblproductosController : Controller
{
    private readonly FacturacionDbContext _context;

    public TblproductosController(FacturacionDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var productos = await _context.Tblproductos
            .Include(p => p.Categoria)
            .AsNoTracking()
            .ToListAsync();
        return View(productos);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var producto = await _context.Tblproductos
            .Include(p => p.Categoria)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.IdProducto == id);
        if (producto == null) return NotFound();

        return View(producto);
    }

    public IActionResult Create()
    {
        ViewData["IdCategoria"] = new SelectList(_context.Tblcategorias.Where(c => c.Estado), "IdCategoria", "Nombre");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Descripcion,Precio,Stock,IdCategoria,Estado")] Tblproducto producto)
    {
        if (ModelState.IsValid)
        {
            _context.Add(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["IdCategoria"] = new SelectList(_context.Tblcategorias.Where(c => c.Estado), "IdCategoria", "Nombre", producto.IdCategoria);
        return View(producto);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var producto = await _context.Tblproductos.FindAsync(id);
        if (producto == null) return NotFound();

        ViewData["IdCategoria"] = new SelectList(_context.Tblcategorias.Where(c => c.Estado), "IdCategoria", "Nombre", producto.IdCategoria);
        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("IdProducto,Nombre,Descripcion,Precio,Stock,IdCategoria,Estado")] Tblproducto producto)
    {
        if (id != producto.IdProducto) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(producto);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Tblproductos.AnyAsync(e => e.IdProducto == producto.IdProducto))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["IdCategoria"] = new SelectList(_context.Tblcategorias.Where(c => c.Estado), "IdCategoria", "Nombre", producto.IdCategoria);
        return View(producto);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var producto = await _context.Tblproductos
            .Include(p => p.Categoria)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.IdProducto == id);
        if (producto == null) return NotFound();

        return View(producto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producto = await _context.Tblproductos.FindAsync(id);
        if (producto != null)
        {
            _context.Tblproductos.Remove(producto);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
