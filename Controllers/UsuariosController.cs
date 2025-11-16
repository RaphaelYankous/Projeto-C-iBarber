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

        public UsuariosController(AppDbContext context)
        {
            _context = context;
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
        public async Task<IActionResult> ForgotPassword(string email)
        {
            // 1. Procura o usuário pelo email
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

            // 2. Se o usuário existir...
            if (usuario != null)
            {
                // 3. Gera um token único e aleatório
                string token = Guid.NewGuid().ToString();

                // 4. Salva o token e a data de expiração no usuário
                usuario.ResetToken = token;
                usuario.ResetTokenExpiry = DateTime.UtcNow.AddHours(1); // Token expira em 1 hora

                _context.Update(usuario);
                await _context.SaveChangesAsync();

                // 5. Gera o link de redefinição que será enviado por e-mail
                var resetLink = Url.Action("ResetPassword", "Usuarios",
                                    new { token = token }, Request.Scheme);

                // ---
                // TODO: ENVIAR O E-MAIL
                // ---
                // (Aqui entraremos com o MailKit)

                System.Diagnostics.Debug.WriteLine(resetLink); // (Apenas para debug)
            }

            // 6. Mostra uma mensagem genérica por segurança.
            ViewBag.Message = "Se um e-mail correspondente for encontrado, um link de redefinição de senha foi enviado.";
            return View();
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
        public async Task<IActionResult> Create([Bind("Id,Nome,Senha,Perfil")] Usuario usuario)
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
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Senha,Perfil")] Usuario usuario)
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
