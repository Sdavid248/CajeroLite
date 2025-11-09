using System;

namespace Cajero
{
    public static class IO
    {
        public static void MostrarMensaje(string mensaje)
        {
            Console.WriteLine(mensaje);
        }

        public static string LeerTexto(string mensaje)
        {
            Console.Write(mensaje + ": ");
            string entrada = Console.ReadLine();
            return entrada;
        }
         
        public static decimal LeerMonto(string mensaje)
        {
            decimal monto;
            Console.Write(mensaje + ": ");
            while (!decimal.TryParse(Console.ReadLine(), out monto) || monto <= 0)
            {
                Console.WriteLine("Monto inválido, intente de nuevo.");
                Console.Write(mensaje + ": ");
            }
            return monto;
        }
        public static void Detener()
        {
            Console.WriteLine("presionar una tecla");
            Console.ReadKey();
        }
    }
}
