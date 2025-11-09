using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cajero
{
    public static class Datos
    {
        public static string[] Usuarios = { "01", "02", "03" };
        public static string[] Pines = { "1234", "5678", "91011" };
        public static decimal[] Saldos = { 200000m, 150000m, 300000m };

        public static bool UsuarioExiste(string id)
        {
            return Usuarios.Contains(id);
        }

        public static bool ValidarPin(string id, string pin)
        {
            int indice = Array.IndexOf(Usuarios, id);
            return (indice >= 0 && Pines[indice] == pin);
        }

        public static decimal ObtenerSaldo(string id)
        {
            int indice = Array.IndexOf(Usuarios, id);
            if (indice >= 0)
                return Saldos[indice];
            throw new Exception("Usuario no encontrado");
        }

        public static void ActualizarSaldo(string id, decimal nuevoSaldo)
        {
            int indice = Array.IndexOf(Usuarios, id);
            if (indice >= 0)
                Saldos[indice] = nuevoSaldo;
            else
                throw new Exception("Usuario no encontrado");
        }
    }
}
