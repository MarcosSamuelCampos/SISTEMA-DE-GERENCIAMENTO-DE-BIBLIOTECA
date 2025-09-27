using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LivroCategoria
{
    internal class Biblioteca
    {
        private List<Categoria> categorias;
        private List<Livro> livros;
        

        public Biblioteca()
        {
            livros = new List<Livro>();
            categorias = new List<Categoria>();
        }

        public void AdicionarCategoria(Categoria categoria)
        {
            foreach (var categorialoop in categorias)
            {
                if (categorialoop.Nome.ToLower() == categoria.Nome.ToLower())
                {
                    Console.WriteLine("Essa Categoria ja existe. ");
                    return;
                }
            }

            categorias.Add(categoria);
            Console.WriteLine($"Categoria '{categoria.Nome}' foi cadastrada. ");
        }
        public void ListarCategorias()
        {
            Console.WriteLine("Categorias disponiveis:");
            if (categorias.Count == 0)
            {
                Console.WriteLine("Nenhuma categoria foi cadastrada.");
                return;
            }

            int contador = 1;
            foreach (var categorialoop in categorias)
            {
                Console.WriteLine($"{contador} - {categorialoop.Nome}");
                contador++;
            }
        }
        public void AdicionarLivro(Livro livro)
        {
            bool categoriaExistente = false;
            foreach (var categorialoop in categorias)
            {
                if (categorialoop.Nome.Equals(livro.Categoria.Nome, StringComparison.CurrentCultureIgnoreCase))
                {
                    categoriaExistente = true;
                    break;
                }
            }

            if (!categoriaExistente)
            {
                Console.WriteLine($"A categoria '{livro.Categoria.Nome}' não existe !");
                return;
            }

            livros.Add(livro);
            Console.WriteLine($"Livro '{livro.Titulo}' cadastrado com sucesso!");
        }
        public void ListarLivros()
        {
            Console.WriteLine("Livros no sistema:");
            if (livros.Count == 0)
            {
                Console.WriteLine("Nenhum livro cadastrado.");
                return;
            }

            int contador = 1;
            foreach (var livroloop in livros)
            {
                Console.WriteLine($"{contador} - Título: {livroloop.Titulo}, Autor: {livroloop.Autor}, Ano: {livroloop.Ano}, Categoria: {livroloop.Categoria.Nome}");
                contador++;
            }
        }
        public void ListarLivrosPorCategoria(string nomeCategoria)
        {
            Console.WriteLine($"Livros da categoria '{nomeCategoria}':");
            bool encontrou = false;

            foreach (var livroloop in livros)
            {
                if (livroloop.Categoria.Nome.Equals(nomeCategoria, StringComparison.CurrentCultureIgnoreCase))
                {
                    Console.WriteLine($"- Título: {livroloop.Titulo}, Autor: {livroloop.Autor}, Ano: {livroloop.Ano}");
                    encontrou = true;
                }
            }

            if (!encontrou)
            {
                Console.WriteLine("Nenhum livro encontrado nesta categoria.");
            }
        }
    }
}
