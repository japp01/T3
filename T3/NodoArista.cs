using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3
{
    internal class NodoArista
    {
        public int VerticeDestino { get; set; }
        public double Distancia { get; set; }
        public NodoArista Siguiente { get; set; }

        public NodoArista(int verticeDestino, double distancia, NodoArista siguiente)
        {
            VerticeDestino = verticeDestino;
            Distancia = distancia;
            Siguiente = siguiente;
        }
    }
}
