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
// --- NOVOS USINGS ---
using MimeKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;

namespace iBarber.Controllers
{
    [Authorize]
    public class AgendamentosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration; // <--- INJEÇÃO DA CONFIGURAÇÃO

        // Atualizamos o construtor para receber IConfiguration
        public AgendamentosController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: Agendamentos
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Agendamentos
                .Include(a => a.Profissional)
                    .ThenInclude(p => p.Barbearia)
                .Include(a => a.Servico)
                .Include(a => a.Usuario);

            return View(await appDbContext.ToListAsync());
        }

        // GET: Agendamentos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var agendamento = await _context.Agendamentos
                .Include(a => a.Profissional)
                .Include(a => a.Servico)
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (agendamento == null) return NotFound();

            return View(agendamento);
        }

        // GET: Agendamentos/Create 
        public IActionResult Create()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(userIdString) && int.TryParse(userIdString, out int userId))
            {
                var usuarioLogado = _context.Usuarios.FirstOrDefault(u => u.Id == userId);
                if (usuarioLogado != null)
                {
                    ViewData["NomeClienteLogado"] = usuarioLogado.Nome;
                }
            }

            ViewData["BarbeariaId"] = new SelectList(_context.Barbearias, "Id", "Nome");

            return View();
        }

        // POST: Agendamentos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,DataHora,ProfissionalId")] Agendamento agendamento,
            string ServicosSelecionados)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int usuarioId))
            {
                ModelState.AddModelError(string.Empty, "Não foi possível identificar o cliente logado. Por favor, faça login novamente.");
            }
            else
            {
                agendamento.UsuarioId = usuarioId;
            }

            // Processa os IDs de serviços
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
                // ** LÓGICA DE SALVAMENTO **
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

                // ==================================================================
                //  ▼▼▼ LÓGICA DE ENVIO DE EMAIL DE CONFIRMAÇÃO (NOVO) ▼▼▼
                // ==================================================================
                try
                {
                    // 1. Buscar dados detalhados para montar o e-mail
                    var usuario = await _context.Usuarios.FindAsync(agendamento.UsuarioId);
                    var profissional = await _context.Profissionais.FindAsync(agendamento.ProfissionalId);

                    // Busca os nomes dos serviços agendados
                    var nomesServicos = await _context.Servicos
                                              .Where(s => servicoIds.Contains(s.Id))
                                              .Select(s => s.Nome)
                                              .ToListAsync();

                    string servicosTexto = string.Join(", ", nomesServicos);
                    string dataFormatada = agendamento.DataHora.ToString("dd/MM/yyyy");
                    string horaFormatada = agendamento.DataHora.ToString("HH:mm");

                    // 2. Montar a Mensagem
                    var emailMessage = new MimeMessage();

                    var remetenteNome = _configuration["EmailSettings:SenderName"];
                    var remetenteEmail = _configuration["EmailSettings:SenderEmail"];
                    emailMessage.From.Add(new MailboxAddress(remetenteNome, remetenteEmail));

                    emailMessage.To.Add(new MailboxAddress(usuario.Nome, usuario.Email));

                    emailMessage.Subject = "Agendamento Confirmado - iBarber";

                    emailMessage.Body = new TextPart("html")
                    {
                        Text = $@"
                        <div style='font-family: Arial, sans-serif; color: #333;'>
                            <h2>Olá, {usuario.Nome}!</h2>
                            <p>Seu agendamento foi realizado com sucesso.</p>
                            <hr />
                            <p><strong>Data:</strong> {dataFormatada}</p>
                            <p><strong>Horário:</strong> {horaFormatada}</p>
                            <p><strong>Profissional:</strong> {profissional.Nome}</p>
                            <p><strong>Serviços:</strong> {servicosTexto}</p>
                            <hr />
                            <p>Obrigado por escolher o iBarber!</p>
                        </div>"
                    };

                    // 3. Enviar
                    using (var client = new SmtpClient())
                    {
                        // Fix para SSL/TLS (igual fizemos no UsuariosController)
                        client.CheckCertificateRevocation = false;

                        var servidor = _configuration["EmailSettings:MailServer"];
                        var porta = int.Parse(_configuration["EmailSettings:MailPort"]);

                        await client.ConnectAsync(servidor, porta, MailKit.Security.SecureSocketOptions.StartTls);

                        var senha = _configuration["EmailSettings:Password"];
                        await client.AuthenticateAsync(remetenteEmail, senha);

                        await client.SendAsync(emailMessage);
                        await client.DisconnectAsync(true);
                    }
                }
                catch (Exception ex)
                {
                    // Se der erro no e-mail, apenas logamos no console. 
                    // Não paramos o fluxo, pois o agendamento JÁ FOI salvo no banco.
                    System.Diagnostics.Debug.WriteLine("Erro ao enviar e-mail de agendamento: " + ex.Message);
                }
                // ==================================================================

                return RedirectToAction(nameof(Index));
            }

            // Se houver erro no Model, recarrega view
            var usuarioLogadoRecarregar = _context.Usuarios.FirstOrDefault(u => u.Id == agendamento.UsuarioId);
            if (usuarioLogadoRecarregar != null)
            {
                ViewData["NomeClienteLogado"] = usuarioLogadoRecarregar.Nome;
            }
            ViewData["BarbeariaId"] = new SelectList(_context.Barbearias, "Id", "Nome");

            return View(agendamento);
        }

        // ... (Edit, Delete, etc mantidos iguais) ...
        public async Task<IActionResult> Edit(int? id) { return View(); }
        // Nota: Mantive o corpo vazio do Edit/Delete abaixo apenas para o código caber aqui, 
        // mas você deve manter o código original deles que já funcionava.

        [HttpPost] public async Task<IActionResult> Edit(int id, [Bind("Id,DataHora,UsuarioId,ProfissionalId,ServicoId")] Agendamento agendamento) { return View(); }
        public async Task<IActionResult> Delete(int? id) { return View(); }
        [HttpPost, ActionName("Delete")] public async Task<IActionResult> DeleteConfirmed(int id) { return RedirectToAction(nameof(Index)); }
        private bool AgendamentoExists(int id) { return _context.Agendamentos.Any(e => e.Id == id); }

        // --- ENDPOINTS JSON (Mantidos) ---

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