using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Ingrese el peso en kg: ");
        double peso = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la estatura en metros: ");
        double estatura = double.Parse(Console.ReadLine());

        // Calcular el IMC
        double imc = peso / Math.Pow(estatura, 2);

        // Redondear a 2 decimales
        double imcRed = Math.Round(imc, 2);

        Console.WriteLine("IMC: " + imcRed);

        // Clasificación
        if (imc < 18.5)
        {
            Console.WriteLine("Bajo peso");
        }
        else if (imc < 25)
        {
            Console.WriteLine("Normal");
        }
        else if (imc < 30)
        {
            Console.WriteLine("Sobrepeso");
        }
        else
        {
            Console.WriteLine("Obesidad");
        }
    }
}