using Microsoft.EntityFrameworkCore;

namespace iBarber.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Barbearia> Barbearias { get; set; }
        public DbSet<Profissional> Profissionais { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Servico> Servicos { get; set; }
        public DbSet<Agendamento> Agendamentos { get; set; }
        public DbSet<Avaliacao> Avaliacoes { get; set; }
        public DbSet<BloqueioAgenda> BloqueiosAgenda { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);



            modelBuilder.Entity<Agendamento>()
                .HasOne(a => a.Profissional)
                .WithMany() 
                .HasForeignKey(a => a.ProfissionalId)
                .OnDelete(DeleteBehavior.NoAction); 

            modelBuilder.Entity<Agendamento>()
                .HasOne(a => a.Servico)
                .WithMany()
                .HasForeignKey(a => a.ServicoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Agendamento>()
                .HasOne(a => a.Usuario)
                .WithMany() 
                .HasForeignKey(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction); 
        }
    }
}