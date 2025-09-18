using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Escola escola = new Escola();
            escola.IniciarAula();


        }
        public class SalaDeAula
        {
            public void AbrirSala()
            {
                Console.WriteLine("Sala de aula aberta!");
            }
        }
        public class Escola
        {
            public SalaDeAula salaDeAula;

            public Escola()
            {
                salaDeAula = new SalaDeAula();
            }
            public void IniciarAula()
            {
                salaDeAula.AbrirSala();
            }
        }
    }
}
