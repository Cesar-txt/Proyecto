using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto
{
    public class ListaDoble
    {
        public NodoDoble Head { get; private set; }
        public NodoDoble Tail { get; private set; }

        public void InsertarFinal(Libro libro)
        {
            NodoDoble nuevo = new NodoDoble(libro);
            if (Head == null)
                Head = Tail = nuevo;
            else
            {
                Tail.Next = nuevo;
                nuevo.Prev = Tail;
                Tail = nuevo;
            }
        }

        public Libro[] ToArray()
        {
            int count = 0;
            NodoDoble temp = Head;
            while (temp != null) { count++; temp = temp.Next; }

            Libro[] arr = new Libro[count];
            temp = Head;
            int i = 0;
            while (temp != null)
            {
                arr[i++] = temp.Data;
                temp = temp.Next;
            }
            return arr;
        }

        public Libro[] Buscar(string termino)
        {
            NodoDoble actual = Head;
            int count = 0;
            while (actual != null)
            {
                if (actual.Data.Titulo.IndexOf(termino, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    actual.Data.Autor.IndexOf(termino, StringComparison.OrdinalIgnoreCase) >= 0)
                    count++;
                actual = actual.Next;
            }

            Libro[] resultados = new Libro[count];
            actual = Head;
            int i = 0;
            while (actual != null)
            {
                if (actual.Data.Titulo.IndexOf(termino, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    actual.Data.Autor.IndexOf(termino, StringComparison.OrdinalIgnoreCase) >= 0)
                    resultados[i++] = actual.Data;
                actual = actual.Next;
            }
            return resultados;
        }
        public void OrdenarPorTitulo_Burbuja()
        {
            if (Head == null) return;
            bool swapped;
            do
            {
                swapped = false;
                NodoDoble current = Head;
                while (current.Next != null)
                {
                    if (string.Compare(current.Data.Titulo, current.Next.Data.Titulo, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        (current.Data, current.Next.Data) = (current.Next.Data, current.Data);
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }
        public void OrdenarPorTitulo_Insercion()
        {
            Libro[] arr = ToArray();
            for (int i = 1; i < arr.Length; i++)
            {
                Libro key = arr[i];
                int j = i - 1;
                while (j >= 0 && string.Compare(arr[j].Titulo, key.Titulo, StringComparison.OrdinalIgnoreCase) > 0)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
            Actualizar(arr);
        }
        public void OrdenarPorAno_Seleccion()
        {
            Libro[] arr = ToArray();
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < arr.Length; j++)
                    if (arr[j].Año < arr[min].Año)
                        min = j;
                (arr[i], arr[min]) = (arr[min], arr[i]);
            }
            Actualizar(arr);
        }

        private void Actualizar(Libro[] arr)
        {
            NodoDoble temp = Head;
            int i = 0;
            while (temp != null)
            {
                temp.Data = arr[i++];
                temp = temp.Next;
            }
        }
    }
}