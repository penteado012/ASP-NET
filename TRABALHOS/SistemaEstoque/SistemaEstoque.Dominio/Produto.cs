using System;
using System.Collections.Generic;
using System.Text;

//Matheus Penteado - CB3031501
//Davi Leite Coelho - CB303142x

namespace SistemaEstoque.Dominio
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public float Preco { get; set; }
        public bool Status { get; set; } = true;
        public int IdUsuarioCadastro { get; set; }
        public int? IdUsuarioUpdate { get; set; }
    }
}
