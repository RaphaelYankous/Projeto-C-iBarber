using System;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using iBarber.Models;
using System.Collections.Generic;

namespace iBarber.Controllers
{
    [Authorize]
    public class AgendamentosController : Controller
    {
        private readonly AppDbContext _context;

        public AgendamentosController(AppDbContext context)
        {
            _context = context;
        }

        // --- MÉTODO HELPER ---
        // Adicionei este método para facilitar a obtenção do ID do usuário
        private int? GetCurrentUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userIdString) && int.TryParse(userIdString, out int userId))
            {
                return userId;
            }
            return null; // Usuário não encontrado ou não logado
        }

        // --- REDIRECIONAMENTO INTELIGENTE ---
        // Adicionei este método para decidir para onde voltar (lista do Admin ou do Cliente)
        private IActionResult RedirectAposSalvar()
        {
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(MeusAgendamentos));
        }


        // -----------------------------------------------------------------
        // GET: Agendamentos (VISÃO DO ADMIN)
        // Apenas quem tem a "Role" (perfil) de "Admin" pode acessar aqui.
        // -----------------------------------------------------------------
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Agendamentos
                .Include(a => a.Profissional)
                    .ThenInclude(p => p.Barbearia)
                .Include(a => a.Servico)
                .Include(a => a.Usuario)
                .OrderByDescending(a => a.DataHora); // Ordena pelos mais recentes

            return View(await appDbContext.ToListAsync());
        }

        // -----------------------------------------------------------------
        // GET: Agendamentos/MeusAgendamentos (VISÃO DO CLIENTE)
        // Esta é a nova Action que você pediu.
        // -----------------------------------------------------------------
        public async Task<IActionResult> MeusAgendamentos()
        {
            var usuarioId = GetCurrentUserId();
            if (usuarioId == null)
            {
                return Unauthorized(); // Se não conseguir pegar o ID, não autoriza
            }

            var meusAgendamentos = await _context.Agendamentos
                .Where(a => a.UsuarioId == usuarioId) // <-- A MÁGICA ACONTECE AQUI
                .Include(a => a.Profissional)
                    .ThenInclude(p => p.Barbearia)
                .Include(a => a.Servico)
                .OrderByDescending(a => a.DataHora)
                .ToListAsync();

            // Para esta View funcionar, crie um arquivo:
            // Views/Agendamentos/MeusAgendamentos.cshtml
            // Você pode copiar o conteúdo de Index.cshtml para ele.
            return View(meusAgendamentos);
        }


        // -----------------------------------------------------------------
        // GET: Agendamentos/Details/5
        // -----------------------------------------------------------------
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var agendamento = await _context.Agendamentos
                .Include(a => a.Profissional)
                .Include(a => a.Servico)
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (agendamento == null) return NotFound();

            // --- CHECAGEM DE SEGURANÇA ---
            var currentUserId = GetCurrentUserId();
            if (agendamento.UsuarioId != currentUserId && !User.IsInRole("Admin"))
            {
                // Se o agendamento NÃO é do usuário E ele NÃO é Admin
                return Forbid(); // Proibido de ver
            }
            // -----------------------------

            return View(agendamento);
        }

        // -----------------------------------------------------------------
        // GET: Agendamentos/Create 
        // -----------------------------------------------------------------
        public IActionResult Create()
        {
            var userId = GetCurrentUserId();
            if (userId != null)
            {
                var usuarioLogado = _context.Usuarios.FirstOrDefault(u => u.Id == userId.Value);
                if (usuarioLogado != null)
                {
                    ViewData["NomeClienteLogado"] = usuarioLogado.Nome;
                }
            }

            ViewData["BarbeariaId"] = new SelectList(_context.Barbearias, "Id", "Nome");
            return View();
        }

        // -----------------------------------------------------------------
        // POST: Agendamentos/Create
        // -----------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,DataHora,ProfissionalId")] Agendamento agendamento,
            string ServicosSelecionados)
        {
            var usuarioId = GetCurrentUserId();
            if (usuarioId == null)
            {
                ModelState.AddModelError(string.Empty, "Não foi possível identificar o cliente logado. Por favor, faça login novamente.");
            }
            else
            {
                agendamento.UsuarioId = usuarioId.Value;
            }

            var servicoIds = ServicosSelecionados?.Split(',')
                                .Where(s => int.TryParse(s.Trim(), out _))
                                .Select(int.Parse)
                                .ToList() ?? new List<int>();

            if (!servicoIds.Any())
            {
                ModelState.AddModelError(string.Empty, "Selecione pelo menos um serviço.");
            }

            if (ModelState.IsValid)
            {
                var dataHoraInicio = agendamento.DataHora;
                var duracaoServico = TimeSpan.FromMinutes(30);

                foreach (var servicoId in servicoIds)
                {
                    var novoAgendamento = new Agendamento
                    {
                        DataHora = dataHoraInicio,
                        ProfissionalId = agendamento.ProfissionalId,
                        UsuarioId = agendamento.UsuarioId,
                        ServicoId = servicoId
                    };
                    _context.Add(novoAgendamento);
                    dataHoraInicio = dataHoraInicio.Add(duracaoServico);
                }

                await _context.SaveChangesAsync();

                // Redireciona para a lista certa (Admin ou Cliente)
                return RedirectAposSalvar();
            }

            // Se houver erro, recarrega o ViewData
            var usuarioLogado = _context.Usuarios.FirstOrDefault(u => u.Id == agendamento.UsuarioId);
            if (usuarioLogado != null)
            {
                ViewData["NomeClienteLogado"] = usuarioLogado.Nome;
            }
            ViewData["BarbeariaId"] = new SelectList(_context.Barbearias, "Id", "Nome");

            return View(agendamento);
        }

        // -----------------------------------------------------------------
        // GET: Agendamentos/Edit/5
        // -----------------------------------------------------------------
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var agendamento = await _context.Agendamentos.FindAsync(id);
            if (agendamento == null) return NotFound();

            // --- CHECAGEM DE SEGURANÇA ---
            var currentUserId = GetCurrentUserId();
            if (agendamento.UsuarioId != currentUserId && !User.IsInRole("Admin"))
            {
                return Forbid(); // Proibido de editar
            }
            // -----------------------------

            // Popula os dropdowns para o formulário de edição
            // NOTA: Esta lógica de Edit/Create para múltiplos serviços é complexa.
            // Esta tela de Edit simples só edita UM slot de 30min.
            ViewData["ProfissionalId"] = new SelectList(_context.Profissionais, "Id", "Nome", agendamento.ProfissionalId);
            ViewData["ServicoId"] = new SelectList(_context.Servicos, "Id", "Nome", agendamento.ServicoId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Nome", agendamento.UsuarioId);

            return View(agendamento);
        }

        // -----------------------------------------------------------------
        // POST: Agendamentos/Edit/5
        // -----------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            // CORREÇÃO DE SEGURANÇA: Removi "UsuarioId" do Bind.
            // NUNCA permita que o formulário defina o dono do registro.
            [Bind("Id,DataHora,ProfissionalId,ServicoId")] Agendamento agendamento)
        {
            if (id != agendamento.Id) return NotFound();

            // Pega o agendamento ORIGINAL do banco ANTES de qualquer alteração
            var agendamentoOriginal = await _context.Agendamentos
                                                .AsNoTracking() // Importante
                                                .FirstOrDefaultAsync(a => a.Id == id);

            if (agendamentoOriginal == null) return NotFound();

            // --- CHECAGEM DE SEGURANÇA (OBRIGATÓRIO REPETIR AQUI) ---
            var currentUserId = GetCurrentUserId();
            if (agendamentoOriginal.UsuarioId != currentUserId && !User.IsInRole("Admin"))
            {
                return Forbid(); // O usuário está tentando editar algo que não é dele
            }
            // -----------------------------

            if (ModelState.IsValid)
            {
                try
                {
                    // GARANTE A INTEGRIDADE:
                    // O "dono" (UsuarioId) do agendamento NUNCA muda.
                    agendamento.UsuarioId = agendamentoOriginal.UsuarioId;

                    _context.Update(agendamento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AgendamentoExists(agendamento.Id)) return NotFound();
                    else throw;
                }

                // Redireciona para a lista certa
                return RedirectAposSalvar();
            }

            // Se o modelo falhar, recarrega os dropdowns
            ViewData["ProfissionalId"] = new SelectList(_context.Profissionais, "Id", "Nome", agendamento.ProfissionalId);
            ViewData["ServicoId"] = new SelectList(_context.Servicos, "Id", "Nome", agendamento.ServicoId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Nome", agendamento.UsuarioId);
            return View(agendamento);
        }

        // -----------------------------------------------------------------
        // GET: Agendamentos/Delete/5
        // -----------------------------------------------------------------
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var agendamento = await _context.Agendamentos
                .Include(a => a.Profissional)
                .Include(a => a.Servico)
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (agendamento == null) return NotFound();

            // --- CHECAGEM DE SEGURANÇA ---
            var currentUserId = GetCurrentUserId();
            if (agendamento.UsuarioId != currentUserId && !User.IsInRole("Admin"))
            {
                return Forbid(); // Proibido de excluir
            }
            // -----------------------------

            return View(agendamento);
        }

        // -----------------------------------------------------------------
        // POST: Agendamentos/Delete/5
        // -----------------------------------------------------------------
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var agendamento = await _context.Agendamentos.FindAsync(id);
            if (agendamento == null) return NotFound();

            // --- CHECAGEM DE SEGURANÇA (OBRIGATÓRIO REPETIR AQUI) ---
            var currentUserId = GetCurrentUserId();
            if (agendamento.UsuarioId != currentUserId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }
            // -----------------------------

            _context.Agendamentos.Remove(agendamento);
            await _context.SaveChangesAsync();

            // Redireciona para a lista certa
            return RedirectAposSalvar();
        }

        private bool AgendamentoExists(int id)
        {
            return _context.Agendamentos.Any(e => e.Id == id);
        }

        // --- ENDPOINTS JSON (Mantidos como estavam) ---
        // (Não precisam de checagem de "dono", pois apenas listam opções)

        [HttpGet]
        public IActionResult GetProfissionaisPorBarbearia(int barbeariaId)
        {
            var profissionais = _context.Profissionais
                                        .Where(p => p.BarbeariaId == barbeariaId)
                                        .Select(p => new { id = p.Id, nome = p.Nome })
                                        .ToList();
            return Json(profissionais);
        }

        [HttpGet]
        public IActionResult GetServicosDetalhesPorBarbearia(int barbeariaId)
        {
            var servicos = _context.Servicos
                                .Where(s => s.BarbeariaId == barbeariaId)
                                .Select(s => new {
                                    id = s.Id,
                                    nome = s.Nome,
                                    preco = s.Preco
                                })
                                .Distinct()
                                .ToList();
            return Json(servicos);
        }

        [HttpGet]
        public IActionResult GetHorariosDisponiveis(int profissionalId, string data, int duracaoMinutos)
        {
            // ... (Sua lógica de horários continua aqui, está correta) ...
            if (!DateTime.TryParse(data, out DateTime dataSelecionada))
            {
                return BadRequest(new { message = "Data inválida." });
            }

            if (duracaoMinutos <= 0)
            {
                return Json(new List<object>());
            }

            var horaInicio = new TimeSpan(8, 0, 0);
            var horaFim = new TimeSpan(18, 0, 0);
            var duracaoIntervalo = TimeSpan.FromMinutes(30);
            var duracaoAgendamento = TimeSpan.FromMinutes(duracaoMinutos);

            var agendamentosOcupados = _context.Agendamentos
                .Where(a => a.ProfissionalId == profissionalId &&
                            a.DataHora.Date == dataSelecionada.Date)
                .OrderBy(a => a.DataHora)
                .Select(a => new {
                    Inicio = a.DataHora,
                    Fim = a.DataHora.Add(TimeSpan.FromMinutes(30))
                })
                .ToList();

            var listaHorarios = new List<object>();

            for (var hora = horaInicio; hora.Add(duracaoAgendamento) <= horaFim; hora = hora.Add(duracaoIntervalo))
            {
                var blocoInicio = dataSelecionada.Date.Add(hora);
                var blocoFim = blocoInicio.Add(duracaoAgendamento);

                if (blocoInicio <= DateTime.Now)
                {
                    continue;
                }

                bool isOcupado = false;
                foreach (var agendamento in agendamentosOcupados)
                {
                    if (blocoInicio < agendamento.Fim && blocoFim > agendamento.Inicio)
                    {
                        isOcupado = true;
                        break;
                    }
                }

                listaHorarios.Add(new
                {
                    horario = hora.ToString(@"hh\:mm"),
                    dataHoraCompleta = blocoInicio.ToString("yyyy-MM-ddTHH:mm:ss"),
                    disponivel = !isOcupado
                });
            }

            return Json(listaHorarios);
        }
    }
}