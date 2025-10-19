using System;

namespace ConsoleApp3
{
    public interface ICalculation
    {
        void Ededler(double a, double b);
        void Toplama(double a, double b);
        void Cixma(double a, double b);
        void Vurma(double a, double b);
        void Bolme(double a, double b);
    }

    internal class Calculator : ICalculation
    {
        public void Ededler(double a, double b)
        {
            Console.WriteLine($" Ededler : {a} , {b}");
        }

        public void Toplama(double a, double b)
        {
            double result = a + b;
            Console.WriteLine($"Toplama : {result}");
        }

        public void Cixma(double a, double b)
        {
            double result = a - b;
            Console.WriteLine($"Cixma: {result}");
        }
          
        public void Vurma(double a, double b)
        {
            double result = a * b;
            Console.WriteLine($"Vurma: {result}");
        }

        public void Bolme(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("0-a bölme olmaz");
                return;
            }
            double result = a / b;
            Console.WriteLine($"Bolme: {result}");
        }
    }
    
    class Program
    {
        static void Main()
        {
            Console.WriteLine("1-ci ededi daxil edin: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("2-ci ededi daxil edin: ");
            double b = Convert.ToDouble(Console.ReadLine());

            Calculator calc = new Calculator();

            calc.Ededler(a, b);
            calc.Toplama(a, b);
            calc.Cixma(a, b);
            calc.Vurma(a, b);
            calc.Bolme(a, b);
        }
    }
}
