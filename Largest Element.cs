// Find the largest element in an array
//
//input:
// 5
//   10 34 25 40 60
// output:
// 60

// Solution

using System;

class Program
{
    static void Main()
    {
      int n = Convert.ToInt32(Console.ReadLine());
      int[] arr = new int[n];
      for (int i = 0; i < n; i++)
      {
        arr[i] = Convert.ToInt32(Console.ReadLine());
      }
      int max = arr[0];

        foreach (int num in arr)
        {
            if (num > max)
                max = num;
        }

        Console.WriteLine(max);
    }
}
