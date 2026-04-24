using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Ingrese nota de parcial: ");
        double parcial = double.Parse(Console.ReadLine());

        Console.Write("Ingrese nota de final: ");
        double final = double.Parse(Console.ReadLine());

        Console.Write("Ingrese práctica 1: ");
        double p1 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese práctica 2: ");
        double p2 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese práctica 3: ");
        double p3 = double.Parse(Console.ReadLine());

        double menor = Math.Min(p1, Math.Min(p2, p3));
        double prom_prac = (p1 + p2 + p3 - menor) / 2;
        double prom_final = (parcial + final + prom_prac) / 3;

        Console.WriteLine("Promedio final: " + Math.Round(prom_final, 2));

        if (prom_final >= 18)
            Console.WriteLine("Excelente");
        else if (prom_final >= 14)
            Console.WriteLine("Bueno");
        else if (prom_final >= 10)
            Console.WriteLine("Regular");
        else
            Console.WriteLine("Deficiente");
    }
}