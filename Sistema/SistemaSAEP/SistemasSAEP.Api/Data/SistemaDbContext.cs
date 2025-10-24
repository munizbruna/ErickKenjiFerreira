using Microsoft.EntityFrameworkCore;
using SistemaSAEP.Shared;

namespace SistemasSAEP.Api.Data
{
    public class SistemaDbContext : DbContext
    {
        public SistemaDbContext(DbContextOptions<SistemaDbContext> options) : base(options) 
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<MovimentacaoEstoque> MovimentacaoEstoques { get; set; }
    }
}
