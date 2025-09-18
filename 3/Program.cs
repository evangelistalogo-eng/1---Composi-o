using System;
using System.Globalization;

namespace poo_composicapo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro carro = new Carro();
            carro.ligarMotorCarro();

        }
        public class Motor
        {
            public void ligarMotor()
            {
                Console.WriteLine("Motor ligado.");
            }
        }
        public class Carro
        {
            private Motor motor;

            public Carro()
            {
                motor = new Motor();
            }
            public void ligarMotorCarro()
            {
                motor.ligarMotor();
            }
        }
    }
}