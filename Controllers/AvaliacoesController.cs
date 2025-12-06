using iBarber.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace iBarber.Controllers
{
    public class AvaliacoesController : Controller
    {
        private readonly AppDbContext _context;

        public AvaliacoesController(AppDbContext context)
        {
            _context = context;
        }


        [Authorize(Roles = "Master, Admin, Barbeiro")]
        // GET: Avaliacoes
        public async Task<IActionResult> Index()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdString, out int userId);

            var query = _context.Avaliacoes
                .Include(a => a.Agendamento)
                .Include(a => a.Agendamento.Profissional)
                .Include(a => a.Agendamento.Profissional.Barbearia) 
                .Include(a => a.Agendamento.Usuario)
                .Include(a => a.Agendamento.Servico)
                .AsQueryable();


            if (User.IsInRole("Master"))
            {

            }
            else if (User.IsInRole("Admin"))
            {
                var usuarioAdmin = await _context.Usuarios.FindAsync(userId);

                if (usuarioAdmin != null && usuarioAdmin.BarbeariaId.HasValue)
                {
                    query = query.Where(a => a.Agendamento.Profissional.BarbeariaId == usuarioAdmin.BarbeariaId);
                }
                else
                {
                    return View(new List<Avaliacao>());
                }
            }

            else
            {
                query = query.Where(a => a.Agendamento.UsuarioId == userId);
            }

            return View(await query.ToListAsync());
        }

        // GET: Create (Tela para o cliente avaliar)
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> Create(int? agendamentoId)
        {
            if (agendamentoId == null) return NotFound();

            var agendamento = await _context.Agendamentos
                .Include(a => a.Profissional)
                .Include(a => a.Servico)
                .FirstOrDefaultAsync(m => m.Id == agendamentoId);

            if (agendamento == null) return NotFound();

            var avaliacaoExistente = await _context.Avaliacoes
                .FirstOrDefaultAsync(a => a.AgendamentoId == agendamentoId);

            if (avaliacaoExistente != null) return RedirectToAction("MeusAgendamentos", "Agendamentos");

            var avaliacao = new Avaliacao
            {
                AgendamentoId = agendamento.Id,
                Agendamento = agendamento
            };

            return View(avaliacao);
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> Create([Bind("AgendamentoId,Nota,Comentario")] Avaliacao avaliacao)
        {
            if (ModelState.IsValid)
            {
                avaliacao.DataAvaliacao = DateTime.Now;
                _context.Add(avaliacao);
                await _context.SaveChangesAsync();
                return RedirectToAction("MeusAgendamentos", "Agendamentos");
            }
            return View(avaliacao);
        }
    }
}