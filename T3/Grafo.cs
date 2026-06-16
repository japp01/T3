using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3
{
    internal class Grafo
    {
        public NodoVertice Primero;
        public void AgregarArista(int origen, int destino,
                            double distancia, double tiempo)
        {

        }
        private void AgregaVertice(int id)
        {

        }
        private bool ExisteArista(int origen, int destino)
        {
            
        }
        private void AgregarAristaDirigida(int origen, int destino,
                                double distancia, double tiempo)
        {

        }
        private int ObtenerVerteceAleatorio(Random rnd)
        {
            int count = 0;
            NodoVertice actual = Primero;
            while(actual != null)
            {
                count++;
                actual = actual.Siguiente;
            }
            if (count == 0)
                return -1;

            int index = rnd.Next(count);
            actual = Primero;
            for(int i = 0; i < index; i++)
            {
                actual = actual.Siguiente;
            }
            return actual.ID;
        }
        public ResultadoRuta BuscarRuta(int origen, int destino, int maxNiveles)
        {

        }
        private void BuscarRutaRecursivo(int actual, int destino, int nivel,
            int maxNiveles, double dist, double tiempo, int[] visitados, 
            int numVisitados, ResultadoRuta mejor)
        {

        }
    }
}
