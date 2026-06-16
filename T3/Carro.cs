using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3
{
    internal class Carro
    {
        public string Placa {  get; set; }
        public string Color { get; set; }
        public string Tipo { get; set; }
        public double SolesxMin { get; set; }
        public int Vertice {  get; set; }
        public Carro(string placa, string color, string tipo, 
                    double solesxMin, int vertice)
        {
            this.Placa = placa;
            this.Color = color;
            this.Tipo = tipo;
            SolesxMin = solesxMin;
            Vertice = vertice;
        }
    }
}
