using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Proyecto
{
    public class registroDevolucion
    {
        public Libro LibroDevuelto { get; set; }
        public string Observaciones { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
    }

    public class nodoPila
    {
        public registroDevolucion Data { get; set; }
        public nodoPila Next { get; set; }
        public nodoPila(registroDevolucion d) { Data = d; }
    }

    public class pilaDevoluciones
    {
        private nodoPila tope;

        public void Apilar(registroDevolucion reg)
        {
            nodoPila nuevo = new nodoPila(reg);
            nuevo.Next = tope;
            tope = nuevo;
        }

        public registroDevolucion[] ToArray()
        {
            nodoPila tmp = tope;
            int c = 0;
            while (tmp != null) { c++; tmp = tmp.Next; }

            registroDevolucion[] arr = new registroDevolucion[c];
            tmp = tope; int i = 0;
            while (tmp != null) { arr[i++] = tmp.Data; tmp = tmp.Next; }
            return arr;
        }
    }
}
