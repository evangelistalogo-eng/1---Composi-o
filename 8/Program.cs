using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Restaurante restaurante = new Restaurante();
            restaurante.ServirCliente();

        }
        public class Cozinha
        {
            public void PrepararComida()
            {
                Console.WriteLine("Comida sendo preparada!");
            }
        }
        public class Restaurante
        {
            public Cozinha cozinha;
            public Restaurante()
            {
               cozinha = new Cozinha();  
            }
            public void ServirCliente()
            {
                cozinha.PrepararComida();
            }
        }

    }
}
