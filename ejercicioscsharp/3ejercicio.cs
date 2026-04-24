using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Ingrese su peso (kg): ");
        double peso = double.Parse(Console.ReadLine());

        Console.Write("Ingrese su estatura (m): ");
        double estatura = double.Parse(Console.ReadLine());

        double imc = peso / Math.Pow(estatura, 2);

        string clasificacion;

        if (imc < 18.5)
            clasificacion = "Bajo peso";
        else if (imc < 25)
            clasificacion = "Normal";
        else if (imc < 30)
            clasificacion = "Sobrepeso";
        else
            clasificacion = "Obesidad";

        Console.WriteLine("IMC: " + Math.Round(imc, 2));
        Console.WriteLine("Clasificación: " + clasificacion);
    }
}