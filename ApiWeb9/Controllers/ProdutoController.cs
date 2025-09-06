using ApiWeb9.Data;
using ApiWeb9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiWeb9.Controllers
{
    // Define a rota base para o controlador e indica que é um controlador de API
    [Route("api/[controller]")]
    [ApiController]

    // Define a classe do controlador que herda de ControllerBase
    public class ProdutoController : ControllerBase
    {
        //construtor para injeção de dependência (se necessário)
        //exemplo: private readonly AppDbContext _context;
        private readonly AppDbContext _context;
        public ProdutoController(AppDbContext context)
        {
            _context = context;

        }

        // Ação para retornar uma lista de produtos

        [HttpGet]
        public ActionResult<List<ProdutoModel>> BuscarProdutos()
        {
            var produtos = _context.Produtos.ToList();
            return Ok(produtos);
        }

        // Ação para retornar um produto específico por
        [HttpGet]
        [Route("{id}")]
        public ActionResult<ProdutoModel> BuscarProdutoPorId(int id)
        {
            var produto = _context.Produtos.Find(id);
            if (produto == null) 
            {
                return NotFound("Registtro não Localizado");
            }
            return Ok(produto);


        }
        // Ação para criar um novo produto
        [HttpPost]
        public ActionResult<ProdutoModel> CriarProdutoPorId(ProdutoModel produtoModel) 
        {
            if (produtoModel == null) 
            {
                return BadRequest("Ocorreu um erro na Soliciação");

            }
            _context.Produtos.Add(produtoModel);
            _context.SaveChanges();

            return CreatedAtAction(nameof(BuscarProdutoPorId), new { id = produtoModel.Id }, produtoModel);
        }
        // Ação para Editar um produto existente
        [HttpPut]
        [Route("{id}")]
        public ActionResult<ProdutoModel> EditarProdutoPorId(ProdutoModel produtomodel, int id) 
        {
            var produto = _context.Produtos.Find(id);
            if (produto == null) 
            {
                return NotFound("Registro não Localizado");
            }
            produto.Nome = produtomodel.Nome;
            produto.Descricao = produtomodel.Descricao;
            produto.QuantidadeEstoque = produtomodel.QuantidadeEstoque;
            produto.CodigoBarra = produtomodel.CodigoBarra;
            produto.Marca = produtomodel.Marca;
            
            _context.Produtos.Update(produto);
            _context.SaveChanges();
           
            return NoContent();

        }
        // Ação para deletar um produto existente
        [HttpDelete]
        [Route("{id}")]
        public ActionResult<ProdutoModel> DeletarProdutoPorId(int id) 
        {
            var produto = _context.Produtos.Find(id);
            if (produto == null) 
            {
                return NotFound("Registro não Localizado");
            }
            _context.Produtos.Remove(produto);
            _context.SaveChanges();

            return NoContent();
        }

    }
}