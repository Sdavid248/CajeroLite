using System;

namespace Cajero
{
    public static class Operaciones
    {
        public static bool Depositar(string idUsuario, decimal monto)
        {
            if (monto <= 0)
                return false;

            int indice = Array.IndexOf(Datos.Usuarios, idUsuario);
            if (indice >= 0)
            {
                Datos.Saldos[indice] += monto;
                return true;
            }

            return false;
        }

        public static bool Retirar(string idUsuario, decimal monto)
        {
            if (monto <= 0)
                return false;

            int indice = Array.IndexOf(Datos.Usuarios, idUsuario);
            if (indice >= 0)
            {
                if (Datos.Saldos[indice] >= monto)
                {
                    Datos.Saldos[indice] -= monto;
                    return true;
                }
                else
                {
                    return false;
                }
            }

            return false;
        }

        public static decimal ConsultarSaldo(string idUsuario)
        {
            return Datos.ObtenerSaldo(idUsuario);
        }
    }
}

