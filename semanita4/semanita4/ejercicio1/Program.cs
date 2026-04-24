using System;

class Program
{
    static void Main(string[] args)
    {
        double monto, descuento, total;

        Console.Write("Ingrese el monto de la compra: ");
        monto = Convert.ToDouble(Console.ReadLine());

        if (monto >= 100)
        {
            descuento = monto * 0.10;
        }
        else
        {
            descuento = 0;
        }

        total = monto - descuento;

        Console.WriteLine("Total a pagar: " + total);
    }
}