# ApiWeb9
# Título: ApiWeb9 - API de Produtos

API RESTful para gerenciar produtos (listar, buscar por id, criar, editar e deletar).

# 📋 Tecnologia:
ASP.NET Core, Entity Framework
Modelo: ProdutoModel (ApiWeb9.Models)
DbContext: AppDbContext (ApiWeb9.Data)
Injeção de dependência: ProdutoController recebe AppDbContext via construtor

# 🚀 Resumo do funcionamento do código:

ProdutoController é um API controller com rota base api/Produto.
Injeta AppDbContext (_context) no construtor.

###  🔧  Ações disponíveis:
GET /api/Produto → BuscarProdutos: retorna List.
GET /api/Produto/{id} → BuscarProdutoPorId: retorna ProdutoModel pelo id ou 404.
POST /api/Produto → CriarProdutoPorId: cria novo ProdutoModel; retorna 201 Created com localização.
PUT /api/Produto/{id} → EditarProdutoPorId: atualiza produto existente; retorna 404 se não encontrado; 204 NoContent em sucesso.
DELETE /api/Produto/{id} → DeletarProdutoPorId: remove produto existente; retorna 404 se não encontrado; 204 NoContent em sucesso.
