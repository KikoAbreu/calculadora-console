using System.Diagnostics;

namespace Calculator;
public class DisplayMenu
{

    public int Resultado {get; private set;}

    public void Exibir()
    {
        Console.WriteLine("========= Calculadora Console =========");
        Console.WriteLine("\n==== MENU ====");
        Console.WriteLine("1 - Somar");
        Console.WriteLine("2 - Subtrair");
        Console.WriteLine("3 - Multiplicar");
        Console.WriteLine("4 - Dividir");
        Console.WriteLine("5 - IMC");
        Console.WriteLine("6 - Sair do programa");

        Console.Write("Digite a opção desejada: ");
        string? escolha = Console.ReadLine();

        if (!string.IsNullOrEmpty(escolha))
        {
            Resultado = int.Parse(escolha);
        }
        else
        {
            Console.WriteLine("Por favor insira uma opção válida.");
            Resultado = 0;
        }
    }
    


    



}