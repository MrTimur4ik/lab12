using System;

class Program
{
    static void Main()
    {
        
        Console.Write("Введите строку S: ");
        string S = Console.ReadLine();

        Console.Write("Введите число N: ");
        int N = Convert.ToInt32(Console.ReadLine());

        string result;

        if (S.Length > N)
        {
         
            result = S.Substring(S.Length - N);
        }
        else if (S.Length < N)
        {
        
            result = new string('.', N - S.Length) + S;
        }
        else
        {
     
            result = S;
        }

  
        Console.WriteLine($"Результат: {result}");
        Console.WriteLine($"Длина результата: {result.Length}");
    }
}