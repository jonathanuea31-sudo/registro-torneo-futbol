using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<string, HashSet<string>> torneo = new Dictionary<string, HashSet<string>>();

    static void Main()
    {
        int opcion = 0;

        while (opcion != 5)
        {
            Console.WriteLine("\n===== TORNEO DE FUTBOL =====");
            Console.WriteLine("1. Registrar equipo");
            Console.WriteLine("2. Registrar jugador en equipo");
            Console.WriteLine("3. Mostrar equipos");
            Console.WriteLine("4. Mostrar jugadores de un equipo");
            Console.WriteLine("5. Salir");

            Console.Write("Seleccione una opción: ");
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    RegistrarEquipo();
                    break;

                case 2:
                    RegistrarJugador();
                    break;

                case 3:
                    MostrarEquipos();
                    break;

                case 4:
                    MostrarJugadores();
                    break;

                case 5:
                    Console.WriteLine("Saliendo...");
                    break;
            }
        }
    }

    static void RegistrarEquipo()
    {
        Console.Write("Nombre del equipo: ");
        string equipo = Console.ReadLine();

        if (!torneo.ContainsKey(equipo))
        {
            torneo.Add(equipo, new HashSet<string>());
            Console.WriteLine("Equipo registrado.");
        }
        else
        {
            Console.WriteLine("El equipo ya existe.");
        }
    }

    static void RegistrarJugador()
    {
        Console.Write("Nombre del equipo: ");
        string equipo = Console.ReadLine();

        if (torneo.ContainsKey(equipo))
        {
            Console.Write("Nombre del jugador: ");
            string jugador = Console.ReadLine();

            if (torneo[equipo].Add(jugador))
            {
                Console.WriteLine("Jugador agregado.");
            }
            else
            {
                Console.WriteLine("Jugador ya registrado.");
            }
        }
        else
        {
            Console.WriteLine("El equipo no existe.");
        }
    }

    static void MostrarEquipos()
    {
        Console.WriteLine("\nEquipos registrados:");

        foreach (var equipo in torneo.Keys)
        {
            Console.WriteLine(equipo);
        }
    }

    static void MostrarJugadores()
    {
        Console.Write("Ingrese el equipo: ");
        string equipo = Console.ReadLine();

        if (torneo.ContainsKey(equipo))
        {
            Console.WriteLine("Jugadores:");

            foreach (var jugador in torneo[equipo])
            {
                Console.WriteLine(jugador);
            }
        }
        else
        {
            Console.WriteLine("Equipo no encontrado.");
        }
    }
}