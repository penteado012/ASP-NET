using System;
using System.Collections.Generic;
using System.Text;

//Matheus Penteado - CB3031501
//Davi Leite Coelho - CB303142x

namespace SistemaEstoque.Dominio
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public bool Status { get; set; } = true;
    }
}
