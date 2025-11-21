using MimeKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using System.Security.Claims;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using iBarber.Models;
using Microsoft.AspNetCore.Authorization;

namespace iBarber.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public UsuariosController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            return View(await _context.Usuarios.ToListAsync());
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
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
                .FirstOrDefaultAsync(u => u.Nome == usuario.Nome);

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

                var usuarioIdentity = new ClaimsIdentity(claims, "Cookies");
                ClaimsPrincipal principal = new ClaimsPrincipal(usuarioIdentity);

                var props = new AuthenticationProperties
                {
                    AllowRefresh = true,
                    ExpiresUtc = DateTime.UtcNow.ToLocalTime().AddHours(8),
                    IsPersistent = true
                };

                await HttpContext.SignInAsync("Cookies", principal, props);

                return Redirect("/");
            }
            else
            {
                ViewBag.Mensagem = "Usuário ou senha errados";
            }

            return View();
        }

        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

            if (usuario != null)
            {
                // 1. Gerar Token
                string token = Guid.NewGuid().ToString();
                usuario.ResetToken = token;
                usuario.ResetTokenExpiry = DateTime.UtcNow.AddHours(1);

                _context.Update(usuario);
                await _context.SaveChangesAsync();

                // 2. Gerar Link
                var resetLink = Url.Action("ResetPassword", "Usuarios",
                                    new { token = token }, Request.Scheme);

                // 3. Configurar o E-mail (MailKit)
                try
                {
                    var emailMessage = new MimeMessage();

                    // De quem é o email (Lê do appsettings.json)
                    var remetenteNome = _configuration["EmailSettings:SenderName"];
                    var remetenteEmail = _configuration["EmailSettings:SenderEmail"];
                    emailMessage.From.Add(new MailboxAddress(remetenteNome, remetenteEmail));

                    // Para quem vai
                    emailMessage.To.Add(new MailboxAddress(usuario.Nome, usuario.Email));

                    // Assunto e Corpo
                    emailMessage.Subject = "Redefinição de Senha - iBarber";
                    emailMessage.Body = new TextPart("html")
                    {
                        Text = $"<p>Olá, {usuario.Nome}.</p>" +
                               $"<p>Você solicitou a redefinição de sua senha.</p>" +
                               $"<p>Clique no link abaixo para criar uma nova senha:</p>" +
                               $"<a href='{resetLink}'>Redefinir Minha Senha</a>" +
                               $"<p>Se não foi você, ignore este e-mail.</p>"
                    };

                    // 4. Enviar via Gmail
                    using (var client = new SmtpClient())
                    {
                        // --- CORREÇÃO AQUI: Usando os nomes corretos do JSON ---
                        var servidor = _configuration["EmailSettings:MailServer"];
                        var porta = int.Parse(_configuration["EmailSettings:MailPort"]);

                        await client.ConnectAsync(servidor, porta, MailKit.Security.SecureSocketOptions.StartTls);

                        // Autentica com a senha de app
                        var senha = _configuration["EmailSettings:Password"];
                        await client.AuthenticateAsync(remetenteEmail, senha);

                        // Envia
                        await client.SendAsync(emailMessage);
                        await client.DisconnectAsync(true);
                    }
                }
                catch (Exception ex)
                {
                    // --- MELHORIA: Mostra o erro na tela se falhar ---
                    ViewBag.Message = "Erro ao enviar email: " + ex.Message;
                    return View();
                }
            }

            ViewBag.Message = "Se um e-mail correspondente for encontrado, um link de redefinição de senha foi enviado.";
            return View();
        }

        [AllowAnonymous]
        public IActionResult ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login");
            }
            ViewBag.Token = token;
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> ResetPassword(string token, string senha)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.ResetToken == token && u.ResetTokenExpiry > DateTime.UtcNow);

            if (usuario == null)
            {
                ViewBag.Message = "Token inválido ou expirado.";
                return View();
            }

            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(senha);
            usuario.ResetToken = null;
            usuario.ResetTokenExpiry = null;

            _context.Update(usuario);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Senha alterada com sucesso! Faça login.";
            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login", "Usuarios");
        }

        // CRUD Padrão
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(m => m.Id == id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        [AllowAnonymous]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome,Email,Senha,Perfil")] Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
                _context.Add(usuario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Email,Senha,Perfil")] Usuario usuario)
        {
            if (id != usuario.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Nota: Ao editar, idealmente você verifica se a senha mudou antes de fazer hash novamente
                    usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
                    _context.Update(usuario);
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

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(m => m.Id == id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null) _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Google Auth
        [AllowAnonymous]
        [HttpGet]
        public IActionResult LoginComGoogle()
        {
            var properties = new AuthenticationProperties { RedirectUri = Url.Action("CallbackGoogle", "Usuarios") };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> CallbackGoogle()
        {
            var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
            if (!result.Succeeded || result.Principal == null)
            {
                TempData["Erro"] = "Falha no login com Google.";
                return RedirectToAction("Login");
            }

            var claims = result.Principal.Claims;
            var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var nome = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;

            if (email == null)
            {
                TempData["Erro"] = "Não foi possível obter o e-mail do Google.";
                return RedirectToAction("Login");
            }

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

            if (usuario == null)
            {
                usuario = new Usuario
                {
                    Nome = nome,
                    Email = email,
                    Perfil = Perfil.User,
                    Senha = ""
                };
                _context.Add(usuario);
                await _context.SaveChangesAsync();
            }

            var localClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Role, usuario.Perfil.ToString())
            };

            var localIdentity = new ClaimsIdentity(localClaims, "Cookies");
            var localPrincipal = new ClaimsPrincipal(localIdentity);

            var props = new AuthenticationProperties
            {
                AllowRefresh = true,
                ExpiresUtc = DateTime.UtcNow.ToLocalTime().AddHours(8),
                IsPersistent = true
            };

            await HttpContext.SignInAsync("Cookies", localPrincipal, props);
            return RedirectToAction("Index", "Home");
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }
    }
}