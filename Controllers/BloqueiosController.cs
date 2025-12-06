using iBarber.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace iBarber.Controllers
{
    [Authorize(Roles = "Barbeiro, Admin")]
    public class BloqueiosController : Controller
    {
        private readonly AppDbContext _context;

        public BloqueiosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Bloqueios (Lista os bloqueios do barbeiro logado)
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var usuario = await _context.Usuarios.FindAsync(userId);

            if (usuario == null || !usuario.ProfissionalId.HasValue)
            {
                // Se for Admin sem ser barbeiro, talvez redirecionar ou mostrar erro. 
                // Aqui vamos assumir que apenas quem tem ProfissionalId deve acessar.
                return RedirectToAction("Index", "Home");
            }

            var bloqueios = await _context.BloqueiosAgenda
                .Where(b => b.ProfissionalId == usuario.ProfissionalId.Value && b.DataHoraInicio >= DateTime.Today)
                .OrderBy(b => b.DataHoraInicio)
                .ToListAsync();

            return View(bloqueios);
        }

        // GET: Bloqueios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Bloqueios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DateTime data, TimeSpan inicio, TimeSpan fim, string motivo)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var usuario = await _context.Usuarios.FindAsync(userId);

            if (usuario == null || !usuario.ProfissionalId.HasValue) return NotFound();

            if (inicio >= fim)
            {
                ModelState.AddModelError("", "O horário final deve ser maior que o inicial.");
            }

            // Combina Data + Hora
            var dataInicio = data.Date.Add(inicio);
            var dataFim = data.Date.Add(fim);

            if (ModelState.IsValid)
            {
                // Verifica se já existe agendamento neste horário (Opcional, mas recomendado)
                bool existeAgendamento = await _context.Agendamentos.AnyAsync(a =>
                    a.ProfissionalId == usuario.ProfissionalId &&
                    a.Status != StatusAgendamento.Cancelado &&
                    a.DataHora < dataFim &&
                    a.DataHora.AddMinutes(a.Servico.DuracaoEmMinutos) > dataInicio);

                if (existeAgendamento)
                {
                    ModelState.AddModelError("", "Você já possui clientes agendados neste intervalo. Cancele os agendamentos antes de bloquear.");
                    return View();
                }

                var bloqueio = new BloqueioAgenda
                {
                    ProfissionalId = usuario.ProfissionalId.Value,
                    DataHoraInicio = dataInicio,
                    DataHoraFim = dataFim,
                    Motivo = motivo
                };

                _context.BloqueiosAgenda.Add(bloqueio);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        // POST: Bloqueios/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var bloqueio = await _context.BloqueiosAgenda.FindAsync(id);
            if (bloqueio != null)
            {
                _context.BloqueiosAgenda.Remove(bloqueio);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}