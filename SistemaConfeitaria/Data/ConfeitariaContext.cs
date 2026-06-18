using Microsoft.EntityFrameworkCore;
using SistemaConfeitaria.Models;

namespace SistemaConfeitaria.Data
{
    public class ConfeitariaContext : DbContext
    {
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Doce> Doces { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=confeitaria.db");
        }
    }
}
