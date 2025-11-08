namespace Calculator;

public class Program
{
    public static void Main()
    {
        DisplayMenu menu = new DisplayMenu();
        Operations op = new Operations();

        bool executando = true;

        while (executando)
        {
            menu.Exibir();

            switch (menu.Resultado)
            {
                case 1:
                    Console.Write("Digite o primeiro número: ");
                    double a1 = double.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    double b1 = double.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado da soma: {op.Somar(a1, b1)}");
                    break;

                case 2:
                    Console.Write("Digite o primeiro número: ");
                    double a2 = double.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    double b2 = double.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado da subtração: {op.Subtrair(a2, b2)}");
                    break;

                case 3:
                    Console.Write("Digite o primeiro número: ");
                    double a3 = double.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    double b3 = double.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado da multiplicação: {op.Multiplicar(a3, b3)}");
                    break;

                case 4:
                    Console.Write("Digite o primeiro número: ");
                    double a4 = double.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    double b4 = double.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado da divisão: {op.Dividir(a4, b4)}");
                    break;

                case 5:
                    Console.Write("Digite seu peso (kg): ");
                    double peso = double.Parse(Console.ReadLine());
                    Console.Write("Digite sua altura (m): ");
                    double altura = double.Parse(Console.ReadLine());
                    double imc = op.CalcularIMC(peso, altura);
                    Console.WriteLine($"Seu IMC é: {imc:F2}");
                    break;

                case 6:
                    Console.WriteLine("Saindo do programa...");
                    Console.WriteLine("Obrigado por usar nossa calculadora! :)");
                    executando = false;
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            if (executando)
            {
                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}