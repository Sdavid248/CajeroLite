using System;

namespace Cajero
{
    public class Program
    {
        static void Main(string[] args)
        {
            IniciarPrograma();
        }

        public static void IniciarPrograma()
        {
            Console.Clear();
            IO.MostrarMensaje("Bienvenido al Cajero");
            InicioSesion();
        }

        public static void InicioSesion()
        {
            int intentos = 0;
            int maxintentos = 3;
            string idUsuario;
            string pin;

            while (intentos < maxintentos)
            {
                idUsuario = IO.LeerTexto("Ingrese su ID de usuario");
                pin = IO.LeerTexto("Ingrese su PIN");

                if (Datos.UsuarioExiste(idUsuario) && Datos.ValidarPin(idUsuario, pin))
                {
                    Console.Clear();
                    IO.MostrarMensaje("Inicio de sesión correcto.");
                    Menu(idUsuario);
                    return;
                }
                else
                {
                    intentos++;
                    IO.MostrarMensaje($"Datos incorrectos. Intentos restantes: {maxintentos - intentos}");
                }
            }
            IO.MostrarMensaje("Demasiados intentos. Programa finalizado.");
        }

        public static void Menu(string idUsuario)
        {
            int opcion = 0;
            do
            {
                Console.Clear();
                IO.MostrarMensaje("==== MENÚ PRINCIPAL ====");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Depositar");
                Console.WriteLine("3. Retirar");
                Console.WriteLine("4. Salir");

                string entrada = IO.LeerTexto("Seleccione una opción");
                int.TryParse(entrada, out opcion);

                switch (opcion)
                {
                    case 1:
                        decimal saldo = Operaciones.ConsultarSaldo(idUsuario);
                        IO.MostrarMensaje($"Su saldo actual es: ${saldo:N2}");
                        IO.Detener();
                        break;

                    case 2:
                        decimal deposito = IO.LeerMonto("Ingrese el monto a depositar");
                        if (Operaciones.Depositar(idUsuario, deposito))
                            IO.MostrarMensaje($"Depósito exitoso. Nuevo saldo: ${Operaciones.ConsultarSaldo(idUsuario):N2}");
                        else
                            IO.MostrarMensaje("Error al realizar el depósito.");
                        IO.Detener();
                        break;

                    case 3:
                        decimal retiro = IO.LeerMonto("Ingrese el monto a retirar");
                        if (Operaciones.Retirar(idUsuario, retiro))
                            IO.MostrarMensaje($"Retiro exitoso. Nuevo saldo: ${Operaciones.ConsultarSaldo(idUsuario):N2}");
                        else
                            IO.MostrarMensaje("Fondos insuficientes o error en la operación.");
                        IO.Detener();
                        break;

                    case 4:
                        IO.MostrarMensaje("Gracias por usar CajeroLite. ¡Hasta pronto!");
                        break;

                    default:
                        IO.MostrarMensaje("Opción no válida. Intente de nuevo.");
                        IO.Detener();
                        break;
                }

            } while (opcion != 4);
        }
    }
}