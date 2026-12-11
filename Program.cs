using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("-- Média --");
        Console.WriteLine("");
        Console.WriteLine("Digite as suas notas abaixo.");

        Console.Write("Nota 1: ");
        double n1 = double.Parse(Console.ReadLine());

        Console.Write("Nota 2: ");
        double n2 = double.Parse(Console.ReadLine());

        Console.Write("Nota 3: ");
        double n3 = double.Parse(Console.ReadLine());

        Console.Write("Nota 4: ");
        double n4 = double.Parse(Console.ReadLine());

        Console.WriteLine("");

        if (n1 < 0 || n1 > 10 || n2 < 0 || n2 > 10 || n3 < 0 || n3 > 10 || n4 < 0 || n4 > 10)
        {
            Console.WriteLine("Digite somente notas entre 0 e 10.");
        }
        else
        {
            double media = (n1 + n2 + n3 + n4) / 4;

            if (media < 5)
            {
                Console.WriteLine("Você ficou com média " + media + ". Resultado: Reprovado");
            }
            else if (media <= 6)
            {
                Console.WriteLine("Você ficou com média " + media + ". Resultado: Em recuperação");
            }
            else
            {
                Console.WriteLine("Você ficou com média " + media + ". Resultado: Aprovado");
            }
        }
    }
}
