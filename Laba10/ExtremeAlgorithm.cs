namespace Laba10
{
    // Поиск индекса максимального / минимального элемента (первого или последнего из равных)
    internal class ExtremeAlgorithm
    {
        public int FindMaximumIndex(int[] array, bool isFirst)
        {
            return FindExtremeIndex(array, true, isFirst);
        }
        public int FindMinimumIndex(int[] array, bool isFirst)
        {
            return FindExtremeIndex(array, false, isFirst);
        }
        private int FindExtremeIndex(int[] array, bool isMaximum, bool isFirst)
        {
            int extremeIndex = 0;
            for (int i = 1; i < array.Length; i++)
            {
                if (IsBetter(array[i], array[extremeIndex], isMaximum, isFirst))
                {
                    extremeIndex = i;
                }
            }
            return extremeIndex;
        }
        private bool IsBetter(int candidate, int current, bool isMaximum, bool isFirst)
        {
            if (candidate == current)
            {
                return !isFirst;
            }
            return isMaximum ? candidate > current : candidate < current;
        }
    }
}