using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cola
{
    public class Cola<T>
    {
        private T[] elementos;
        private int frente;
        private int final;
        private int tamaño;
        // Constructor que inicializa la cola con una capacidad fija.
        public Cola(int capacidad)
        {
            elementos = new T[capacidad];//Número máximo de elementos permitidos
            frente = 0;
            final = -1;
            tamaño = 0;
        }
        // Verifica si la cola está vacía
        public bool EstaVacia()
        {
            return tamaño == 0;
        }
        // Verifica si la cola está llena.
        public bool EstaLlena()
        {
            return tamaño == elementos.Length;
        }
        // Inserta un nuevo elemento al final de la cola.
        public bool Encolar(T item)
        {
            if (EstaLlena()) return false;

            final = (final + 1) % elementos.Length;
            elementos[final] = item;
            tamaño++;
            return true;
        }
        // Elimina y devuelve el elemento del frente de la cola.
        public T Desencolar()
        {
            if (EstaVacia()) throw new InvalidOperationException("La cola está vacía");

            T item = elementos[frente];
            frente = (frente + 1) % elementos.Length;
            tamaño--;
            return item;
        }
        // Devuelve el elemento del frente sin eliminarlo.
        public T Peek()
        {
            if (EstaVacia()) throw new InvalidOperationException("La cola está vacía");
            return elementos[frente];
        }

        public T[] Listar()
        {
            T[] lista = new T[tamaño];
            for (int i = 0; i < tamaño; i++)
            {
                int index = (frente + i) % elementos.Length;
                lista[i] = elementos[index];
            }
            return lista;
        }
    }
}
