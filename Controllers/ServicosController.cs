using iBarber.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace iBarber.Controllers
{
    [Authorize(Roles = "Admin, Master")]
    public class ServicosController : Controller
    {
        private readonly AppDbContext _context;

        public ServicosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Servicos
        public async Task<IActionResult> Index(string searchString, int? pageNumber)
        {
            ViewData["CurrentFilter"] = searchString;

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdString, out int userId);

            var servicosQuery = _context.Servicos
                .Include(s => s.Barbearia)
                .AsQueryable();

            if (User.IsInRole("Admin"))
            {
                servicosQuery = servicosQuery.Where(s => s.Barbearia.AdminId == userId);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                servicosQuery = servicosQuery.Where(s => s.Nome.Contains(searchString));
            }
            servicosQuery = servicosQuery.OrderBy(s => s.Nome);

            int pageSize = 8;
            return View(await PaginatedList<Servico>.CreateAsync(servicosQuery.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        // GET: Servicos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var servico = await _context.Servicos
                .Include(s => s.Barbearia)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (servico == null) return NotFound();

            if (User.IsInRole("Admin"))
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);

                if (servico.Barbearia.AdminId != userId)
                {
                    return NotFound();
                }
            }

            return View(servico);
        }

        // GET: Servicos/Create
        public async Task<IActionResult> Create()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdString, out int userId);

            var barbeariasQuery = _context.Barbearias.AsQueryable();

            if (User.IsInRole("Admin"))
            {
                barbeariasQuery = barbeariasQuery.Where(b => b.AdminId == userId);
            }

            ViewData["BarbeariaId"] = new SelectList(await barbeariasQuery.ToListAsync(), "Id", "Nome");
            return View();
        }

        // POST: Servicos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome,Preco,DuracaoEmMinutos,BarbeariaId")] Servico servico)
        {
            if (ModelState.IsValid)
            {
                _context.Add(servico);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(servico);
        }

        // GET: Servicos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var servico = await _context.Servicos
                .Include(s => s.Barbearia)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (servico == null) return NotFound();

            if (User.IsInRole("Admin"))
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);

                if (servico.Barbearia.AdminId != userId)
                {
                    return NotFound();
                }
            }

            ViewData["BarbeariaId"] = new SelectList(_context.Barbearias, "Id", "Nome", servico.BarbeariaId);
            return View(servico);
        }

        // POST: Servicos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Preco,DuracaoEmMinutos,BarbeariaId")] Servico servico)
        {
            if (id != servico.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(servico);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ServicoExists(servico.Id))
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
            ViewData["BarbeariaId"] = new SelectList(_context.Barbearias, "Id", "Nome", servico.BarbeariaId);
            return View(servico);
        }

        // GET: Servicos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var servico = await _context.Servicos
                .Include(s => s.Barbearia)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (servico == null) return NotFound();

            if (User.IsInRole("Admin"))
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);

                if (servico.Barbearia.AdminId != userId)
                {
                    return NotFound();
                }
            }

            return View(servico);
        }

        // POST: Servicos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var servico = await _context.Servicos.FindAsync(id);
            if (servico != null)
            {
                _context.Servicos.Remove(servico);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ServicoExists(int id)
        {
            return _context.Servicos.Any(e => e.Id == id);
        }
    }
}