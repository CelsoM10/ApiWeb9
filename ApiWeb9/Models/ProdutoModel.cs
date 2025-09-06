namespace ApiWeb9.Models
{
    // Modelo de dados para Produto
    public class ProdutoModel
    {
        // Propriedades
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public int QuantidadeEstoque { get; set; }
        public string CodigoBarra { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
    }
}
