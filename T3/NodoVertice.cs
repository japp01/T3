using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3
{
    internal class NodoVertice
    {
        public int ID { get; set; }
        public NodoArista Primero { get; set; }
        public NodoVertice Siguiente { get; set; }

    }
}
