using Microsoft.AspNetCore.Mvc;
using SistemaEstoque.Dominio;
using SistemaEstoque.Web.Services;

namespace SistemaEstoque.Web.Controllers;

//Matheus Penteado - CB3031501
//Davi Leite Coelho - CB303142x

public class ProdutosController : Controller
{
    private const string SessionUsuarioId = "UsuarioLogadoId";
    private readonly EstoqueApiClient _api;

    public ProdutosController(EstoqueApiClient api)
    {
        _api = api;
    }

    private int? ObterUsuarioSessaoId() => HttpContext.Session.GetInt32(SessionUsuarioId);

    private async Task<Usuario?> ObterUsuarioAtivoAtualAsync()
    {
        var id = ObterUsuarioSessaoId();
        if (id is null || id <= 0) return null;

        var usuario = await _api.GetUsuarioAsync(id.Value);
        if (usuario is null || !usuario.Status) return null;

        return usuario;
    }

    public async Task<IActionResult> Index()
    {
        var usuarios = await _api.GetUsuariosAsync();
        ViewBag.Usuarios = usuarios;

        var usuarioSessaoId = ObterUsuarioSessaoId();
        var usuarioAtual = usuarioSessaoId.HasValue
            ? usuarios.FirstOrDefault(u => u.Id == usuarioSessaoId.Value)
            : null;

        ViewBag.UsuarioAtual = usuarioAtual;
        ViewBag.UsuarioAtivo = usuarioAtual is not null && usuarioAtual.Status;

        var produtos = await _api.GetProdutosAsync();
        ViewBag.NomesUsuarios = usuarios.ToDictionary(u => u.Id, u => u.Nome);

        return View(produtos);
    }

    [HttpPost]
    public async Task<IActionResult> SelecionarUsuario(int usuarioId)
    {
        var usuario = await _api.GetUsuarioAsync(usuarioId);
        if (usuario is null)
        {
            TempData["Erro"] = "Usuário não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        HttpContext.Session.SetInt32(SessionUsuarioId, usuario.Id);

        if (!usuario.Status)
            TempData["Erro"] = $"Usuário '{usuario.Nome}' está INATIVO e não possui acesso para operar produtos.";
        else
            TempData["Sucesso"] = $"Usuário '{usuario.Nome}' selecionado com acesso ativo.";

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Sair()
    {
        HttpContext.Session.Remove(SessionUsuarioId);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Create()
    {
        var ativo = await ObterUsuarioAtivoAtualAsync();
        if (ativo is null)
        {
            TempData["Erro"] = "Selecione um usuário ATIVO para cadastrar produtos.";
            return RedirectToAction(nameof(Index));
        }

        return View(new Produto { Status = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Produto produto)
    {
        var ativo = await ObterUsuarioAtivoAtualAsync();
        if (ativo is null)
        {
            TempData["Erro"] = "Apenas usuários ATIVOS podem cadastrar produtos.";
            return RedirectToAction(nameof(Index));
        }

        if (string.IsNullOrWhiteSpace(produto.Nome) || produto.Preco <= 0)
        {
            ModelState.AddModelError(string.Empty, "Informe um nome válido e um preço maior que zero.");
            return View(produto);
        }

        produto.Nome = produto.Nome.Trim();
        produto.IdUsuarioCadastro = ativo.Id;
        produto.IdUsuarioUpdate = null;

        var (ok, msg) = await _api.CriarProdutoAsync(produto, ativo.Id);
        if (!ok)
        {
            TempData["Erro"] = msg;
            return RedirectToAction(nameof(Index));
        }

        TempData["Sucesso"] = msg;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ativo = await ObterUsuarioAtivoAtualAsync();
        if (ativo is null)
        {
            TempData["Erro"] = "Selecione um usuário ATIVO para alterar produtos.";
            return RedirectToAction(nameof(Index));
        }

        var produto = await _api.GetProdutoAsync(id);
        if (produto is null) return NotFound();

        return View(produto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Produto produto)
    {
        var ativo = await ObterUsuarioAtivoAtualAsync();
        if (ativo is null)
        {
            TempData["Erro"] = "Apenas usuários ATIVOS podem alterar produtos.";
            return RedirectToAction(nameof(Index));
        }

        if (id != produto.Id) return BadRequest();

        if (string.IsNullOrWhiteSpace(produto.Nome) || produto.Preco <= 0)
        {
            ModelState.AddModelError(string.Empty, "Informe um nome válido e um preço maior que zero.");
            return View(produto);
        }

        produto.Nome = produto.Nome.Trim();
        produto.IdUsuarioUpdate = ativo.Id;

        var (ok, msg) = await _api.AtualizarProdutoAsync(id, produto, ativo.Id);
        if (!ok)
        {
            TempData["Erro"] = msg;
            return RedirectToAction(nameof(Index));
        }

        TempData["Sucesso"] = msg;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var ativo = await ObterUsuarioAtivoAtualAsync();
        if (ativo is null)
        {
            TempData["Erro"] = "Apenas usuários ATIVOS podem excluir produtos.";
            return RedirectToAction(nameof(Index));
        }

        var (ok, msg) = await _api.ExcluirProdutoAsync(id, ativo.Id);
        if (ok) TempData["Sucesso"] = msg;
        else TempData["Erro"] = msg;

        return RedirectToAction(nameof(Index));
    }
}