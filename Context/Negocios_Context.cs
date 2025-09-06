using Microsoft.EntityFrameworkCore;
using Examen_Acosta_J.Clase;

namespace Examen_Acosta_J.Context
{
    public class NegociosDbContext : DbContext
    {
        public DbSet<Negocios> Negocios { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=PC5_LAB1\\SQLEXPRESS;Database=EXAMENJESSICA;Trusted_Connection=True;TrustServerCertificate=true;");
        }
    }
}
