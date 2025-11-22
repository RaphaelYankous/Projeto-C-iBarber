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
// --- USINGS NECESSÁRIOS PARA EMAIL ---
using MimeKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;

namespace iBarber.Controllers
{
    [Authorize]
    public class AgendamentosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AgendamentosController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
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
        // -----------------------------------------------------------------
        public async Task<IActionResult> MeusAgendamentos()
        {
            var usuarioId = GetCurrentUserId();
            if (usuarioId == null)
            {
                return Unauthorized(); // Se não conseguir pegar o ID, não autoriza
            }

            var meusAgendamentos = await _context.Agendamentos
                .Where(a => a.UsuarioId == usuarioId)
                .Include(a => a.Profissional)
                    .ThenInclude(p => p.Barbearia)
                .Include(a => a.Servico)
                .OrderByDescending(a => a.DataHora)
                .ToListAsync();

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

        // POST: Agendamentos/Create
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
                // -------------------------------------------------------
                // 1. SALVAR NO BANCO
                // -------------------------------------------------------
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

                // -------------------------------------------------------
                // 2. ENVIAR EMAIL DE CONFIRMAÇÃO
                // -------------------------------------------------------
                try
                {
                    // A. Buscar informações detalhadas para o email
                    var usuario = await _context.Usuarios.FindAsync(agendamento.UsuarioId);
                    var profissional = await _context.Profissionais.FindAsync(agendamento.ProfissionalId);

                    // Pega os nomes dos serviços baseados nos IDs selecionados
                    var nomesServicos = await _context.Servicos
                                                .Where(s => servicoIds.Contains(s.Id))
                                                .Select(s => s.Nome)
                                                .ToListAsync();

                    string listaServicos = string.Join(", ", nomesServicos);
                    string dataFormatada = agendamento.DataHora.ToString("dd/MM/yyyy");
                    string horaFormatada = agendamento.DataHora.ToString("HH:mm");

                    // B. Montar o Email
                    var emailMessage = new MimeMessage();
                    var remetenteNome = _configuration["EmailSettings:SenderName"];
                    var remetenteEmail = _configuration["EmailSettings:SenderEmail"];

                    emailMessage.From.Add(new MailboxAddress(remetenteNome, remetenteEmail));
                    emailMessage.To.Add(new MailboxAddress(usuario.Nome, usuario.Email));
                    emailMessage.Subject = "Confirmação de Agendamento - iBarber";

                    emailMessage.Body = new TextPart("html")
                    {
                        Text = $@"
                        <div style='font-family: Arial, sans-serif; color: #333; padding: 20px; border: 1px solid #ddd;'>
                            <h2 style='color: #2c3e50;'>Olá, {usuario.Nome}!</h2>
                            <p>Seu agendamento foi realizado com sucesso.</p>
                            <hr style='border: 0; border-top: 1px solid #eee;'/>
                            <h3>Detalhes do Agendamento:</h3>
                            <p><strong>📅 Data:</strong> {dataFormatada}</p>
                            <p><strong>⏰ Horário:</strong> {horaFormatada}</p>
                            <p><strong>💈 Profissional:</strong> {profissional.Nome}</p>
                            <p><strong>✂️ Serviços:</strong> {listaServicos}</p>
                            <hr style='border: 0; border-top: 1px solid #eee;'/>
                            <p style='font-size: 12px; color: #777;'>Caso precise cancelar, entre em contato com a barbearia.</p>
                        </div>"
                    };

                    // C. Enviar
                    using (var client = new SmtpClient())
                    {
                        // Ignora erro de certificado (SSL) em ambiente de desenvolvimento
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
                    // Se der erro no email, apenas logamos no Output do Visual Studio.
                    System.Diagnostics.Debug.WriteLine("ERRO AO ENVIAR EMAIL: " + ex.Message);
                }
                // -------------------------------------------------------

                return RedirectAposSalvar();
            }

            // Se der erro no Model, recarrega a tela
            var usuarioLogadoRecarregar = _context.Usuarios.FirstOrDefault(u => u.Id == agendamento.UsuarioId);
            if (usuarioLogadoRecarregar != null)
            {
                ViewData["NomeClienteLogado"] = usuarioLogadoRecarregar.Nome;
            }
            ViewData["BarbeariaId"] = new SelectList(_context.Barbearias, "Id", "Nome");

            return View(agendamento);
        }

        // -----------------------------------------------------------------
        // GET: Agendamentos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            // ALTERAÇÃO 1: Usar Include para carregar o Usuário (para podermos exibir o Nome dele)
            var agendamento = await _context.Agendamentos
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (agendamento == null) return NotFound();

