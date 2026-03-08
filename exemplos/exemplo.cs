using System.Reflection.Emit;   

namespace  cs_novo;

public static class impar_par
{
    public static void Exxecutar()
    {
        Console.Write("Digite um número: ");
        int numero = int.Parse(Console.ReadLine());

        if (numero % 2 == 0)
        {
            Console.WriteLine("Par");
        }
        else
        {
            Console.WriteLine("Ímpar");
        }
    }
}