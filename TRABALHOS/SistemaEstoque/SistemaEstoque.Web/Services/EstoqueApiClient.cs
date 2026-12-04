using System.Net;
using System.Net.Http.Json;
using SistemaEstoque.Dominio;

namespace SistemaEstoque.Web.Services;

//Matheus Penteado - CB3031501
//Davi Leite Coelho - CB303142x

public class EstoqueApiClient
{
    private readonly HttpClient _http;

    public EstoqueApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Usuario>> GetUsuariosAsync()
    {
        return await _http.GetFromJsonAsync<List<Usuario>>("api/usuarios") ?? new List<Usuario>();
    }

    public async Task<Usuario?> GetUsuarioAsync(int id)
    {
        var resp = await _http.GetAsync($"api/usuarios/{id}");
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<Usuario>();
    }

    public async Task<List<Produto>> GetProdutosAsync()
    {
        return await _http.GetFromJsonAsync<List<Produto>>("api/produtos") ?? new List<Produto>();
    }

    public async Task<Produto?> GetProdutoAsync(int id)
    {
        var resp = await _http.GetAsync($"api/produtos/{id}");
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<Produto>();
    }

    public async Task<(bool Ok, string Mensagem)> CriarProdutoAsync(Produto produto, int usuarioId)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, "api/produtos")
        {
            Content = JsonContent.Create(produto)
        };
        req.Headers.Add("X-Usuario-Id", usuarioId.ToString());

        var resp = await _http.SendAsync(req);
        if (resp.IsSuccessStatusCode) return (true, "Produto cadastrado com sucesso!");

        var erro = await resp.Content.ReadAsStringAsync();
        return (false, string.IsNullOrWhiteSpace(erro) ? $"Erro: {resp.StatusCode}" : erro);
    }

    public async Task<(bool Ok, string Mensagem)> AtualizarProdutoAsync(int id, Produto produto, int usuarioId)
    {
        using var req = new HttpRequestMessage(HttpMethod.Put, $"api/produtos/{id}")
        {
            Content = JsonContent.Create(produto)
        };
        req.Headers.Add("X-Usuario-Id", usuarioId.ToString());

        var resp = await _http.SendAsync(req);
        if (resp.IsSuccessStatusCode) return (true, "Produto atualizado com sucesso!");

        var erro = await resp.Content.ReadAsStringAsync();
        return (false, string.IsNullOrWhiteSpace(erro) ? $"Erro: {resp.StatusCode}" : erro);
    }

    public async Task<(bool Ok, string Mensagem)> ExcluirProdutoAsync(int id, int usuarioId)
    {
        using var req = new HttpRequestMessage(HttpMethod.Delete, $"api/produtos/{id}");
        req.Headers.Add("X-Usuario-Id", usuarioId.ToString());

        var resp = await _http.SendAsync(req);
        if (resp.IsSuccessStatusCode) return (true, "Produto excluído com sucesso!");

        var erro = await resp.Content.ReadAsStringAsync();
        return (false, string.IsNullOrWhiteSpace(erro) ? $"Erro: {resp.StatusCode}" : erro);
    }
}