using System;

namespace LivroCategoria
{
    internal class Livro
    {

        private string _titulo;
        private string _autor;
        private string _ano;
        private Categoria _categoria;

        public Livro(string titulo, string autor, string ano, Categoria categoria)
        {
            _titulo = titulo;
            _autor = autor;
            _ano = ano;
            _categoria = categoria;
        }
        public string Titulo
        {
            get { return _titulo; }
            set { if (!string.IsNullOrWhiteSpace(value)) _titulo = value; }
        }

        public string Autor
        {
            get { return _autor; }
            set { if (!string.IsNullOrWhiteSpace(value)) _autor = value; }
        }

        public string Ano
        {
            get { return _ano; }
            set { if (!string.IsNullOrWhiteSpace(value)) _ano = value; }
        }

        public Categoria Categoria
        {
            get { return _categoria; }
            set { if (value != null) _categoria = value; }
        }
    }
}
