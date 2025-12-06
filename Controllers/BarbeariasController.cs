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
    public class BarbeariasController : Controller
    {
        private readonly AppDbContext _context;

        public BarbeariasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Barbearias
        public async Task<IActionResult> Index(string searchString, int? pageNumber)
        {
            ViewData["CurrentFilter"] = searchString;

            var query = _context.Barbearias.AsQueryable();

            if (User.IsInRole("Admin"))
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);
                query = query.Where(b => b.AdminId == userId);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(b => b.Nome.Contains(searchString)
                                      || b.Bairro.Contains(searchString)
                                      || b.Cidade.Contains(searchString));
            }

            query = query.OrderBy(b => b.Nome);

            int pageSize = 8;
            return View(await PaginatedList<Barbearia>.CreateAsync(query.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        // GET: Barbearias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var barbearia = await _context.Barbearias.FindAsync(id);
            if (barbearia == null) return NotFound();

            if (User.IsInRole("Admin"))
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);

                if (barbearia.AdminId != userId)
                {
                    return NotFound(); 
                }
            }

            return View(barbearia);
        }

        // GET: Barbearias/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Barbearias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome,Telefone,Endereco,Bairro,Cidade,Abertura,Fechamento,DiasFuncionamento,Latitude,Longitude")] Barbearia barbearia, IFormFile? fotoLogo)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdString, out int userId))
            {
                barbearia.AdminId = userId;
            }

            if (ModelState.IsValid)
            {
                if (fotoLogo != null && fotoLogo.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await fotoLogo.CopyToAsync(memoryStream);
                        barbearia.Foto = memoryStream.ToArray();
                    }
                }

                _context.Add(barbearia);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(barbearia);
        }

        // GET: Barbearias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var barbearia = await _context.Barbearias.FindAsync(id);
            if (barbearia == null) return NotFound();

            if (User.IsInRole("Admin"))
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);

                if (barbearia.AdminId != userId)
                {
                    return NotFound();
                }
            }

            return View(barbearia);
        }

        // POST: Barbearias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AdminId,Nome,Telefone,Endereco,Bairro,Cidade,Abertura,Fechamento,DiasFuncionamento,Latitude,Longitude")] Barbearia barbearia, IFormFile? fotoLogo)
        {
            if (id != barbearia.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Recupera a barbearia original para manter a foto antiga se não enviar nova
                    var barbeariaOriginal = await _context.Barbearias.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);

                    if (fotoLogo != null && fotoLogo.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await fotoLogo.CopyToAsync(memoryStream);
                            barbearia.Foto = memoryStream.ToArray();
                        }
                    }
                    else if (barbeariaOriginal != null)
                    {
                        // Mantém a foto antiga
                        barbearia.Foto = barbeariaOriginal.Foto;
                    }

                    _context.Update(barbearia);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BarbeariaExists(barbearia.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(barbearia);
        }


        // GET: Barbearias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var barbearia = await _context.Barbearias.FindAsync(id);
            if (barbearia == null) return NotFound();

            if (User.IsInRole("Admin"))
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);


                if (barbearia.AdminId != userId)
                {
                    return NotFound(); 
                }
            }

            return View(barbearia);
        }

        // POST: Barbearias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var barbearia = await _context.Barbearias.FindAsync(id);
            if (barbearia != null)
            {
                _context.Barbearias.Remove(barbearia);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BarbeariaExists(int id)
        {
            return _context.Barbearias.Any(e => e.Id == id);
        }
    }
}
