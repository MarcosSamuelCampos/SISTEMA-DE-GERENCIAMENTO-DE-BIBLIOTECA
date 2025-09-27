using System;

namespace LivroCategoria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Biblioteca biblioteca = new Biblioteca();
            bool sair = false;

            while (!sair)
            {
                Console.WriteLine("\n=== Menu Biblioteca ===");
                Console.WriteLine("1 - Adicionar Categoria");
                Console.WriteLine("2 - Listar Categorias");
                Console.WriteLine("3 - Adicionar Livro");
                Console.WriteLine("4 - Listar Livros");
                Console.WriteLine("5 - Listar Livros por Categoria");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        Console.Write("Nome da nova categoria: ");
                        string nomeCategoria = Console.ReadLine();
                        biblioteca.AdicionarCategoria(new Categoria(nomeCategoria));
                        break;

                    case "2":
                        biblioteca.ListarCategorias();
                        break;

                    case "3":
                        Console.Write("Título do livro: ");
                        string titulo = Console.ReadLine();
                        Console.Write("Autor do livro: ");
                        string autor = Console.ReadLine();
                        Console.Write("Ano do livro: ");
                        string ano = Console.ReadLine();
                        Console.Write("Categoria do livro: ");
                        string catLivro = Console.ReadLine();
                        biblioteca.AdicionarLivro(new Livro(titulo, autor, ano, new Categoria(catLivro)));
                        break;

                    case "4":
                        biblioteca.ListarLivros();
                        break;

                    case "5":
                        Console.Write("Nome da categoria para listar livros: ");
                        string catBusca = Console.ReadLine();
                        biblioteca.ListarLivrosPorCategoria(catBusca);
                        break;

                    case "0":
                        sair = true;
                        Console.WriteLine("Saindo...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida! Tente novamente.");
                        break;
                }
            }
        }
    }
}
