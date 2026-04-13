using System;
using Microsoft.VisualBasic;

namespace MyApp
{
  internal class Program
  {
    static void Main(string[] args)
    {
      //--1--//
      Console.Write("Enter number1: ");
      string? value = Console.ReadLine();

      int[] arr1;

      if (int.TryParse(value, out int number))
      {
        arr1 = new int[number];
        Console.WriteLine(arr1.Length);
      }
      else
      {
        Console.WriteLine("Invalid input");
      }

      //--2--//
      Console.Write("Enter number2: ");
      string? value2 = Console.ReadLine();

      if (int.TryParse(value2, out int number2))
      {
        var arr2 = new int[number2];

        for (int i = arr2.Length; i > 0; i--)
        {
          Console.WriteLine(i);
        }
      }
      else
      {
        Console.WriteLine("Invalid input");
      }

      //--3--//
      Console.Write("enter length: ");
      if (!int.TryParse(Console.ReadLine(), out int length))
      {
        Console.WriteLine("invalid input");
      }

      var arr3 = new int[length];
      int sum = 0;

      for (int a = 1; a <= arr3.Length; a++)
      {
        Console.Write($"enter number: {a}");
        if (!int.TryParse(Console.ReadLine(), out int n3))
        {
          Console.WriteLine("invalid input");
          return;
        }
        sum += n3;
      }

      Console.WriteLine(sum);

      //--4--//
      Console.Write("enter array rows: ");
      if (!int.TryParse(Console.ReadLine(), out int n))
      {
        Console.WriteLine("invalid input");
        return;
      }

      Console.Write("enter array columns: ");
      if (!int.TryParse(Console.ReadLine(), out int m))
      {
        Console.WriteLine("invalid input");
        return;
      }

      var arr4 = new int[n, m];

      for (int b = 0; b < n; b++)
      {
        for (int c = 0; c < m; c++)
        {
          Console.Write($"enter number [{b},{c}]: ");
          string? input = Console.ReadLine();
          if (int.TryParse(input, out int number3))
          {
            arr4[b, c] = number3;
          }
          else
          {
            Console.WriteLine("invalid input");
            return;
          }
        }

        for (int z = 0; z < n; z++)
        {
          for (int x = 0; x < m; x++)
          {
            Console.Write(arr4[z, x] + " ");
          }
          Console.WriteLine();
        }
      }

      // //--5--//
      // Console.Write("enter array rows: ");
      // if (!int.TryParse(Console.ReadLine(), out int o))
      // {
      //   Console.WriteLine("invalid input");
      //   return;
      // }

      // Console.Write("enter array columns: ");
      // if (!int.TryParse(Console.ReadLine(), out int p))
      // {
      //   Console.WriteLine("invalid input");
      //   return;
      // }
      // var arr5 = new int[o, p];
      // var arr6 = new int[o, p];
      // var arr7 = new int[o, p];

      // Console.WriteLine("enter first array:");
      // for (int d = 0; d < o; d++)
      // {
      //   for (int e = 0; e < p; e++)
      //   {
      //     Console.Write($"[{d},{e}]: ");
      //     string? input = Console.ReadLine();
      //     if (int.TryParse(input, out int number4))
      //     {
      //       arr5[d, e] = number4;
      //     }
      //     else
      //     {
      //       Console.WriteLine("invalid input");
      //       return;
      //     }
      //   }
      // }

      // Console.WriteLine("enter second array:");
      // for (int f = 0; f < o; f++)
      // {
      //   for (int g = 0; g < p; g++)
      //   {
      //     Console.Write($"[{f},{g}]: ");
      //     string? input = Console.ReadLine();
      //     if (int.TryParse(input, out int number5))
      //     {
      //       arr6[f, g] = number5;
      //     }
      //     else
      //     {
      //       Console.WriteLine("invalid input");
      //       return;
      //     }
      //   }
      // }

      // for (int h = 0; h < o; h++)
      // {
      //   for (int j = 0; j < p; j++)
      //   {
      //     arr7[h, j] = arr5[h, j] + arr6[h, j];
      //   }
      // }

      // for (int h = 0; h < o; h++)
      // {
      //   for (int j = 0; j < p; j++)
      //   {
      //     Console.Write(arr7[h, j] + " ");
      //   }
      //   Console.WriteLine();
      // }

      //--6--//
      Console.Write("enter rows: ");
      if (!int.TryParse(Console.ReadLine(), out int r))
      {
        Console.WriteLine("invalid input");
        return;
      }

      Console.Write("enter columns: ");
      if (!int.TryParse(Console.ReadLine(), out int s))
      {
        Console.WriteLine("invalid input");
        return;
      }

      var arr8 = new int[r, s];
      var arr9 = new int[r, s];
      var arr10 = new int[r, s];

      Console.WriteLine("enter first array: ");
      for (int k = 0; k < r; k++)
      {
        for (int l = 0; l < s; l++)
        {
          Console.Write($"[{k},{l}]");
          string? input = Console.ReadLine();
          if (int.TryParse(input, out int number6))
          {
            arr8[k, l] = number6;
          }
          else
          {
            Console.WriteLine("invalid input");
            return;
          }
        }
      }
      Console.WriteLine("enter second array: ");
      for (int t = 0; t < r; t++)
      {
        for (int q = 0; q < s; q++)
        {
          Console.Write($"[{t},{q}]");
          string? input = Console.ReadLine();
          if (int.TryParse(input, out int number7))
          {
            arr9[t, q] = number7;
          }
          else
          {
            Console.WriteLine("invalid input");
            return;
          }
        }
      }

      for (int u = 0; u < r; u++)
      {
        for (int v = 0; v < s; v++)
        {
          arr10[u, v] = arr8[u, v] * arr9[u, v];
        }
      }

      for (int u = 0; u < r; u++)
      {
        for (int v = 0; v < s; v++)
        {
          Console.Write(arr10[u, v] + " ");
        }
        Console.WriteLine();
      }

      //--5 Metodai--//
      Console.Write("enter array rows: ");
      if (!int.TryParse(Console.ReadLine(), out int o))
      {
        Console.WriteLine("invalid input");
        return;
      }

      Console.Write("enter array columns: ");
      if (!int.TryParse(Console.ReadLine(), out int p))
      {
        Console.WriteLine("invalid input");
        return;
      }

      var arr1 = new int[o, p];
      var arr2 = new int[o, p];
      var result = new int[o, p];

      FillArray(arr1, o, p);
      FillArray(arr2, o, p);
      AddArrays(arr1, arr2, result, o, p);
      PrintArray(result, o, p);

      static void FillArray(int[,] arr, int rows, int cols)
      {
        for (int x = 0; x < rows; x++)
        {
          for (int y = 0; y < cols; y++)
          {
            Console.Write($"[{x},{y}]: ");
            if (int.TryParse(Console.ReadLine(), out int n))
            {
              arr[x, y] = n;
            }
            else
            {
              Console.WriteLine("Invalid input");
              return;
            }
          }
        }
      }

      static void AddArrays(int[,] arr1, int[,] arr2, int[,] result, int rows, int cols)
      {
        for (int x = 0; x < rows; x++)
        {
          for (int y = 0; y < cols; y++)
          {
            result[x, y] = arr1[x, y] + arr2[x, y];
          }
        }
      }

      static void PrintArray(int[,] arr, int rows, int cols)
      {
        for (int x = 0; x < rows; x++)
        {
          for (int y = 0; y < cols; y++)
          {
            Console.Write(arr[x, y] + " ");
          }
          Console.WriteLine();
        }
      }
    }
  }
}


