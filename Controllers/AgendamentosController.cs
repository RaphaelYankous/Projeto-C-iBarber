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
// USINGS PARA E-MAIL E CONFIGURAÇÃO
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace iBarber.Controllers
{
    [Authorize(Roles = "Admin, Master, Cliente, Barbeiro")]
    public class AgendamentosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AgendamentosController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: Agendamentos
        public async Task<IActionResult> Index(string searchString, int? pageNumber)
        {
            await AtualizarStatusAutomaticamente();
            ViewData["CurrentFilter"] = searchString;

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Login", "Usuarios");
            int userId = int.Parse(userIdString);

            var query = _context.Agendamentos
                .Include(a => a.Profissional).ThenInclude(p => p.Barbearia)
                .Include(a => a.Servico)
                .Include(a => a.Usuario)
                .Include(a => a.Avaliacao)
                .AsQueryable();

            if (User.IsInRole("Admin"))
            {
                query = query.Where(a => a.Profissional.Barbearia.AdminId == userId || a.UsuarioId == userId);
            }
            else if (User.IsInRole("Barbeiro"))
            {
                var usuarioLogado = await _context.Usuarios.FindAsync(userId);
                if (usuarioLogado != null && usuarioLogado.ProfissionalId.HasValue)
                    query = query.Where(a => a.ProfissionalId == usuarioLogado.ProfissionalId);
            }
            else if (!User.IsInRole("Master")) // Se for Cliente
            {
                query = query.Where(a => a.UsuarioId == userId);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(a => a.Usuario.Nome.Contains(searchString)
                                      || a.Profissional.Nome.Contains(searchString)
                                      || a.Servico.Nome.Contains(searchString)
                                      || a.Profissional.Barbearia.Nome.Contains(searchString));
            }

            if (User.IsInRole("Cliente")) return RedirectToAction(nameof(MeusAgendamentos));

            else if (User.IsInRole("Barbeiro"))
            {
                var usuarioLogado = await _context.Usuarios.FindAsync(userId);
                if (usuarioLogado != null && usuarioLogado.ProfissionalId.HasValue)
                    query = query.Where(a => a.ProfissionalId == usuarioLogado.ProfissionalId);
                else
                    query = query.Where(a => a.Id == 0);
            }

            ViewData["CurrentFilter"] = searchString;
            query = query.OrderByDescending(a => a.DataHora);
            int pageSize = 10;
            return View(await PaginatedList<Agendamento>.CreateAsync(query.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        // GET: Agendamentos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var agendamento = await _context.Agendamentos
                .Include(a => a.Profissional)
                    .ThenInclude(p => p.Barbearia) // Incluímos Barbearia para evitar erro de referência nula
                .Include(a => a.Servico)
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (agendamento == null) return NotFound();

            // 1. Master vê tudo
            if (User.IsInRole("Master")) return View(agendamento);

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdString, out int userId);
            var usuarioLogado = await _context.Usuarios.FindAsync(userId);

            // 2. Lógica do Admin
            if (User.IsInRole("Admin") && usuarioLogado != null && usuarioLogado.BarbeariaId.HasValue)
            {
                bool ehDaMinhaBarbearia = agendamento.Profissional.BarbeariaId == usuarioLogado.BarbeariaId;
                bool ehMeuAgendamentoPessoal = agendamento.UsuarioId == userId;

                if (!ehDaMinhaBarbearia && !ehMeuAgendamentoPessoal) return NotFound();
            }
            // 3. Lógica do Barbeiro (A PARTE QUE FALTAVA)
            else if (User.IsInRole("Barbeiro") && usuarioLogado != null)
            {
                // O barbeiro só pode ver detalhes se o agendamento for DELE
                if (agendamento.ProfissionalId != usuarioLogado.ProfissionalId)
                {
                    return NotFound();
                }
            }
            // 4. Lógica do Cliente (Padrão)
            else if (agendamento.UsuarioId != userId)
            {
                return NotFound();
            }

            return View(agendamento);
        }

        // GET: Agendamentos/SelecionarBarbearia
        [AllowAnonymous]
        public async Task<IActionResult> SelecionarBarbearia(string searchString, double? latCliente, double? lonCliente)
        {
            ViewData["CurrentFilter"] = searchString;
            var barbearias = await _context.Barbearias.AsNoTracking().ToListAsync();

            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.ToLower();
                barbearias = barbearias.Where(b =>
                    b.Nome.ToLower().Contains(searchString) ||
                    b.Bairro.ToLower().Contains(searchString) ||
                    b.Cidade.ToLower().Contains(searchString)
                ).ToList();
            }
            if (latCliente.HasValue && lonCliente.HasValue)
            {
                foreach (var b in barbearias)
                {
                    if (b.Latitude.HasValue && b.Longitude.HasValue)
                        b.DistanciaKm = CalcularDistancia(latCliente.Value, lonCliente.Value, b.Latitude.Value, b.Longitude.Value);
                }
                barbearias = barbearias.OrderBy(b => b.DistanciaKm ?? double.MaxValue).ToList();
                ViewData["Ordenacao"] = "Proximidade";
            }
            else
            {
                barbearias = barbearias.OrderBy(b => b.Nome).ToList();
            }
            return View(barbearias);
        }

        private double CalcularDistancia(double lat1, double lon1, double lat2, double lon2)
        {
            var R = 6371;
            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) + Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private double ToRadians(double angle) => Math.PI * angle / 180.0;

        // GET: Agendamentos/Create
        public async Task<IActionResult> Create(int? barbeariaId)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdString, out int userId);
            var usuario = await _context.Usuarios.FindAsync(userId);

            if (usuario != null) ViewData["NomeClienteLogado"] = usuario.Nome;

            var barbeariasQuery = _context.Barbearias.AsQueryable();
            var profissionaisQuery = _context.Profissionais.AsQueryable();

            if (User.IsInRole("Admin") && usuario != null && usuario.BarbeariaId.HasValue)
                barbeariaId = usuario.BarbeariaId.Value;

            if (barbeariaId.HasValue)
            {
                barbeariasQuery = barbeariasQuery.Where(b => b.Id == barbeariaId.Value);
                profissionaisQuery = profissionaisQuery.Where(p => p.BarbeariaId == barbeariaId.Value);
                ViewData["BarbeariaPreSelecionada"] = true;
            }

            ViewData["BarbeariaId"] = new SelectList(await barbeariasQuery.ToListAsync(), "Id", "Nome", barbeariaId);
            ViewData["ProfissionalId"] = new SelectList(await profissionaisQuery.ToListAsync(), "Id", "Nome");

            return View(new Agendamento());
        }

        // POST: Agendamentos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DataHora,ProfissionalId")] Agendamento agendamento, string ServicosSelecionados)
        {
            int usuarioId = 0;
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out usuarioId))
                ModelState.AddModelError(string.Empty, "Não foi possível identificar o cliente logado.");
            else
                agendamento.UsuarioId = usuarioId;

            var servicoIds = ServicosSelecionados?.Split(',')
                                                  .Where(s => int.TryParse(s.Trim(), out _))
                                                  .Select(int.Parse)
                                                  .ToList() ?? new List<int>();

            if (!servicoIds.Any()) ModelState.AddModelError(string.Empty, "Selecione pelo menos um serviço.");

            if (ModelState.IsValid)
            {
                var servicosInfos = _context.Servicos.Where(s => servicoIds.Contains(s.Id))
                    .ToDictionary(s => s.Id, s => s.DuracaoEmMinutos);

                var dataHoraInicio = agendamento.DataHora;
                int duracaoTotal = 0;
                foreach (var sId in servicoIds)
                    duracaoTotal += servicosInfos.ContainsKey(sId) ? servicosInfos[sId] : 30;

                var dataHoraFim = dataHoraInicio.AddMinutes(duracaoTotal);

                bool conflito = await _context.Agendamentos.AnyAsync(a =>
                    a.ProfissionalId == agendamento.ProfissionalId &&
                    a.Status != StatusAgendamento.Cancelado &&
                    a.DataHora < dataHoraFim &&
                    a.DataHora.AddMinutes(a.Servico.DuracaoEmMinutos) > dataHoraInicio
                );

                if (conflito)
                {
                    ModelState.AddModelError("", "Desculpe, este horário acabou de ser ocupado. Por favor, escolha outro.");
                }
                else
                {
                    var cursorHora = dataHoraInicio;
                    var nomesServicos = new List<string>();

                    foreach (var servicoId in servicoIds)
                    {
                        var novoAgendamento = new Agendamento
                        {
                            DataHora = cursorHora,
                            ProfissionalId = agendamento.ProfissionalId,
                            UsuarioId = agendamento.UsuarioId,
                            ServicoId = servicoId
                        };
                        _context.Add(novoAgendamento);

                        if (servicosInfos.ContainsKey(servicoId))
                        {
                            var servicoNome = _context.Servicos.Where(s => s.Id == servicoId).Select(s => s.Nome).FirstOrDefault();
                            if (servicoNome != null) nomesServicos.Add(servicoNome);
                        }

                        int duracao = servicosInfos.ContainsKey(servicoId) ? servicosInfos[servicoId] : 30;
                        cursorHora = cursorHora.AddMinutes(duracao);
                    }

                    await _context.SaveChangesAsync();

                    // --- E-MAIL CONFIRMAÇÃO ---
                    try
                    {
                        var usuario = await _context.Usuarios.FindAsync(usuarioId);
                        var profissional = await _context.Profissionais.FindAsync(agendamento.ProfissionalId);

                        if (usuario != null && !string.IsNullOrEmpty(usuario.Email))
                        {
                            string servicosTexto = string.Join(", ", nomesServicos);
                            string assunto = "✅ Agendamento Confirmado - iBarber";
                            string corpo = $@"
                                <div style='font-family: Arial, sans-serif; color: #333;'>
                                    <h2 style='color: #2c3e50;'>Olá, {usuario.Nome}! 👋</h2>
                                    <p style='font-size: 16px;'>Seu horário foi reservado com sucesso.</p>
                                    <div style='background-color: #f8f9fa; padding: 15px; border-radius: 8px; border-left: 5px solid #28a745;'>
                                        <p style='margin: 5px 0;'><strong>📅 Data:</strong> {dataHoraInicio:dd/MM/yyyy}</p>
                                        <p style='margin: 5px 0;'><strong>⏰ Horário:</strong> {dataHoraInicio:HH:mm}</p>
                                        <p style='margin: 5px 0;'><strong>✂️ Profissional:</strong> {profissional?.Nome}</p>
                                        <p style='margin: 5px 0;'><strong>💈 Serviços:</strong> {servicosTexto}</p>
                                    </div>
                                    <br>
                                    <p style='color: #666; font-size: 14px;'>⚠️ Caso precise cancelar, entre em contato com a barbearia com antecedência.</p>
                                    <hr style='border: 0; border-top: 1px solid #eee;'>
                                    <p style='font-size: 12px; color: #999;'>Equipe iBarber 💈</p>
                                </div>";
                            EnviarEmail(usuario.Email, assunto, corpo);
                        }
                    }
                    catch (Exception) { }

                    if (User.IsInRole("Cliente")) return RedirectToAction(nameof(MeusAgendamentos));
                    return RedirectToAction(nameof(Index));
                }
            }

            var usuarioRecarregar = await _context.Usuarios.FindAsync(usuarioId);
            if (usuarioRecarregar != null) ViewData["NomeClienteLogado"] = usuarioRecarregar.Nome;
            var barbeariasQuery = _context.Barbearias.AsQueryable();
            if (User.IsInRole("Admin") && usuarioRecarregar != null && usuarioRecarregar.BarbeariaId.HasValue)
                barbeariasQuery = barbeariasQuery.Where(b => b.Id == usuarioRecarregar.BarbeariaId);

            ViewData["BarbeariaId"] = new SelectList(await barbeariasQuery.ToListAsync(), "Id", "Nome", agendamento.Profissional?.BarbeariaId);
            return View(agendamento);
        }

        // GET: Agendamentos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var agendamento = await _context.Agendamentos
                .Include(a => a.Profissional).Include(a => a.Servico).Include(a => a.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (agendamento == null) return NotFound();

            if (!User.IsInRole("Master"))
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);
                var usuarioLogado = await _context.Usuarios.FindAsync(userId);

                if (User.IsInRole("Admin") && usuarioLogado != null && usuarioLogado.BarbeariaId.HasValue)
                {
                    bool ehDaMinhaBarbearia = agendamento.Profissional.BarbeariaId == usuarioLogado.BarbeariaId;
                    bool ehMeuAgendamento = agendamento.UsuarioId == userId;
                    if (!ehDaMinhaBarbearia && !ehMeuAgendamento) return NotFound();
                }
                else if (agendamento.UsuarioId != userId) return NotFound();
            }

            var barbeariasQuery = _context.Barbearias.AsQueryable();
            if (User.IsInRole("Admin"))
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);
                var usuario = await _context.Usuarios.FindAsync(userId);
                if (usuario != null && usuario.BarbeariaId.HasValue)
                    barbeariasQuery = barbeariasQuery.Where(b => b.Id == usuario.BarbeariaId);
            }

            ViewData["BarbeariaId"] = new SelectList(await barbeariasQuery.ToListAsync(), "Id", "Nome", agendamento.Profissional?.BarbeariaId);
            return View(agendamento);
        }

        // POST: Agendamentos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DataHora,ProfissionalId,ServicoId,UsuarioId")] Agendamento agendamento)
        {
            if (id != agendamento.Id) return NotFound();

            // 1. Buscando o agendamento original com Includes para checagem de permissão e status
            // Usamos AsNoTracking para evitar problemas de rastreamento com o agendamento que veio da View
            var agendamentoOriginal = await _context.Agendamentos
                .Include(a => a.Profissional).ThenInclude(p => p.Barbearia)
                .AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);

            if (agendamentoOriginal == null) return NotFound();

            // 2. Checando o Status: Não permite edição se já Cancelado ou Concluído
            if (agendamentoOriginal.Status == StatusAgendamento.Cancelado || agendamentoOriginal.Status == StatusAgendamento.Concluido)
            {
                ModelState.AddModelError(string.Empty, "Não é possível editar um agendamento cancelado ou concluído.");
                // Retornar à View com erro, carregando os dados necessários
                ViewData["BarbeariaId"] = new SelectList(await _context.Barbearias.ToListAsync(), "Id", "Nome", agendamento.Profissional?.BarbeariaId);
                return View(agendamento);
            }

            // 3. Checando a Autorização (Segurança para POST)
            if (!User.IsInRole("Master"))
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);
                var usuarioLogado = await _context.Usuarios.FindAsync(userId);

                bool isAuthorized = false;

                // Admin
                if (User.IsInRole("Admin") && usuarioLogado != null && usuarioLogado.BarbeariaId.HasValue)
                {
                    bool ehDaMinhaBarbearia = agendamentoOriginal.Profissional.BarbeariaId == usuarioLogado.BarbeariaId;
                    bool ehMeuAgendamento = agendamentoOriginal.UsuarioId == userId;
                    if (ehDaMinhaBarbearia || ehMeuAgendamento) isAuthorized = true;
                }
                // Cliente
                else if (agendamentoOriginal.UsuarioId == userId)
                {
                    isAuthorized = true;
                }
                // Barbeiro
                else if (User.IsInRole("Barbeiro") && usuarioLogado != null && usuarioLogado.ProfissionalId.HasValue && agendamentoOriginal.ProfissionalId == usuarioLogado.ProfissionalId)
                {
                    isAuthorized = true;
                }

                if (!isAuthorized) return NotFound();
            }
            // Fim da checagem de autorização

            if (ModelState.IsValid)
            {
                try
                {
                    // Atribui o status original (garantido pela checagem acima que não é Cancelado/Concluido)
                    agendamento.Status = agendamentoOriginal.Status;

                    _context.Update(agendamento);
                    await _context.SaveChangesAsync();

                    // --- E-MAIL EDIÇÃO ---
                    try
                    {
                        var dadosCompletos = await _context.Agendamentos
                            .Include(a => a.Usuario).Include(a => a.Servico).Include(a => a.Profissional)
                            .FirstOrDefaultAsync(a => a.Id == id);

                        if (dadosCompletos != null && dadosCompletos.Usuario != null && !string.IsNullOrEmpty(dadosCompletos.Usuario.Email))
                        {
                            string assunto = "🔄 Agendamento Alterado - iBarber";
                            string corpo = $@"
                                <div style='font-family: Arial, sans-serif; color: #333;'>
                                    <h2 style='color: #0d6efd;'>Olá, {dadosCompletos.Usuario.Nome}!</h2>
                                    <p style='font-size: 16px;'>Houve uma alteração no seu agendamento.</p>
                                    <div style='background-color: #f8f9fa; padding: 15px; border-radius: 8px; border-left: 5px solid #0d6efd;'>
                                        <p style='margin: 5px 0;'><strong>📅 Nova Data:</strong> {dadosCompletos.DataHora:dd/MM/yyyy}</p>
                                        <p style='margin: 5px 0;'><strong>⏰ Novo Horário:</strong> {dadosCompletos.DataHora:HH:mm}</p>
                                        <p style='margin: 5px 0;'><strong>✂️ Profissional:</strong> {dadosCompletos.Profissional.Nome}</p>
                                        <p style='margin: 5px 0;'><strong>💈 Serviço:</strong> {dadosCompletos.Servico.Nome}</p>
                                    </div>
                                    <br>
                                    <p style='color: #666; font-size: 14px;'>⚠️ Caso não tenha solicitado essa alteração, entre em contato imediatamente.</p>
                                    <hr style='border: 0; border-top: 1px solid #eee;'>
                                    <p style='font-size: 12px; color: #999;'>Equipe iBarber 💈</p>
                                </div>";
                            EnviarEmail(dadosCompletos.Usuario.Email, assunto, corpo);
                        }
                    }
                    catch (Exception) { }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Agendamentos.Any(e => e.Id == agendamento.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["BarbeariaId"] = new SelectList(await _context.Barbearias.ToListAsync(), "Id", "Nome", agendamento.Profissional?.BarbeariaId);
            return View(agendamento);
        }

        // GET: Agendamentos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var agendamento = await _context.Agendamentos
                .Include(a => a.Profissional).Include(a => a.Servico).Include(a => a.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (agendamento == null) return NotFound();
            return View(agendamento);
        }

        // POST: Agendamentos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var agendamento = await _context.Agendamentos.FindAsync(id);
            if (agendamento != null)
            {
                _context.Agendamentos.Remove(agendamento);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            var agendamento = await _context.Agendamentos
                .Include(a => a.Usuario).Include(a => a.Servico).Include(a => a.Profissional)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (agendamento == null) return NotFound();

            agendamento.Status = StatusAgendamento.Cancelado;
            _context.Update(agendamento);
            await _context.SaveChangesAsync();

            // --- E-MAIL CANCELAMENTO ---
            try
            {
                if (agendamento.Usuario != null && !string.IsNullOrEmpty(agendamento.Usuario.Email))
                {
                    string assunto = "❌ Agendamento Cancelado - iBarber";
                    string corpo = $@"
                        <div style='font-family: Arial, sans-serif; color: #333;'>
                            <h2 style='color: #dc3545;'>Olá, {agendamento.Usuario.Nome}.</h2>
                            <p style='font-size: 16px;'>O agendamento abaixo foi <strong>CANCELADO</strong>.</p>
                            <div style='background-color: #fff5f5; padding: 15px; border-radius: 8px; border-left: 5px solid #dc3545;'>
                                <p style='margin: 5px 0;'><strong>💈 Serviço:</strong> {agendamento.Servico.Nome}</p>
                                <p style='margin: 5px 0;'><strong>📅 Data:</strong> {agendamento.DataHora:dd/MM/yyyy}</p>
                                <p style='margin: 5px 0;'><strong>⏰ Horário:</strong> {agendamento.DataHora:HH:mm}</p>
                            </div>
                            <br>
                            <p style='color: #666; font-size: 14px;'>Esperamos te ver em breve para um novo agendamento! 👋</p>
                            <hr style='border: 0; border-top: 1px solid #eee;'>
                            <p style='font-size: 12px; color: #999;'>Equipe iBarber 💈</p>
                        </div>";
                    EnviarEmail(agendamento.Usuario.Email, assunto, corpo);
                }
            }
            catch { }
            return RedirectToAction(nameof(Index));
        }

        // --- MÉTODOS AUXILIARES E JSON ---

        [HttpGet]
        public IActionResult GetProfissionaisPorBarbearia(int barbeariaId)
        {
            var profissionais = _context.Profissionais.Where(p => p.BarbeariaId == barbeariaId)
                                        .Select(p => new { id = p.Id, nome = p.Nome, disponibilidade = (int)p.DiasDisponibilidade }).ToList();
            return Json(profissionais);
        }

        [HttpGet]
        public IActionResult GetServicosDetalhesPorBarbearia(int barbeariaId)
        {
            var servicos = _context.Servicos.Where(s => s.BarbeariaId == barbeariaId)
                            .Select(s => new { id = s.Id, nome = s.Nome, preco = s.Preco, duracao = s.DuracaoEmMinutos }).Distinct().ToList();
            return Json(servicos);
        }

        // --- ESTE É O MÉTODO QUE FOI CORRIGIDO AGORA ---
        [HttpGet]
        public async Task<IActionResult> GetHorariosDisponiveis(int profissionalId, string data, int duracaoMinutos)
        {
            if (!DateTime.TryParse(data, out DateTime dataSelecionada)) return BadRequest(new { message = "Data inválida." });
            if (duracaoMinutos <= 0) return Json(new List<object>());

            var profissional = await _context.Profissionais.Include(p => p.Barbearia).FirstOrDefaultAsync(p => p.Id == profissionalId);
            if (profissional == null) return NotFound();

            // 1. AQUI ESTÁ A CORREÇÃO: Verificamos se ele trabalha neste dia
            if (!VerificarSeTrabalhaNoDia(profissional.DiasDisponibilidade, dataSelecionada.DayOfWeek))
            {
                return Json(new List<object>()); // Retorna lista vazia
            }

            TimeSpan horaInicio = profissional.HorarioInicio ?? profissional.Barbearia.Abertura;
            TimeSpan horaFim = profissional.HorarioFim ?? profissional.Barbearia.Fechamento;
            var duracaoIntervalo = TimeSpan.FromMinutes(30);
            var duracaoServico = TimeSpan.FromMinutes(duracaoMinutos);

            var agendamentosDoDia = await _context.Agendamentos
                .Where(a => a.ProfissionalId == profissionalId && a.DataHora.Date == dataSelecionada.Date && a.Status != StatusAgendamento.Cancelado)
                .Select(a => new { Inicio = a.DataHora, Fim = a.DataHora.AddMinutes(a.Servico.DuracaoEmMinutos) })
                .ToListAsync();

            var bloqueiosDoDia = await _context.BloqueiosAgenda
                .Where(b => b.ProfissionalId == profissionalId && b.DataHoraInicio.Date == dataSelecionada.Date)
                .Select(b => new { Inicio = b.DataHoraInicio, Fim = b.DataHoraFim })
                .ToListAsync();

            var listaHorarios = new List<object>();

            for (var hora = horaInicio; hora.Add(duracaoServico) <= horaFim; hora = hora.Add(duracaoIntervalo))
            {
                var slotInicio = dataSelecionada.Date.Add(hora);
                var slotFim = slotInicio.Add(duracaoServico);
                if (slotInicio <= DateTime.Now) continue;

                bool isOcupado = false;
                foreach (var agendamento in agendamentosDoDia) { if (slotInicio < agendamento.Fim && slotFim > agendamento.Inicio) { isOcupado = true; break; } }
                if (!isOcupado) { foreach (var bloqueio in bloqueiosDoDia) { if (slotInicio < bloqueio.Fim && slotFim > bloqueio.Inicio) { isOcupado = true; break; } } }

                listaHorarios.Add(new
                {
                    horario = hora.ToString(@"hh\:mm"),
                    dataHoraCompleta = slotInicio.ToString("yyyy-MM-ddTHH:mm:ss"),
                    disponivel = !isOcupado
                });
            }
            return Json(listaHorarios);
        }

        // MÉTODO AUXILIAR PARA VERIFICAR OS DIAS DA SEMANA
        private bool VerificarSeTrabalhaNoDia(DiaSemana diasConfigurados, DayOfWeek diaDaSemanaCsharp)
        {
            DiaSemana diaCorrespondente;
            switch (diaDaSemanaCsharp)
            {
                case DayOfWeek.Sunday: diaCorrespondente = DiaSemana.Domingo; break;
                case DayOfWeek.Monday: diaCorrespondente = DiaSemana.Segunda; break;
                case DayOfWeek.Tuesday: diaCorrespondente = DiaSemana.Terca; break;
                case DayOfWeek.Wednesday: diaCorrespondente = DiaSemana.Quarta; break;
                case DayOfWeek.Thursday: diaCorrespondente = DiaSemana.Quinta; break;
                case DayOfWeek.Friday: diaCorrespondente = DiaSemana.Sexta; break;
                case DayOfWeek.Saturday: diaCorrespondente = DiaSemana.Sabado; break;
                default: return false;
            }
            return (diasConfigurados & diaCorrespondente) == diaCorrespondente;
        }

        public IActionResult Calendario() { return View(); }

        [HttpGet]
        public async Task<IActionResult> GetEventosCalendario()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdString, out int userId);
            var query = _context.Agendamentos.Include(a => a.Usuario).Include(a => a.Servico).AsQueryable();
            query = query.Where(a => a.UsuarioId == userId);

            var eventos = await query.Select(a => new
            {
                id = a.Id,
                title = a.Usuario.Nome + " - " + a.Servico.Nome,
                start = a.DataHora.ToString("yyyy-MM-ddTHH:mm:ss"),
                end = a.DataHora.AddMinutes(a.Servico.DuracaoEmMinutos).ToString("yyyy-MM-ddTHH:mm:ss"),
                color = "#0d6efd"
            }).ToListAsync();
            return Json(eventos);
        }

        // GET: Agendamentos/MeusAgendamentos
        public async Task<IActionResult> MeusAgendamentos(int? pageNumber)
        {
            await AtualizarStatusAutomaticamente();
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return RedirectToAction("Login", "Usuarios");
            int userId = int.Parse(userIdClaim.Value);

            var agendamentos = _context.Agendamentos
                .Include(a => a.Profissional).Include(a => a.Servico).Include(a => a.Usuario).Include(a => a.Avaliacao)
                .Where(a => a.UsuarioId == userId).OrderByDescending(a => a.DataHora);

            int pageSize = 5;
            return View(await PaginatedList<Agendamento>.CreateAsync(agendamentos.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        // GET: Agendamentos/Dashboard
        [Authorize(Roles = "Barbeiro")]
        public async Task<IActionResult> Dashboard(DateTime? data)
        {
            DateTime dataFiltro = data ?? DateTime.Today;
            ViewData["DataSelecionada"] = dataFiltro.ToString("yyyy-MM-dd");
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId)) return RedirectToAction("Login", "Usuarios");

            var usuarioLogado = await _context.Usuarios.FindAsync(userId);
            if (usuarioLogado == null || !usuarioLogado.ProfissionalId.HasValue)
                return View("Error", new ErrorViewModel { RequestId = "Acesso negado: Seu usuário não está configurado como Barbeiro." });

            var agendamentos = await _context.Agendamentos
                .Include(a => a.Usuario).Include(a => a.Servico)
                .Where(a => a.ProfissionalId == usuarioLogado.ProfissionalId && a.DataHora.Date == dataFiltro.Date)
                .OrderBy(a => a.DataHora).ToListAsync();

            return View(agendamentos);
        }

        private async Task AtualizarStatusAutomaticamente()
        {
            var agora = DateTime.Now;
            var agendamentosPendentes = await _context.Agendamentos
                .Include(a => a.Servico)
                .Where(a => a.Status != StatusAgendamento.Concluido && a.Status != StatusAgendamento.Cancelado && a.DataHora < agora)
                .ToListAsync();

            bool houveAlteracao = false;
            foreach (var item in agendamentosPendentes)
            {
                int duracao = item.Servico?.DuracaoEmMinutos ?? 30;
                DateTime horaTermino = item.DataHora.AddMinutes(duracao);
                if (agora > horaTermino) { item.Status = StatusAgendamento.Concluido; _context.Update(item); houveAlteracao = true; }
            }
            if (houveAlteracao) await _context.SaveChangesAsync();
        }

        private void EnviarEmail(string destinatario, string assunto, string corpo)
        {
            var settings = _configuration.GetSection("EmailSettings");
            using (var mensagem = new MailMessage())
            {
                mensagem.To.Add(new MailAddress(destinatario));
                mensagem.From = new MailAddress(settings["SenderEmail"], settings["SenderName"]);
                mensagem.Subject = assunto;
                mensagem.Body = corpo;
                mensagem.IsBodyHtml = true;

                using (var clienteSmtp = new SmtpClient(settings["MailServer"]))
                {
                    clienteSmtp.Port = int.Parse(settings["MailPort"]);
                    clienteSmtp.Credentials = new NetworkCredential(settings["SenderEmail"], settings["Password"]);
                    clienteSmtp.EnableSsl = true;
                    clienteSmtp.Send(mensagem);
                }
            }
        }
    }
}