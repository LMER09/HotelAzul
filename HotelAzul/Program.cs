using System;

namespace HotelAzul
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Deposite el monto:");
            double deposito = double.Parse(Console.ReadLine());
            Console.WriteLine("Pagara con tarjeta?");
            string tarjeta1 = Console.ReadLine();
            Console.WriteLine("En cuantos dias sera su llegada?");
            double dias = double.Parse(Console.ReadLine());
            Console.WriteLine("Es cliente VIP? (True or False)");
            bool vip = bool.Parse(Console.ReadLine());

            bool tarjeta;

            if (string.IsNullOrEmpty(tarjeta1) || tarjeta1 == "No")
            {
                tarjeta = false;
            }
            else
                if (tarjeta1 == "si")
                {
                    tarjeta = true;
                }
                else
                {
                    tarjeta = false;
                }

            if (((deposito > 0 || tarjeta) && dias >= 2) || vip == true)
            {
                Console.WriteLine("Su reserva fue confirmada");
            }
            else
            {
                Console.WriteLine("Su reserva ha sido rechazada");
            }

            Console.ReadKey();
        }
    }
}