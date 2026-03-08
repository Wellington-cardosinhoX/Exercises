using System;
using System.Collections.Generic;
using System.Text;

namespace LINQ
{
    public class Produto
    {
        public string Nome { get; set; } = string.Empty;
        public double Preco { get; set; }
        public CategoriaProduto Categoria { get; set; } 
    }
}
