using System;

namespace Laba10
{
    internal class ArrayHelper
    {
        private readonly Random _random = new Random();
        public int[] CreateRandomArray(int length, int minValue, int maxValue)
        {
            int[] array = new int[length];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = _random.Next(minValue, maxValue + 1);
            }
            return array;
        }
        public int[] CreateUniqueArray(int length, int minValue, int maxValue)
        {
            int[] array = new int[length];
            for (int i = 0; i < array.Length; i++)
            {
                int value;
                do
                {
                    value = _random.Next(minValue, maxValue + 1);
                }
                while (Array.IndexOf(array, value, 0, i) >= 0);
                array[i] = value;
            }
            return array;
        }
        public void PrintArray(string title, int[] array)
        {
            Console.WriteLine($"{title}: {string.Join("  ", array)}");
        }
    }
}