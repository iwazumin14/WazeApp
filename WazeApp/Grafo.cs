using System;
using System.Collections.Generic;
using System.Text;

namespace WazeApp
{
    internal class Grafo
    {
        private const int INF = 9999; // Representa que no hay calle directa
        private int capacidadMaxima;
        private int cantidadVertices;

        private Vertice[] vertices;
        private int[,] matrizCostos;

        // Constructor: definimos el tamaño del mapa
        public Grafo(int tamaño)
        {
            capacidadMaxima = tamaño;
            cantidadVertices = 0;
            vertices = new Vertice[tamaño];
            matrizCostos = new int[tamaño, tamaño];

            // Inicializamos la matriz con INF y ceros en la diagonal
            for(int i = 0; i < tamaño; i++)
            {
                for(int j = 0; j < tamaño; j++)
                {
                    if(i == j)
                        matrizCostos[i, j] = 0; // Distancia a sí mismo
                    else
                        matrizCostos[i, j] = INF; // Sin conexión aún
                }
            }
        }

        // Método para agregar un Nodo/Vértice al mapa
        public void AgregarVertice(string nombre)
        {
            if (cantidadVertices < capacidadMaxima)
            {
                vertices[cantidadVertices] = new Vertice(cantidadVertices, nombre);
                cantidadVertices++;
            }
            else
            {
                Console.WriteLine("Error: Mapa lleno.");
            }
        }

        // Método para conectar dos nodos mediante una Arista ponderada
        public void AgregarArista(int origen, int destino, int peso)
        {
            // Validamos que los IDs existan en nuestro rango
            if(origen >= 0 && origen < cantidadVertices && destino >= 0 && destino < cantidadVertices)
            {
                matrizCostos[origen, destino] = peso; // Grafo Dirigido (sentido único)
            }
        }

        // Método para imprimir la matriz de costos en consola
        public void MostrarMatrizCostos()
        {
            Console.WriteLine("\n=== MATRIZ DE COSTOS (VISTA DE DESARROLLADOR) ===");
            Console.Write("\t");
            for (int i = 0; i < cantidadVertices; i++)
            {
                Console.Write($"[{i}]\t");
            }
            Console.WriteLine("\n--------------------------------------------------");

            for(int i = 0; i < cantidadVertices; i++)
            {
                Console.Write($"[{i}] {vertices[i].Nombre.PadRight(12)}| ");
                for(int j = 0; j < cantidadVertices; j++)
                {
                    if(matrizCostos[i, j] == INF)
                        Console.Write("INF\t");
                    else
                        Console.Write(matrizCostos[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        // Simula la consulta de rutas disponibles de la aplicación Waze
        public void WazeBuscarRutasDirectas(int origenId)
        {
            Console.WriteLine($"\n 🚗 [WAZE] Buscando salidas desde: {vertices[origenId].Nombre}...");
            bool rutasEncontradas = false;

            for(int j = 0; j < cantidadVertices; j++)
            {
                // Si hay un peso real y no es sí mismo
                if (matrizCostos[origenId, j] != INF && matrizCostos[origenId, j] != 0)
                {
                    Console.WriteLine($"  -> Opción: Ir a '{vertices[j].Nombre}' | Tiempo estimado: {matrizCostos[origenId, j]} minutos.");
                    rutasEncontradas = true;
                }
            }

            if(!rutasEncontradas)
            {
                Console.WriteLine("  X No hay calles directas saliendo de este punto.");
            }
        }
    }
}
