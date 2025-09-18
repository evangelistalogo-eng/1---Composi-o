using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Avião avião = new Avião();
            avião.Decolar();

        }
        public class PilotoAutomatico
        {
            public void Ativar()
            {
                Console.WriteLine("Piloto automático ativado!");
            }
        }
        public class Avião
        {
            public PilotoAutomatico pilotoAutomatico;
            public Avião()
            {
              pilotoAutomatico = new PilotoAutomatico();  
            }
            public void Decolar()
            {
                pilotoAutomatico.Ativar();
            }
        }
    }
}
