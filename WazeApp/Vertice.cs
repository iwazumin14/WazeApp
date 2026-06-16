using System;
using System.Collections.Generic;
using System.Text;

namespace WazeApp
{
    internal class Vertice
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        // Constructor para crear un nuevo lugar
        public Vertice(int id, string nombre)
        {
            Id = id;
            Nombre = nombre;
        }
    }
}
