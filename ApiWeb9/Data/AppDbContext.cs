using ApiWeb9.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiWeb9.Data
{
    // Classe de contexto do banco de dados
    public class AppDbContext: DbContext
    {
        // Construtor
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        // Propriedade para acessar a tabela de produtos
        public DbSet<ProdutoModel> Produtos { get; set; }
       
    }
}
