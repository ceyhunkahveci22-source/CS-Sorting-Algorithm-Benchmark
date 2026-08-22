using System;
using System.Diagnostics;

namespace AlgorithmBenchmark
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] sizes = { 1000, 5000, 10000 };

            Console.WriteLine("=== Sorting Algorithm Performance Benchmark ===");
            foreach (int size in sizes)
            {
                int[] dataForBubble = GenerateRandomArray(size);
                int[] dataForQuick = (int[])dataForBubble.Clone();

                Console.WriteLine($"\nDataset Size: {size} elements");

                // Benchmark Bubble Sort
                Stopwatch sw = Stopwatch.StartNew();
                BubbleSort(dataForBubble);
                sw.Stop();
                Console.WriteLine($"Bubble Sort Execution Time : {sw.ElapsedMilliseconds} ms");

                // Benchmark Quick Sort
                sw.Restart();
                QuickSort(dataForQuick, 0, dataForQuick.Length - 1);
                sw.Stop();
                Console.WriteLine($"Quick Sort Execution Time  : {sw.ElapsedMilliseconds} ms");
            }
        }

        static int[] GenerateRandomArray(int size)
        {
            Random rand = new Random(42);
            int[] arr = new int[size];
            for (int i = 0; i < size; i++) arr[i] = rand.Next(1, 100000);
            return arr;
        }

        static void BubbleSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
                for (int j = 0; j < n - i - 1; j++)
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
        }

        static void QuickSort(int[] arr, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(arr, low, high);
                QuickSort(arr, low, pi - 1);
                QuickSort(arr, pi + 1, high);
            }
        }

        static int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = (low - 1);
            for (int j = low; j < high; j++)
            {
                if (arr[j] < pivot)
                {
                    i++;
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }
            int temp1 = arr[i + 1];
            arr[i + 1] = arr[high];
            arr[high] = temp1;
            return i + 1;
        }
    }
}
