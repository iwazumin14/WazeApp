using WazeApp;

static void Main(string[] args)
{
    // 1. Creamos nuestro mapa con espacio para 4 ubicaciones
    Grafo mapaWaze = new Grafo(4);

    // 2. Insertamos los vértices (Nodos)
    mapaWaze.AgregarVertice("Tu Casa");                // ID 0
    mapaWaze.AgregarVertice("Av. Javier Prado");       // ID 1
    mapaWaze.AgregarVertice("Atajo Residencial");      // ID 2
    mapaWaze.AgregarVertice("Tu Universidad");         // ID 3

    // 3. Insertamos las aristas ponderadas (Calles con sus minutos de tráfico)
    mapaWaze.AgregarArista(0, 1, 15); // Casa -> Av. Principal (15 min)
    mapaWaze.AgregarArista(0, 2, 5);  // Casa -> Atajo (5 min)

    mapaWaze.AgregarArista(1, 3, 25); // Av. Principal -> Universidad (25 min)
    mapaWaze.AgregarArista(2, 3, 12); // Atajo -> Universidad (12 min)

    mapaWaze.AgregarArista(2, 1, 2);  // Atajo -> Av. Principal (2 min)

    // 4. Imprimimos los reportes en consola
    mapaWaze.MostrarMatrizCostos();

    // 5. Consultas simuladas del usuario en la App
    mapaWaze.WazeBuscarRutasDirectas(0); // Rutas desde Casa
    mapaWaze.WazeBuscarRutasDirectas(2); // Rutas desde el Atajo

    Console.WriteLine("\nPresiona cualquier tecla para finalizar el simulador...");
    Console.ReadKey();
}