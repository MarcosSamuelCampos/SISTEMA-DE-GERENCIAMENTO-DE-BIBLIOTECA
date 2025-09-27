using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LivroCategoria
{
    internal class Categoria
    {
        private string _nome = "";


        public Categoria(string nome)
        {
            this._nome = nome;
        }
        public string Nome
        {
            get 
            {
                return _nome; 
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _nome = value;
                }
            }
        }
    }
}