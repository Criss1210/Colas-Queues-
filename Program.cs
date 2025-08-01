namespace Colas_Queues_
{
    class BancoInteractivo
    {
        static Queue<string> clientes = new Queue<string>();

        static void Main()
        {
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("\n.....Menu Banco.....");
                Console.WriteLine("1 Agregar cliente a la cola");
                Console.WriteLine("2 Atender cliente");
                Console.WriteLine("3 Mostrar clientes en espera");
                Console.WriteLine("4 Salir");
                Console.Write("Selecciona una opcion ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        AgregarCliente();
                        break;

                    case "2":
                        AtenderCliente();
                        break;

                    case "3":
                        MostrarClientes();
                        break;

                    case "4":
                        continuar = false;
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opcion no valida, intenta nuevamente");
                        break;
                }
            }
        }

        static void AgregarCliente()
        {
            Console.Write("Nombre del cliente: ");
            string nombre = Console.ReadLine();
            clientes.Enqueue(nombre);
            Console.WriteLine($"{nombre} ha sido agregado a la cola");
        }

        static void AtenderCliente()
        {
            if (clientes.Count > 0)
            {
                string cliente = clientes.Dequeue();
                Console.WriteLine($"Atendiendo a: {cliente}");
            }
            else
            {
                Console.WriteLine("No hay clientes en espera");
            }
        }

        static void MostrarClientes()
        {
            Console.WriteLine("\n.....Clientes en Espera....");

            if (clientes.Count == 0)
            {
                Console.WriteLine("No hay clientes en la cola");
            }
            else
            {
                foreach (var cliente in clientes)
                {
                    Console.WriteLine($" {cliente}");
                }
            }

        }
    }
}
