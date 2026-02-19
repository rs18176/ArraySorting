using System.Globalization;

public class Program
{
    public static void Main(string[] args)
    {
        int[] arr = { 5, 2, 8, 1, 3 };
        Console.WriteLine("Original array:");
        foreach (int num in arr)
        {
            Console.WriteLine(num + " ");
        }

        // Sort the array
        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = i + 1; j < arr.Length; j++)
            {
                if (arr[i] > arr[j])
                {
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }
        }
        Console.WriteLine("\nSorted array:");
        foreach(int num in arr)
        {
            Console.WriteLine(num + " ");
        }   
    }
}