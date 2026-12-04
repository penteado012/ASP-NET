using System.Net.Http.Json;
using SistemaEstoque.Dominio;

namespace SistemaEstoque.Desktop;
//Matheus Penteado - CB3031501
//Davi Leite Coelho - CB303142x


public partial class Form1 : Form
{
    private readonly HttpClient _http;
    private readonly TextBox txtId = new() { ReadOnly = true, Width = 60 };
    private readonly TextBox txtNome = new() { Width = 220 };
    private readonly TextBox txtSenha = new() { Width = 160, UseSystemPasswordChar = true };
    private readonly CheckBox chkStatus = new() { Text = "Usuário Ativo", Checked = true, AutoSize = true };
    private readonly DataGridView dgvUsuarios = new()
    {
        Dock = DockStyle.Bottom,
        Height = 280,
        ReadOnly = true,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    public Form1()
    {
        InitializeComponent();

        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (_, _, _, _) => true
        };
        _http = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://localhost:7046/")
        };

        ConfigurarTela();
        Load += async (_, _) => await CarregarUsuariosAsync();
    }

    private void ConfigurarTela()
    {
        Text = "Gestão de Usuários - Sistema Estoque";
        Width = 760;
        Height = 470;
        StartPosition = FormStartPosition.CenterScreen;

        var lblId = new Label { Text = "ID:", Left = 20, Top = 23, AutoSize = true };
        txtId.Left = 50;
        txtId.Top = 20;

        var lblNome = new Label { Text = "Nome:", Left = 130, Top = 23, AutoSize = true };
        txtNome.Left = 180;
        txtNome.Top = 20;

        var lblSenha = new Label { Text = "Senha:", Left = 420, Top = 23, AutoSize = true };
        txtSenha.Left = 475;
        txtSenha.Top = 20;

        chkStatus.Left = 20;
        chkStatus.Top = 60;

        var btnNovo = new Button { Text = "Limpar", Left = 20, Top = 95, Width = 95, Height = 32 };
        var btnCadastrar = new Button { Text = "Cadastrar", Left = 125, Top = 95, Width = 105, Height = 32 };
        var btnAtualizar = new Button { Text = "Atualizar", Left = 240, Top = 95, Width = 105, Height = 32 };
        var btnExcluir = new Button { Text = "Excluir", Left = 355, Top = 95, Width = 95, Height = 32 };
        var btnRecarregar = new Button { Text = "Recarregar", Left = 620, Top = 95, Width = 105, Height = 32 };

        btnNovo.Click += (_, _) => LimparCampos();
        btnCadastrar.Click += async (_, _) => await CadastrarAsync();
        btnAtualizar.Click += async (_, _) => await AtualizarAsync();
        btnExcluir.Click += async (_, _) => await ExcluirAsync();
        btnRecarregar.Click += async (_, _) => await CarregarUsuariosAsync();

        dgvUsuarios.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && dgvUsuarios.Rows[e.RowIndex].DataBoundItem is Usuario u)
            {
                txtId.Text = u.Id.ToString();
                txtNome.Text = u.Nome;
                txtSenha.Text = u.Senha;
                chkStatus.Checked = u.Status;
            }
        };

        Controls.AddRange(new Control[]
        {
            lblId, txtId, lblNome, txtNome, lblSenha, txtSenha, chkStatus,
            btnNovo, btnCadastrar, btnAtualizar, btnExcluir, btnRecarregar,
            dgvUsuarios
        });
    }

    private void LimparCampos()
    {
        txtId.Clear();
        txtNome.Clear();
        txtSenha.Clear();
        chkStatus.Checked = true;
    }

    private async Task CarregarUsuariosAsync()
    {
        try
        {
            var lista = await _http.GetFromJsonAsync<List<Usuario>>("api/usuarios");
            dgvUsuarios.DataSource = lista;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao carregar usuários: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task CadastrarAsync()
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
        {
            MessageBox.Show("Preencha Nome e Senha.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var novo = new Usuario
        {
            Nome = txtNome.Text.Trim(),
            Senha = txtSenha.Text.Trim(),
            Status = chkStatus.Checked
        };

        var resp = await _http.PostAsJsonAsync("api/usuarios", novo);
        if (resp.IsSuccessStatusCode)
        {
            LimparCampos();
            await CarregarUsuariosAsync();
            MessageBox.Show("Usuário cadastrado com sucesso!");
        }
        else
        {
            MessageBox.Show($"Falha ao cadastrar: {resp.StatusCode}");
        }
    }

    private async Task AtualizarAsync()
    {
        if (!int.TryParse(txtId.Text, out int id))
        {
            MessageBox.Show("Selecione um usuário na tabela para atualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
        {
            MessageBox.Show("Preencha Nome e Senha antes de atualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var atualizado = new Usuario
        {
            Id = id,
            Nome = txtNome.Text.Trim(),
            Senha = txtSenha.Text.Trim(),
            Status = chkStatus.Checked
        };

        var resp = await _http.PutAsJsonAsync($"api/usuarios/{id}", atualizado);
        if (resp.IsSuccessStatusCode)
        {
            LimparCampos();
            await CarregarUsuariosAsync();
            MessageBox.Show("Usuário atualizado com sucesso!");
        }
        else
        {
            MessageBox.Show($"Falha ao atualizar: {resp.StatusCode}");
        }
    }

    private async Task ExcluirAsync()
    {
        if (!int.TryParse(txtId.Text, out int id))
        {
            MessageBox.Show("Selecione um usuário na tabela para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirmar = MessageBox.Show("Deseja realmente excluir este usuário?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirmar != DialogResult.Yes) return;

        var resp = await _http.DeleteAsync($"api/usuarios/{id}");
        if (resp.IsSuccessStatusCode)
        {
            LimparCampos();
            await CarregarUsuariosAsync();
            MessageBox.Show("Usuário excluído!");
        }
        else
        {
            MessageBox.Show("Não foi possível excluir (verifique se o usuário já possui produtos vinculados).");
        }
    }
}