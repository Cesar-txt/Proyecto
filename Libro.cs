using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto
{
    public class Libro
    {
        public string id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Año { get; set; }
        public bool Disponible { get; set; } = true;

        public Libro(string titulo, string autor, int año, string isbn)
        {
            Titulo = titulo;
            Autor = autor;
            Año = año;
            id = isbn;
            Disponible = true;
        }

        public override string ToString()
        {
            return $"{Titulo} - {Autor} ({Año}) {(Disponible ? "[Disponible]" : "[Prestado]")}";
        }
    }
}

