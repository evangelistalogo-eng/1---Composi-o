using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace _10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Impressora impressora = new Impressora();
            impressora.ImprimirDocumento();

        }
       public class Cartucho
       {
            public void Usar()
            {
                Console.WriteLine("Cartucho em uso!");
            }
       }
        public class Impressora
        {
            public Cartucho cartucho;
            public Impressora()
            {
                cartucho = new Cartucho();
            }
            public void ImprimirDocumento()
            {
                cartucho.Usar();
            }
        }
    }
}
