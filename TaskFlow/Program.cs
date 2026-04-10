using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace TaskFlow
{
    class Program
    {
        static List<Tarea> tareas = new List<Tarea>();
        static int contadorId = 1;

        static void Main(string[] args)
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n--- SISTEMA TASKFLOW ---");
                Console.WriteLine("1. Crear Tarea");
                Console.WriteLine("2. Listar Todas las Tareas");
                Console.WriteLine("3. Listar por Estado");
                Console.WriteLine("4. Actualizar Estado de Tarea");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                switch (Console.ReadLine())
                {
                    case "1": CrearTarea(); break;
                    case "2": ListarTareas(tareas); break;
                    case "3": ListarPorEstado(); break;
                    case "4": ActualizarEstado(); break;
                    case "5": salir = true; break;
                }
            }
        }

        static void CrearTarea()
        {
            Console.Write("Título (Obligatorio): ");
            string titulo = Console.ReadLine();
            if (string.IsNullOrEmpty(titulo)) { Console.WriteLine("El título es obligatorio."); return; }

            Console.Write("Descripción (Opcional): ");
            string desc = Console.ReadLine();

            Console.Write("Responsable: ");
            string resp = Console.ReadLine();

            tareas.Add(new Tarea(contadorId++, titulo, resp, desc));
            Console.WriteLine("Tarea creada exitosamente.");
        }

        static void ListarTareas(IEnumerable<Tarea> lista)
        {
            Console.WriteLine("\n--- LISTADO DE TAREAS ---");
            foreach (var t in lista)
            {
                Console.WriteLine(t.ToString());
            }
        }

        static void ListarPorEstado()
        {
            Console.WriteLine("1. Pendientes | 2. En Progreso | 3. Completadas");
            string op = Console.ReadLine();
            EstadoTarea filtro = op == "1" ? EstadoTarea.Pendiente : op == "2" ? EstadoTarea.EnProgreso : EstadoTarea.Completada;

            var filtradas = tareas.Where(t => t.Estado == filtro);
            ListarTareas(filtradas);
        }

        static void ActualizarEstado()
        {
            Console.Write("Ingrese el ID de la tarea a modificar: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var tarea = tareas.FirstOrDefault(t => t.Id == id);
                if (tarea != null)
                {
                    Console.WriteLine("Nuevo Estado: 1. Pendiente | 2. En Progreso | 3. Completada");
                    string op = Console.ReadLine();
                    tarea.Estado = op == "1" ? EstadoTarea.Pendiente : op == "2" ? EstadoTarea.EnProgreso : EstadoTarea.Completada;
                    tarea.FechaUltimaModificacion = DateTime.Now;
                    Console.WriteLine("Estado actualizado.");
                }
            }
        }
    }
}