            // --- CHECAGEM DE SEGURANÇA ---
            var currentUserId = GetCurrentUserId();
            if (agendamento.UsuarioId != currentUserId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }
            // -----------------------------

            ViewData["ProfissionalId"] = new SelectList(_context.Profissionais, "Id", "Nome", agendamento.ProfissionalId);
            ViewData["ServicoId"] = new SelectList(_context.Servicos, "Id", "Nome", agendamento.ServicoId);

            // ALTERAÇÃO 2: Removida a linha ViewData["UsuarioId"]... 
            // Não precisamos mais carregar a lista de todos os usuários.

            return View(agendamento);
        }

        // -----------------------------------------------------------------
        // POST: Agendamentos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,DataHora,ProfissionalId,ServicoId")] Agendamento agendamento)
        {
            if (id != agendamento.Id) return NotFound();

            // 1. Pega o original para garantir segurança (não mudar o dono)
            var agendamentoOriginal = await _context.Agendamentos
                                                .AsNoTracking()
                                                .FirstOrDefaultAsync(a => a.Id == id);

            if (agendamentoOriginal == null) return NotFound();

            // --- CHECAGEM DE SEGURANÇA ---
            var currentUserId = GetCurrentUserId();
            if (agendamentoOriginal.UsuarioId != currentUserId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }
            // -----------------------------

            if (ModelState.IsValid)
            {
                try
                {
                    // Mantém o dono original
                    agendamento.UsuarioId = agendamentoOriginal.UsuarioId;

                    _context.Update(agendamento);
                    await _context.SaveChangesAsync();

                    // ==================================================================
                    //  ▼▼▼ LÓGICA DE ENVIO DE EMAIL DE ALTERAÇÃO (NOVO) ▼▼▼
                    // ==================================================================
                    try
                    {
                        // A. Precisamos buscar os dados completos (Nomes) novamente no banco
                        //    porque o 'agendamento' que vem do formulário só tem IDs.
                        var agendamentoCompleto = await _context.Agendamentos
                            .Include(a => a.Usuario)
                            .Include(a => a.Profissional)
                            .Include(a => a.Servico)
                            .FirstOrDefaultAsync(a => a.Id == id);

                        if (agendamentoCompleto != null)
                        {
                            string dataFormatada = agendamentoCompleto.DataHora.ToString("dd/MM/yyyy");
                            string horaFormatada = agendamentoCompleto.DataHora.ToString("HH:mm");

                            // B. Montar o Email
                            var emailMessage = new MimeMessage();
                            var remetenteNome = _configuration["EmailSettings:SenderName"];
                            var remetenteEmail = _configuration["EmailSettings:SenderEmail"];

                            emailMessage.From.Add(new MailboxAddress(remetenteNome, remetenteEmail));
                            emailMessage.To.Add(new MailboxAddress(agendamentoCompleto.Usuario.Nome, agendamentoCompleto.Usuario.Email));
                            emailMessage.Subject = "Agendamento Alterado - iBarber";

                            emailMessage.Body = new TextPart("html")
                            {
                                Text = $@"
                        <div style='font-family: Arial, sans-serif; color: #333; padding: 20px; border: 1px solid #ffcc00;'>
                            <h2 style='color: #d35400;'>⚠️ Agendamento Alterado</h2>
                            <p>Olá, <strong>{agendamentoCompleto.Usuario.Nome}</strong>.</p>
                            <p>Os detalhes do seu agendamento foram atualizados:</p>
                            <hr style='border: 0; border-top: 1px solid #eee;'/>
                            <p><strong>📅 Nova Data:</strong> {dataFormatada}</p>
                            <p><strong>⏰ Novo Horário:</strong> {horaFormatada}</p>
                            <p><strong>💈 Profissional:</strong> {agendamentoCompleto.Profissional.Nome}</p>
                            <p><strong>✂️ Serviço:</strong> {agendamentoCompleto.Servico.Nome}</p>
                            <hr style='border: 0; border-top: 1px solid #eee;'/>
                            <p style='font-size: 12px; color: #777;'>Se você não fez essa alteração, entre em contato conosco.</p>
                        </div>"
                            };

                            // C. Enviar
                            using (var client = new SmtpClient())
                            {
                                client.CheckCertificateRevocation = false; // Fix SSL local

                                var servidor = _configuration["EmailSettings:MailServer"];
                                var porta = int.Parse(_configuration["EmailSettings:MailPort"]);
                                var senha = _configuration["EmailSettings:Password"];

                                await client.ConnectAsync(servidor, porta, MailKit.Security.SecureSocketOptions.StartTls);
                                await client.AuthenticateAsync(remetenteEmail, senha);
                                await client.SendAsync(emailMessage);
                                await client.DisconnectAsync(true);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("ERRO AO ENVIAR EMAIL DE EDIÇÃO: " + ex.Message);
                    }
                    // ==================================================================
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AgendamentoExists(agendamento.Id)) return NotFound();
                    else throw;
                }
                return RedirectAposSalvar();
            }

            ViewData["ProfissionalId"] = new SelectList(_context.Profissionais, "Id", "Nome", agendamento.ProfissionalId);
            ViewData["ServicoId"] = new SelectList(_context.Servicos, "Id", "Nome", agendamento.ServicoId);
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
                return Forbid();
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

            // --- CHECAGEM DE SEGURANÇA ---
            var currentUserId = GetCurrentUserId();
            if (agendamento.UsuarioId != currentUserId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }
            // -----------------------------

            _context.Agendamentos.Remove(agendamento);
            await _context.SaveChangesAsync();

            return RedirectAposSalvar();
        }

        private bool AgendamentoExists(int id)
        {
            return _context.Agendamentos.Any(e => e.Id == id);
        }

        // --- ENDPOINTS JSON ---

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
                           .Select(s => new
                           {
                               id = s.Id,
                               nome = s.Nome,
                               preco = s.Preco
                           })
                           .Distinct()
                           .ToList();
            return Json(servicos);
        }

        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> GetHorariosDisponiveis(int profissionalId, string data, int duracaoMinutos)
        {
            if (!DateTime.TryParse(data, out DateTime dataSelecionada))
            {
                return BadRequest(new { message = "Data inválida." });
            }

            if (duracaoMinutos <= 0) return Json(new List<object>());

            // 1. BUSCAR DADOS DO PROFISSIONAL (Para saber o horário dele)
            var profissional = await _context.Profissionais.FindAsync(profissionalId);

            // Se não achar o profissional, retorna vazio
            if (profissional == null) return Json(new List<object>());

            // 2. VERIFICAR SE ELE TRABALHA NESTE DIA DA SEMANA
            // DayOfWeek do C#: 0=Domingo, 1=Segunda, ..., 6=Sábado
            int diaDaSemanaAtual = (int)dataSelecionada.DayOfWeek;

            // Verifica se a string "1,2,3" contem o dia atual
            bool trabalhaHoje = false;
            if (!string.IsNullOrEmpty(profissional.DiasTrabalho))
            {
                var diasArray = profissional.DiasTrabalho.Split(',').Select(int.Parse).ToList();
                if (diasArray.Contains(diaDaSemanaAtual))
                {
                    trabalhaHoje = true;
                }
            }

            // Se o barbeiro não trabalha nesse dia, não retorna horários
            if (!trabalhaHoje)
            {
                return Json(new List<object>());
            }

            // 3. USAR O HORÁRIO DO PROFISSIONAL
            var horaInicio = profissional.HorarioInicio; // Ex: 09:00
            var horaFim = profissional.HorarioFim;       // Ex: 19:00
            var duracaoIntervalo = TimeSpan.FromMinutes(30);
            var duracaoAgendamento = TimeSpan.FromMinutes(duracaoMinutos);

            // Busca os agendamentos já ocupados desse profissional nesse dia
            var agendamentosOcupados = await _context.Agendamentos
                .Where(a => a.ProfissionalId == profissionalId &&
                            a.DataHora.Date == dataSelecionada.Date)
                .OrderBy(a => a.DataHora)
                .Select(a => new
                {
                    Inicio = a.DataHora,
                    Fim = a.DataHora.Add(TimeSpan.FromMinutes(30)) // Assumindo slot de 30min no banco
                })
                .ToListAsync();

            var listaHorarios = new List<object>();

            // Gera a lista de horários baseada no início e fim do profissional
            for (var hora = horaInicio; hora.Add(duracaoAgendamento) <= horaFim; hora = hora.Add(duracaoIntervalo))
            {
                var blocoInicio = dataSelecionada.Date.Add(hora);
                var blocoFim = blocoInicio.Add(duracaoAgendamento);

                // Não mostra horários que já passaram (se for hoje)
                if (blocoInicio <= DateTime.Now) continue;

                bool isOcupado = false;
                foreach (var agendamento in agendamentosOcupados)
                {
                    // Verifica colisão de horário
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