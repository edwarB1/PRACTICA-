using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaFacturacionMVC.Data;
using SistemaFacturacionMVC.Models;

namespace SistemaFacturacionMVC.Controllers;

public class TblclientesController : Controller
{
    private readonly FacturacionDbContext _context;

    public TblclientesController(FacturacionDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Tblclientes.AsNoTracking().ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var cliente = await _context.Tblclientes.AsNoTracking()
            .FirstOrDefaultAsync(m => m.IdCliente == id);
        if (cliente == null) return NotFound();

        return View(cliente);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Documento,Telefono,Direccion,Correo,Estado")] Tblcliente cliente)
    {
        if (ModelState.IsValid)
        {
            _context.Add(cliente);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(cliente);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var cliente = await _context.Tblclientes.FindAsync(id);
        if (cliente == null) return NotFound();

        return View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("IdCliente,Nombre,Documento,Telefono,Direccion,Correo,Estado")] Tblcliente cliente)
    {
        if (id != cliente.IdCliente) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(cliente);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Tblclientes.AnyAsync(e => e.IdCliente == cliente.IdCliente))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(cliente);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var cliente = await _context.Tblclientes.AsNoTracking()
            .FirstOrDefaultAsync(m => m.IdCliente == id);
        if (cliente == null) return NotFound();

        return View(cliente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cliente = await _context.Tblclientes.FindAsync(id);
        if (cliente != null)
        {
            _context.Tblclientes.Remove(cliente);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
