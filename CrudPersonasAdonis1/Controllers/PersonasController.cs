using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrudPersonasAdonis1.Data;
using CrudPersonasAdonis1.Models;

namespace CrudPersonasAdonis1.Controllers
{
    public class PersonasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PersonasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Personas
        public async Task<IActionResult> Index(string searchString, string filtroEstatus)
        {
            var personas = from p in _context.Personas_Adonis1
                           select p;

            if (!string.IsNullOrEmpty(searchString))
            {
                personas = personas.Where(p =>
                    p.Nombres.Contains(searchString) ||
                    p.ApellidoP.Contains(searchString) ||
                    p.ApellidoM.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(filtroEstatus))
            {
                if (filtroEstatus == "Activos")
                {
                    personas = personas.Where(p => p.Estatus == 1);
                }
                else if (filtroEstatus == "Inactivos")
                {
                    personas = personas.Where(p => p.Estatus == 0);
                }
            }

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentStatusFilter"] = filtroEstatus;

            return View(await personas.OrderBy(p => p.Id).ToListAsync());
        }

        // GET: Personas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Personas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombres,ApellidoP,ApellidoM,Direccion,Telefono")] Persona persona)
        {
            if (ModelState.IsValid)
            {
                persona.Estatus = 1;
                _context.Personas_Adonis1.Add(persona);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(persona);
        }

        // GET: Personas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var persona = await _context.Personas_Adonis1.FindAsync(id);
            if (persona == null)
            {
                return NotFound();
            }
            return View(persona);
        }

        // POST: Personas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombres,ApellidoP,ApellidoM,Direccion,Telefono,Estatus")] Persona persona)
        {
            if (id != persona.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Personas_Adonis1.Update(persona);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PersonaExists(persona.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(persona);
        }

        // POST: Personas/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var persona = await _context.Personas_Adonis1.FindAsync(id);
            if (persona != null)
            {
                persona.Estatus = 0;
                _context.Personas_Adonis1.Update(persona);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Personas/Activate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var persona = await _context.Personas_Adonis1.FindAsync(id);
            if (persona != null)
            {
                persona.Estatus = 1;
                _context.Personas_Adonis1.Update(persona);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PersonaExists(int id)
        {
            return _context.Personas_Adonis1.Any(e => e.Id == id);
        }
    }
}