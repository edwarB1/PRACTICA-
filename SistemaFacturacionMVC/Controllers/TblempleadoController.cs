using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaFacturacionMVC.Data;
using SistemaFacturacionMVC.Models;

namespace SistemaFacturacionMVC.Controllers;

public class TblempleadoController : Controller
{
    private readonly FacturacionDbContext _context;

    public TblempleadoController(FacturacionDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Tblempleados.AsNoTracking().ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var empleado = await _context.Tblempleados.AsNoTracking()
            .FirstOrDefaultAsync(m => m.IdEmpleado == id);
        if (empleado == null) return NotFound();

        return View(empleado);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Apellido,Documento,Telefono,Direccion,Correo,Cargo,Estado")] Tblempleado empleado)
    {
        if (ModelState.IsValid)
        {
            _context.Add(empleado);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(empleado);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var empleado = await _context.Tblempleados.FindAsync(id);
        if (empleado == null) return NotFound();

        return View(empleado);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("IdEmpleado,Nombre,Apellido,Documento,Telefono,Direccion,Correo,Cargo,Estado")] Tblempleado empleado)
    {
        if (id != empleado.IdEmpleado) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(empleado);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Tblempleados.AnyAsync(e => e.IdEmpleado == empleado.IdEmpleado))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(empleado);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var empleado = await _context.Tblempleados.AsNoTracking()
            .FirstOrDefaultAsync(m => m.IdEmpleado == id);
        if (empleado == null) return NotFound();

        return View(empleado);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var empleado = await _context.Tblempleados.FindAsync(id);
        if (empleado != null)
        {
            _context.Tblempleados.Remove(empleado);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
