using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace iBarber.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new AppDbContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<AppDbContext>>()))
            {

                if (context.Usuarios.Any())
                {
                    return;  
                }

                context.Usuarios.AddRange(
                new Usuario
                {
                    Nome = "iBarber Master",
                    Login = "iBarberMaster",
                    Senha = BCrypt.Net.BCrypt.HashPassword("123456"),
                    Perfil = Perfil.Master,
                    CPF = "000.000.000-00",
                    Telefone = "00 00000-0000",
                    Email = "master@ibarber.com" // <--- ADICIONE ESTA LINHA
                }
            );

                context.SaveChanges();
            }
        }
    }
}