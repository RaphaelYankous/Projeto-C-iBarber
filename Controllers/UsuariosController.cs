using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using iBarber.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
// NOVOS USINGS NECESSÁRIOS:
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace iBarber.Controllers
{
    [Authorize(Roles = "Admin, Master")]
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;
        // 1. Variável para ler o appsettings.json
        private readonly IConfiguration _configuration;

        // 2. Construtor atualizado para receber IConfiguration
        public UsuariosController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: Usuarios
        public async Task<IActionResult> Index(string searchString, int? pageNumber)
        {
            ViewData["CurrentFilter"] = searchString;

            var query = _context.Usuarios.AsQueryable();

            if (!User.IsInRole("Master"))
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);
                var adminLogado = await _context.Usuarios.FindAsync(userId);

                if (User.IsInRole("Admin"))
                {
                    if (adminLogado != null && adminLogado.BarbeariaId.HasValue)
                    {
                        query = query.Where(u => u.BarbeariaId == adminLogado.BarbeariaId);
                    }
                    else
                    {
                        query = query.Where(u => u.Id == userId);
                    }
                }
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(u => u.Nome.Contains(searchString) || u.Login.Contains(searchString));
            }

            query = query.OrderBy(u => u.Nome);

            int pageSize = 8;
            return View(await PaginatedList<Usuario>.CreateAsync(query.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(Usuario usuario)
        {
            var dados = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Login == usuario.Login);

            if (dados == null)
            {
                ViewBag.Mensagem = "Usuário ou senha errados";
                return View();
            }

            bool senhaOk = BCrypt.Net.BCrypt.Verify(usuario.Senha, dados.Senha);

            if (senhaOk)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, dados.Nome),
                    new Claim(ClaimTypes.NameIdentifier, dados.Id.ToString()),
                    new Claim(ClaimTypes.Role, dados.Perfil.ToString())
                };

                if (dados.Perfil == Perfil.Master)
                {
                    claims.Add(new Claim(ClaimTypes.Role, Perfil.Admin.ToString()));
                }

                var usuarioIdentity = new ClaimsIdentity(claims, "login");
                ClaimsPrincipal principal = new ClaimsPrincipal(usuarioIdentity);

                var props = new AuthenticationProperties
                {
                    AllowRefresh = true,
                    ExpiresUtc = DateTime.UtcNow.ToLocalTime().AddHours(8),
                    IsPersistent = true
                };

                await HttpContext.SignInAsync(principal, props);

                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Mensagem = "Usuário ou senha errados";
            }

            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login", "Usuarios");
        }

        // ============================================================
        //  INÍCIO DAS NOVAS FUNÇÕES (RECUPERAÇÃO DE SENHA)
        // ============================================================

        [AllowAnonymous]
        public IActionResult EsqueceuSenha()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EsqueceuSenha(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ViewBag.Mensagem = "Por favor, informe o e-mail.";
                return View();
            }

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

            if (usuario != null)
            {
                // Gera token
                string token = Guid.NewGuid().ToString();
                usuario.TokenRecuperacao = token;
                usuario.DataExpiracaoToken = DateTime.UtcNow.AddHours(1);

                _context.Update(usuario);
                await _context.SaveChangesAsync();

                // Monta Link
                string link = Url.Action("RedefinirSenha", "Usuarios", new { token = token }, protocol: HttpContext.Request.Scheme);
                string corpoEmail = $"<h3>Recuperação de Senha - iBarber</h3><p>Clique no link abaixo para redefinir sua senha:</p><p><a href='{link}'>Redefinir Minha Senha</a></p>";

                try
                {
                    EnviarEmail(usuario.Email, "Redefinição de Senha", corpoEmail);
                    ViewBag.Mensagem = "Link de recuperação enviado para o seu e-mail.";
                }
                catch
                {
                    ViewBag.Mensagem = "Erro ao enviar e-mail. Verifique as configurações.";
                }
            }
            else
            {
                // Mensagem genérica para segurança
                ViewBag.Mensagem = "Se o e-mail estiver cadastrado, você receberá um link.";
            }

            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> RedefinirSenha(string token)
        {
            if (string.IsNullOrEmpty(token)) return RedirectToAction("Login");

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.TokenRecuperacao == token && u.DataExpiracaoToken > DateTime.UtcNow);

            if (usuario == null)
            {
                ViewBag.Mensagem = "Link inválido ou expirado.";
                return View("Login");
            }

            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RedefinirSenha(string token, string novaSenha, string confirmaSenha)
        {
            if (novaSenha != confirmaSenha)
            {
                ViewBag.Mensagem = "As senhas não coincidem.";
                ViewBag.Token = token;
                return View();
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.TokenRecuperacao == token && u.DataExpiracaoToken > DateTime.UtcNow);

            if (usuario == null)
            {
                ViewBag.Mensagem = "Link inválido ou expirado.";
                return RedirectToAction("Login");
            }

            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(novaSenha);
            usuario.TokenRecuperacao = null;
            usuario.DataExpiracaoToken = null;

            _context.Update(usuario);
            await _context.SaveChangesAsync();

            ViewBag.Mensagem = "Senha alterada com sucesso! Faça login.";
            return View("Login");
        }

        // ============================================================
        //  FIM DAS NOVAS FUNÇÕES
        // ============================================================

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var usuarioAlvo = await _context.Usuarios.FirstOrDefaultAsync(m => m.Id == id);
            if (usuarioAlvo == null) return NotFound();

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdString, out int userId);
            var adminLogado = await _context.Usuarios.FindAsync(userId);

            if (User.IsInRole("Admin") && adminLogado != null && adminLogado.BarbeariaId.HasValue)
            {
                if (usuarioAlvo.BarbeariaId != adminLogado.BarbeariaId)
                {
                    return NotFound();
                }
            }
            return View(usuarioAlvo);
        }

        [AllowAnonymous]
        // GET: Usuarios/Create
        public IActionResult Create()
        {
            if (User.IsInRole("Admin"))
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var admin = _context.Usuarios.Find(userId);
                var profissionais = _context.Profissionais
                    .Where(p => p.BarbeariaId == admin.BarbeariaId)
                    .ToList();

                ViewData["ProfissionalId"] = new SelectList(profissionais, "Id", "Nome");
            }
            return View();
        }

        // POST: Usuarios/Create
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        // 3. ATENÇÃO: Adicionei "Email" aqui no Bind
        public async Task<IActionResult> Create([Bind("Id,Login,Nome,Senha,Perfil,CPF,Telefone,CEP,Endereco,Numero,Complemento,Bairro,Cidade,UF,ProfissionalId,Email")] Usuario usuario)
        {
            bool ehMaster = User.Identity.IsAuthenticated && User.IsInRole("Master");

            if (!ehMaster)
            {
                usuario.Perfil = Perfil.Cliente;
                usuario.BarbeariaId = null;
            }

            if (string.IsNullOrEmpty(usuario.Senha))
            {
                ModelState.AddModelError("Senha", "Obrigatório inserir uma senha");
            }

            if (ModelState.IsValid)
            {
                usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
                _context.Add(usuario);
                await _context.SaveChangesAsync();

                if (!User.Identity.IsAuthenticated)
                {
                    return RedirectToAction(nameof(Login));
                }

                return RedirectToAction(nameof(Index));
            }

            // Caso falhe a validação, recarrega a view
            if (User.IsInRole("Admin") && User.Identity.IsAuthenticated)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var admin = _context.Usuarios.Find(userId);
                var profissionais = _context.Profissionais
                   .Where(p => p.BarbeariaId == admin.BarbeariaId)
                   .ToList();
                ViewData["ProfissionalId"] = new SelectList(profissionais, "Id", "Nome");
            }

            return View(usuario);
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var usuarioAlvo = await _context.Usuarios.FindAsync(id);
            if (usuarioAlvo == null) return NotFound();

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdString, out int userId);
            var adminLogado = await _context.Usuarios.FindAsync(userId);

            if (User.IsInRole("Master"))
            {
                return View(usuarioAlvo);
            }

            if (User.IsInRole("Admin") && adminLogado != null && adminLogado.BarbeariaId.HasValue)
            {
                if (usuarioAlvo.BarbeariaId != adminLogado.BarbeariaId)
                {
                    return NotFound();
                }
            }
            return View(usuarioAlvo);
        }

        // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Usuario usuario)
        {
            if (id != usuario.Id) return NotFound();

            var usuarioBanco = await _context.Usuarios.FindAsync(id);
            if (usuarioBanco == null) return NotFound();

            // Mapeamento manual dos campos para garantir segurança
            usuarioBanco.Nome = usuario.Nome;
            usuarioBanco.Login = usuario.Login;
            usuarioBanco.CPF = usuario.CPF;
            usuarioBanco.Telefone = usuario.Telefone;
            usuarioBanco.CEP = usuario.CEP;
            usuarioBanco.Endereco = usuario.Endereco;
            usuarioBanco.Numero = usuario.Numero;
            usuarioBanco.Bairro = usuario.Bairro;
            usuarioBanco.Cidade = usuario.Cidade;
            usuarioBanco.Complemento = usuario.Complemento;
            usuarioBanco.UF = usuario.UF;

            // 4. ATENÇÃO: Adicionei a atualização do Email aqui
            usuarioBanco.Email = usuario.Email;

            if (User.IsInRole("Master"))
            {
                usuarioBanco.Perfil = usuario.Perfil;
            }

            // Só altera a senha se o usuário digitou uma nova
            if (!string.IsNullOrEmpty(usuario.Senha))
            {
                usuarioBanco.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
            }
            else
            {
                // Remove validação de senha se estiver vazia (mantém a antiga)
                ModelState.Remove("Senha");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(usuarioBanco);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioExists(usuario.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var usuarioAlvo = await _context.Usuarios.FirstOrDefaultAsync(m => m.Id == id);
            if (usuarioAlvo == null) return NotFound();

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdString, out int userId);
            var adminLogado = await _context.Usuarios.FindAsync(userId);

            if (User.IsInRole("Admin") && adminLogado != null && adminLogado.BarbeariaId.HasValue)
            {
                if (usuarioAlvo.BarbeariaId != adminLogado.BarbeariaId)
                {
                    return NotFound();
                }
            }
            return View(usuarioAlvo);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }

        // 5. Novo método auxiliar para envio de e-mail (usando _configuration)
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