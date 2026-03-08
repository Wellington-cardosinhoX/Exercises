using System.Net;
using System.Runtime.InteropServices;

namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinqExecises();
        }

        public static void LinqExecises()
        {
            var produtos = new List<Produto>
            {
                new Produto { Nome = "Notebook",  Preco = 3500, Categoria = CategoriaProduto.Tech },
                new Produto { Nome = "Mouse",     Preco = 150,  Categoria = CategoriaProduto.Tech },
                new Produto { Nome = "Cadeira",   Preco = 900,  Categoria = CategoriaProduto.Moveis  },
                new Produto { Nome = "Monitor",   Preco = 1800, Categoria = CategoriaProduto.Tech    },
                new Produto { Nome = "Mesa",      Preco = 1200, Categoria = CategoriaProduto.Moveis  }
            };
            
            #region Where
            // Método para filtrar
            var caros = produtos.Where(p => p.Preco > 1000);

            foreach (Produto produto in caros)
            {
                Console.WriteLine(produto.Preco);
            }

            Console.WriteLine();

            // filtrar por categoria tech com preço maior que 1000;
            var tech = produtos.Where(t => t.Categoria == CategoriaProduto.Tech && t.Preco > 1000); 

            foreach (Produto produto1 in tech)
            {
                Console.WriteLine($"Produto: {produto1.Nome} - Preço: {produto1.Preco}");
            }
            #endregion

            Console.WriteLine("================================");

            #region GroupBy
            // Usando GroupBy
            var categorias = produtos.GroupBy(p => p.Categoria);

            foreach (var categoria in categorias)
            {
                Console.WriteLine($"Categoria: {categoria.Key}");

                foreach (var item in categoria)
                {
                    Console.WriteLine($"  - {item.Nome} | Preço: {item.Preco}");
                }

                Console.WriteLine();
            }

            #endregion

            Console.WriteLine();

            #region Select
            // Select - transformar / projetas
            var nomes = produtos.Select(p => p.Nome);

            foreach (var produto in nomes)
            {
                Console.WriteLine(produto);
            }

            Console.WriteLine();

            var resumo = produtos.Select(p => new { p.Nome, Caro = p.Preco > 1000 });

            foreach (var produto1 in resumo)
            {
                Console.WriteLine(produto1);
            }
            #endregion

            Console.WriteLine();

            #region OrderBy
            var porPreco = produtos.OrderBy(p => p.Preco);

            foreach (var preco in porPreco)
            {
                Console.WriteLine($"Produto: {preco.Nome} | Preço: {preco.Preco}");
            }

            Console.WriteLine();

            var porPrecoDesc = produtos.OrderByDescending(p => p.Preco);

            foreach (Produto produto2 in porPrecoDesc)
            {
                Console.WriteLine($"Produto: {produto2.Nome} | Preço: {produto2.Preco:C}");
            }

            Console.WriteLine();

            // Por categoria e depois por preço

            var ordenado = produtos.OrderBy(c => c.Categoria).ThenBy(p => p.Preco);

            foreach (var produto3 in ordenado)
            {
                Console.WriteLine($"Categoria: {produto3.Categoria} | Preço: {produto3.Preco}");
            }
            #endregion

            Console.WriteLine();

            #region Agregações

            int total = produtos.Count();
            Console.WriteLine(total);

            int techs = produtos.Count(p => p.Categoria == CategoriaProduto.Tech);
            Console.WriteLine(techs);

            int moveis = produtos.Count(m => m.Categoria == CategoriaProduto.Moveis);
            Console.WriteLine(moveis);

            double soma = produtos.Sum(p => p.Preco);
            Console.WriteLine($"{soma:C}");

            double average = produtos.Average(p => p.Preco);
            Console.WriteLine($"A média todal de preços é de: {average}");

            decimal max = (decimal)produtos.Max(p => p.Preco);
            Console.WriteLine($"Valor máximo é: {max:C}");

            decimal min = (decimal)produtos.Min(p => p.Preco);
            Console.WriteLine($"Valor mínimo é: {min:C}");
            #endregion

            Console.WriteLine();

            #region SQL Style
            var products = from p in produtos where p.Preco > 1000 select p;
            
            foreach (var product in products)
            {
                Console.WriteLine($"Nome : {product.Nome} | Preço: {product.Preco}");
            }

            var products2 = from p in produtos where p.Preco < 1000 orderby p.Preco descending select p;
            
            foreach (var product in products2)
            {
                Console.WriteLine($"Nome: {product.Nome} | Preço: {product.Preco}");
            }
            #endregion
        }
    }
}
