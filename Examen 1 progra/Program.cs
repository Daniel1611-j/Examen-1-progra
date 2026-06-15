using System;

class Program
{
    static void Main()
    {
        // Vector que almacena los tipos de membresía disponibles
        string[] membresias = { "Basica", "Estandar", "Premium", "Familiar", "Estudiantil" };

        // Matriz para guardar los registros de pagos
        // Columna 0 = Índice de membresía
        // Columna 1 = Monto pagado
        // Columna 2 = Estado
        double[,] transacciones = new double[20, 3];

        // Variable para controlar la cantidad de registros almacenados
        int contador = 0;
        int opcion;

        do
        {
            Console.Clear();

            // Menú principal del sistema
            Console.WriteLine("=== GIMNASIO SOLIDARIO ===");
            Console.WriteLine("1. Registrar pago");
            Console.WriteLine("2. Mostrar registros");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opcion: ");
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    // Llama a la función para registrar un pago
                    RegistrarPago(membresias, transacciones, ref contador);
                    break;

                case 2:
                    // Llama a la función que muestra los registros guardados
                    MostrarRegistros(membresias, transacciones, contador);
                    break;

                case 3:
                    Console.WriteLine("Gracias por utilizar el sistema.");
                    break;

                default:
                    Console.WriteLine("Opcion incorrecta.");
                    break;
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();

        } while (opcion != 3); // El ciclo termina cuando el usuario selecciona salir
    }

    static void RegistrarPago(string[] membresias, double[,] transacciones, ref int contador)
    {
        Console.Clear();

        Console.WriteLine("Tipos de Membresia:");

        // Muestra todas las membresías disponibles
        for (int i = 0; i < membresias.Length; i++)
        {
            Console.WriteLine(i + ". " + membresias[i]);
        }

        // Solicita los datos del pago
        Console.Write("Digite el indice de la membresia: ");
        int indice = Convert.ToInt32(Console.ReadLine());

        Console.Write("Digite el monto pagado: ");
        double monto = Convert.ToDouble(Console.ReadLine());

        Console.Write("Estado (0=Cancelado, 1=Activo, 2=Finalizado): ");
        int estado = Convert.ToInt32(Console.ReadLine());

        // Guarda la información en la matriz
        transacciones[contador, 0] = indice;
        transacciones[contador, 1] = monto;
        transacciones[contador, 2] = estado;

        // Aumenta el contador para el siguiente registro
        contador++;

        Console.WriteLine("Pago registrado correctamente.");
    }

    static void MostrarRegistros(string[] membresias, double[,] transacciones, int contador)
    {
        Console.Clear();

        Console.WriteLine("=== REGISTROS DEL GIMNASIO ===\n");

        // Recorre la matriz y muestra todos los registros almacenados
        for (int i = 0; i < contador; i++)
        {
            int indice = (int)transacciones[i, 0];

            Console.WriteLine("Membresia: " + membresias[indice]);
            Console.WriteLine("Monto Pagado: ₡" + transacciones[i, 1]);

            // Muestra el estado según el código almacenado
            if (transacciones[i, 2] == 0)
                Console.WriteLine("Estado: Cancelado");
            else if (transacciones[i, 2] == 1)
                Console.WriteLine("Estado: Activo");
            else
                Console.WriteLine("Estado: Finalizado");

            Console.WriteLine("----------------------------");
        }
    }
}