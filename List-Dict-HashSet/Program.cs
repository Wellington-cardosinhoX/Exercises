namespace List_Dict_HashSet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Listas();
            //Dicionarios();
            Hashsets();
        }
        public static void Listas()
        {
            var frutas = new List<string>();

            frutas.Add("Maçã");
            frutas.Add("Maçã"); // duplicata permitida
            frutas.Add("Banana");
            frutas.Add("Laranja");

            Console.WriteLine(frutas[2]); // Acessando por indice

            frutas.RemoveAt(frutas.Count - 1); // Removendo o ultimo elemento

            foreach (var item in frutas)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine(frutas.Count);

            // Pra ver se tem na lista
            Console.WriteLine(frutas.Contains("uva"));
        }
        public static void Dicionarios()
        {
            var idades = new Dictionary<string, int>();

            // Adicionando

            idades["Ana"] = 20;
            idades["Wellington"] = 20;
            idades["Carlos"] = 30;

            Console.WriteLine(idades["Ana"]);

            // Verificando se a chave existe
            if (idades.TryGetValue("Carlos", out int idade))
            {
                Console.WriteLine($"Carlos tem {idade} anos");
            }

            idades.Remove("Carlos");

            foreach (var par in idades)
            {
                Console.WriteLine($"{par.Key}: {par.Value}");
            }

            // Verificar se a chave existe
            Console.WriteLine(idades.ContainsKey("Bia"));

            // Verificar se existe o valor

            var verificacao = idades.ContainsKey("Carlos");

            if (verificacao)
            {
                Console.WriteLine("Carlos existe");
            }
            else
            {
                Console.WriteLine("Carlos não existe");
            }

            Console.WriteLine(idades.ContainsValue(21));
        }
        public static void Hashsets()
        {
            var permissoes = new HashSet<string>();

            permissoes.Add("ler");
            permissoes.Add("escrever");
            permissoes.Add("ler");

            Console.WriteLine(permissoes.Count);

            Console.WriteLine(permissoes.Contains("ler"));
            Console.WriteLine(permissoes.Contains("dormir"));
            // operações de conjunto                     

            var outraspermissoes = new HashSet<string> { "ler", "estudar" };

            //permissoes.IntersectWith(outraspermissoes);

            permissoes.UnionWith(outraspermissoes);

            foreach (var p in permissoes)
            {
                Console.WriteLine(p);
            }
        }
    }
}
