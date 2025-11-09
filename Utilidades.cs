using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cajero
{
    public static class Utilidades
    {
        
        public static bool EsMontoValido(decimal monto)
        {
            return monto > 0;
        }

        public static bool EsOpcionValida(string opcion, int min, int max)
        {
            int valor;
            if (int.TryParse(opcion, out valor))
            {
                return valor >= min && valor <= max;
            }
            return false;
        }

        
        public static void Pausar()
        {
            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}