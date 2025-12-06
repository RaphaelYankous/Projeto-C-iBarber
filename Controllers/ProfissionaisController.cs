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
// NOVOS USINGS OBRIGATÓRIOS PARA E-MAIL E CONFIGURAÇÃO
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace iBarber.Controllers
{
    [Authorize(Roles = "Admin, Master")]
    public class ProfissionaisController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration; // 1. Variável de Configuração

        // 2. Construtor atualizado para receber a Configuração
        public ProfissionaisController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: Profissionais
        public async Task<IActionResult> Index(string searchString, int? pageNumber)
        {
            ViewData["CurrentFilter"] = searchString;

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdString, out int userId);

            var query = _context.Profissionais.Include(p => p.Barbearia).AsQueryable();

            if (User.IsInRole("Admin"))
            {
                var adminUser = await _context.Usuarios.FindAsync(userId);
                if (adminUser != null && adminUser.BarbeariaId.HasValue)
                {
                    query = query.Where(p => p.BarbeariaId == adminUser.BarbeariaId);
                }
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(p => p.Nome.Contains(searchString) || p.Email.Contains(searchString));
            }

            int pageSize = 8;
            return View(await PaginatedList<Profissional>.CreateAsync(query.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        // GET: Profissionais/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var profissional = await _context.Profissionais
                .Include(p => p.Barbearia)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (profissional == null) return NotFound();

            return View(profissional);
        }

        // GET: Profissionais/Create
        public async Task<IActionResult> Create()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdString, out int userId);

            var barbeariasQuery = _context.Barbearias.AsQueryable();

            if (User.IsInRole("Admin"))
            {
                var adminUser = await _context.Usuarios.FindAsync(userId);
                if (adminUser != null && adminUser.BarbeariaId.HasValue)
                {
                    barbeariasQuery = barbeariasQuery.Where(b => b.Id == adminUser.BarbeariaId);
                }
            }

            ViewData["BarbeariaId"] = new SelectList(await barbeariasQuery.ToListAsync(), "Id", "Nome");
            return View();
        }

        // POST: Profissionais/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome,Telefone,Email,BarbeariaId,DiasDisponibilidade,HorarioInicio,HorarioFim")] Profissional profissional, string NovoLogin, string NovaSenha)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(NovoLogin) || string.IsNullOrEmpty(NovaSenha))
                {
                    ModelState.AddModelError("", "É obrigatório definir um Login e Senha para o acesso do barbeiro.");
                }
                else if (await _context.Usuarios.AnyAsync(u => u.Login == NovoLogin))
                {
                    ModelState.AddModelError("", "Este login já está em uso. Tente outro.");
                }
                else
                {
                    // 1. Salva o Profissional
                    _context.Add(profissional);
                    await _context.SaveChangesAsync();

                    // 2. Cria o Usuário de acesso vinculado
                    var novoUsuario = new Usuario
                    {
                        Nome = profissional.Nome,
                        Login = NovoLogin,
                        Senha = BCrypt.Net.BCrypt.HashPassword(NovaSenha),
                        Perfil = Perfil.Barbeiro,
                        ProfissionalId = profissional.Id,
                        BarbeariaId = profissional.BarbeariaId,
                        Telefone = profissional.Telefone,
                        Email = profissional.Email // Importante salvar o email no usuário também
                    };

                    _context.Usuarios.Add(novoUsuario);
                    await _context.SaveChangesAsync();

                    // 3. Envia E-mail com as credenciais
                    try
                    {
                        string assunto = "Bem-vindo ao iBarber - Suas Credenciais";
                        string corpo = $@"
                            <h3>Olá, {profissional.Nome}!</h3>
                            <p>Seu cadastro como profissional foi realizado com sucesso.</p>
                            <p>Para acessar o sistema e ver sua agenda, use:</p>
                            <ul>
                                <li><strong>Login:</strong> {NovoLogin}</li>
                                <li><strong>Senha:</strong> {NovaSenha}</li>
                            </ul>
                            <p>Recomendamos trocar sua senha no primeiro acesso.</p>
                            <hr>
                            <p>Equipe iBarber</p>";

                        EnviarEmail(profissional.Email, assunto, corpo);
                    }
                    catch (Exception)
                    {
                        // Se falhar o e-mail, não impede o cadastro, apenas segue
                    }

                    return RedirectToAction(nameof(Index));
                }
            }

            ViewData["BarbeariaId"] = new SelectList(_context.Barbearias, "Id", "Nome", profissional.BarbeariaId);
            return View(profissional);
        }

        // GET: Profissionais/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var profissional = await _context.Profissionais.FindAsync(id);
            if (profissional == null) return NotFound();

            ViewData["BarbeariaId"] = new SelectList(_context.Barbearias, "Id", "Nome", profissional.BarbeariaId);
            return View(profissional);
        }

        // POST: Profissionais/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Telefone,Email,BarbeariaId,DiasDisponibilidade,HorarioInicio,HorarioFim")] Profissional profissional)
        {
            if (id != profissional.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(profissional);
                    await _context.SaveChangesAsync();

                    // Atualiza também o nome/email do usuário vinculado
                    var usuarioVinculado = await _context.Usuarios.FirstOrDefaultAsync(u => u.ProfissionalId == id);
                    if (usuarioVinculado != null)
                    {
                        usuarioVinculado.Nome = profissional.Nome;
                        usuarioVinculado.Email = profissional.Email;
                        _context.Update(usuarioVinculado);
                        await _context.SaveChangesAsync();
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProfissionalExists(profissional.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["BarbeariaId"] = new SelectList(_context.Barbearias, "Id", "Nome", profissional.BarbeariaId);
            return View(profissional);
        }

        // GET: Profissionais/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var profissional = await _context.Profissionais
                .Include(p => p.Barbearia)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (profissional == null) return NotFound();

            return View(profissional);
        }

        // POST: Profissionais/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var profissional = await _context.Profissionais.FindAsync(id);

            // Remove usuário vinculado para não deixar lixo no banco
            var usuarioVinculado = await _context.Usuarios.FirstOrDefaultAsync(u => u.ProfissionalId == id);
            if (usuarioVinculado != null)
            {
                _context.Usuarios.Remove(usuarioVinculado);
            }

            if (profissional != null)
            {
                _context.Profissionais.Remove(profissional);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProfissionalExists(int id)
        {
            return _context.Profissionais.Any(e => e.Id == id);
        }

        // --- MÉTODO AUXILIAR PARA ENVIO DE E-MAIL ---
        // Agora este método vai funcionar pois temos o _configuration declarado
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