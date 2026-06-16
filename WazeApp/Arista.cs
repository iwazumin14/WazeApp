using System;
using System.Collections.Generic;
using System.Text;

namespace WazeApp
{
    internal class Arista
    {
        public int OrigenId { get; set; }
        public int DestinoId { get; set; }
        public int Peso { get; set; } // Representa el tráfico o minutos en Waze

        public Arista(int origenId, int destinoId, int peso)
        {
            OrigenId = origenId;
            DestinoId = destinoId;
            Peso = peso;
        }
    }
}
