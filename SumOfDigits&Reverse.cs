// 1.Sum of digits

using System;

class Program
{
    static void Main()
    {
        int n = Convert.ToInt32(Console.ReadLine());
        int sum = 0;

        while (n > 0)
        {
            sum += n % 10;
            n /= 10;
        }

        Console.WriteLine(sum);
    }
}

// 2.Reverse a Number

using System;

class Program
{
    static void Main()
    {
        int n = Convert.ToInt32(Console.ReadLine());
        int reverse = 0;

        while (n > 0)
        {
            int digit = n % 10;
            reverse = reverse * 10 + digit;
            n /= 10;
        }

        Console.WriteLine(reverse);
    }
}
