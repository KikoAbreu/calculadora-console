using System;
namespace Calculator;
public class Operations
{
    public double Somar(double a, double b)
    {
        return a + b;
    }

    public double Subtrair(double a, double b)
    {
        return a - b;
    }

    public double Multiplicar(double a, double b)
    {
        return a * b;
    }

    public double Dividir(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Erro: Um número não pode ser divisível por zero!");
            return 0;
        }
        return a / b;
    }

    public double CalcularIMC(double peso, double altura)
    {
        if (altura <= 0)
        {
            Console.WriteLine("Altura inválida.");
            return 0;
        } 
        return peso / (altura * altura);
    }
}
