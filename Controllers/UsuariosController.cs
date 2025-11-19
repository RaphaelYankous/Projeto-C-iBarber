using MimeKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration; // Para ler o secrets.json
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using System.Security.Claims;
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
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace iBarber.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration; // <--- NOVO

        // Atualizamos o construtor para receber a configuração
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

        [AllowAnonymous]// Permite acesso sem autenticação
        public IActionResult AccessDenied()
        {
            return View();

        }


        [AllowAnonymous]// Permite acesso sem autenticação
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]// Permite acesso sem autenticação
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

        [AllowAnonymous] // Permite acesso sem estar logado
        public IActionResult ForgotPassword()
        {
            return View();
        }


        [AllowAnonymous]
        [HttpPost]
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

                    // De quem é o email (Lê do secrets.json)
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
                        // Conecta no servidor do Gmail (TLS, porta 587)
                        var servidor = _configuration["EmailSettings:SmtpServer"];
                        var porta = int.Parse(_configuration["EmailSettings:Port"]);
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
                    // Se der erro no envio, logamos (pode ver na janela de Saída)
                    // Mas não mostramos erro pro usuário para não assustar
                    System.Diagnostics.Debug.WriteLine("Erro ao enviar email: " + ex.Message);
                }
            }

            ViewBag.Message = "Se um e-mail correspondente for encontrado, um link de redefinição de senha foi enviado.";
            return View();
        }


        [AllowAnonymous]
        public IActionResult ResetPassword(string token)
        {
            // Se o link não tiver token, manda pro Login
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login");
            }

            // Envia o token para a View (precisamos dele para salvar depois)
            // Vamos usar um "Modelo Dinâmico" simples aqui para facilitar
            ViewBag.Token = token;
            return View();
        }

        // 2. POST: Recebe a nova senha e salva no banco
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> ResetPassword(string token, string senha)
        {
            // 1. Procura o usuário pelo Token e verifica se não expirou
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.ResetToken == token && u.ResetTokenExpiry > DateTime.UtcNow);

            if (usuario == null)
            {
                ViewBag.Message = "Token inválido ou expirado.";
                return View();
            }

            // 2. Criptografa a nova senha
            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(senha);

            // 3. Limpa o token (para não ser usado de novo)
            usuario.ResetToken = null;
            usuario.ResetTokenExpiry = null;

            // 4. Salva
            _context.Update(usuario);
            await _context.SaveChangesAsync();

            // 5. Manda pro login com mensagem de sucesso
            TempData["Mensagem"] = "Senha alterada com sucesso! Faça login.";
            return RedirectToAction("Login");
        }

        [AllowAnonymous]// Permite acesso sem autenticação
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login", "Usuarios");
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }
        [AllowAnonymous]// Permite acesso sem autenticação
        // GET: Usuarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Usuarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [AllowAnonymous]// Permite criar o usuario antes de logar
        [ValidateAntiForgeryToken]
        
        // Adicionei "Email" na lista dentro do Bind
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

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }
            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Email,Senha,Perfil")] Usuario usuario)
        {
            if (id != usuario.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
                    _context.Update(usuario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioExists(usuario.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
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
        [AllowAnonymous]
        [HttpGet]
        public IActionResult LoginComGoogle()
        {
            var properties = new AuthenticationProperties { RedirectUri = Url.Action("CallbackGoogle", "Usuarios")
            };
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

            // ---
            // ▼▼▼ LÓGICA DE BANCO DE DADOS (IMPORTANTE) ▼▼▼
            // ---
            // 1. Procura o usuário pelo email no SEU banco de dados
            //    (Isso assume que você ADICIONOU um campo 'Email' no seu Model 'Usuario')
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

            // 2. Se o usuário não existe, crie um
            if (usuario == null)
            {
                usuario = new Usuario
                {
                    Nome = nome, // Nome vindo do Google
                    Email = email, // Email vindo do Google
                    Perfil = Perfil.User, // <-- TODO: Defina um perfil padrão
                    Senha = "" // Senha pode ser vazia, já que ele usa Google
                               // ou você pode gerar uma senha aleatória
                };
                _context.Add(usuario);
                await _context.SaveChangesAsync();
            }

            // 3. Agora que temos o usuário (novo ou existente),
            //    crie o cookie de login do *seu* site (iBarber)
            var localClaims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, usuario.Nome),
        new Claim(ClaimTypes.Email, usuario.Email),
        new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
        new Claim(ClaimTypes.Role, usuario.Perfil.ToString())
    };

            // Use o scheme "Cookies" (veja o próximo erro)
            var localIdentity = new ClaimsIdentity(localClaims, "Cookies");
            var localPrincipal = new ClaimsPrincipal(localIdentity);

            var props = new AuthenticationProperties
            {
                AllowRefresh = true,
                ExpiresUtc = DateTime.UtcNow.ToLocalTime().AddHours(8),
                IsPersistent = true
            };

            // Use o "Cookies" scheme, como definido no Program.cs
            await HttpContext.SignInAsync("Cookies", localPrincipal, props);

            return RedirectToAction("Index", "Home");
        }


        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }
    }
}
