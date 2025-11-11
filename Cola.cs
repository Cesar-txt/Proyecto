using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto
{
    public class solicitud
    {
        public string Usuario { get; set; }
        public string Titulo { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
    }

    public class nodoCola
    {
        public solicitud Data { get; set; }
        public nodoCola Next { get; set; }
        public nodoCola(solicitud s) { Data = s; }
    }

    public class colaSolicitudes
    {
        private nodoCola frente, final;

        public void Encolar(solicitud s)
        {
            nodoCola nuevo = new nodoCola(s);
            if (final == null)
                frente = final = nuevo;
            else
            {
                final.Next = nuevo;
                final = nuevo;
            }
        }

        public solicitud Desencolar()
        {
            if (frente == null) return null;
            solicitud s = frente.Data;
            frente = frente.Next;
            if (frente == null) final = null;
            return s;
        }

        public solicitud[] ToArray()
        {
            nodoCola tmp = frente;
            int c = 0;
            while (tmp != null) { c++; tmp = tmp.Next; }

            solicitud[] arr = new solicitud[c];
            tmp = frente;
            int i = 0;
            while (tmp != null) { arr[i++] = tmp.Data; tmp = tmp.Next; }
            return arr;
        }
    }
}
