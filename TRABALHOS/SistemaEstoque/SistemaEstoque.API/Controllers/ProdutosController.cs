using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEstoque.API.Data;
using SistemaEstoque.Dominio;

//Matheus Penteado - CB3031501
//Davi Leite Coelho - CB303142x

namespace SistemaEstoque.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProdutosController(AppDbContext context)
    {
        _context = context;
    }

    private async Task<(bool Ok, string Erro, int UsuarioId)> ValidarUsuarioAtivoAsync(int? usuarioIdHeader)
    {
        if (usuarioIdHeader is null || usuarioIdHeader <= 0)
            return (false, "Informe um ID de usuário válido no cabeçalho X-Usuario-Id.", 0);

        var usuario = await _context.Usuarios.FindAsync(usuarioIdHeader.Value);
        if (usuario is null)
            return (false, "Usuário não encontrado.", 0);

        if (!usuario.Status)
            return (false, "Usuário inativo não possui acesso para operar produtos.", 0);

        return (true, string.Empty, usuario.Id);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
    {
        return await _context.Produtos.OrderBy(p => p.Id).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Produto>> GetProduto(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto is null) return NotFound();
        return produto;
    }

    [HttpPost]
    public async Task<ActionResult<Produto>> PostProduto(
        Produto produto,
        [FromHeader(Name = "X-Usuario-Id")] int? usuarioId)
    {
        var validacao = await ValidarUsuarioAtivoAsync(usuarioId);
        if (!validacao.Ok)
            return StatusCode(StatusCodes.Status403Forbidden, validacao.Erro);

        produto.Id = 0;
        produto.IdUsuarioCadastro = validacao.UsuarioId;
        produto.IdUsuarioUpdate = null;

        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduto), new { id = produto.Id }, produto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutProduto(
        int id,
        Produto produto,
        [FromHeader(Name = "X-Usuario-Id")] int? usuarioId)
    {
        if (id != produto.Id) return BadRequest("ID da URL diferente do corpo da requisição.");

        var validacao = await ValidarUsuarioAtivoAsync(usuarioId);
        if (!validacao.Ok)
            return StatusCode(StatusCodes.Status403Forbidden, validacao.Erro);

        var existente = await _context.Produtos.FindAsync(id);
        if (existente is null) return NotFound();

        existente.Nome = produto.Nome;
        existente.Preco = produto.Preco;
        existente.Status = produto.Status;
        existente.IdUsuarioUpdate = validacao.UsuarioId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduto(
        int id,
        [FromHeader(Name = "X-Usuario-Id")] int? usuarioId)
    {
        var validacao = await ValidarUsuarioAtivoAsync(usuarioId);
        if (!validacao.Ok)
            return StatusCode(StatusCodes.Status403Forbidden, validacao.Erro);

        var produto = await _context.Produtos.FindAsync(id);
        if (produto is null) return NotFound();

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}