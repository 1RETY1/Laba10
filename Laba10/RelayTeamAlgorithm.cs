namespace Laba10
{
    internal class RelayTeamAlgorithm
    {
        public int[] SelectBestRunners(int[] results, int teamSize)
        {
            bool[] isSelected = new bool[results.Length];
            for (int step = 0; step < teamSize; step++)
            {
                isSelected[FindBestFreeRunner(results, isSelected)] = true;
            }
            return GetSelectedIndexes(isSelected, teamSize);
        }
        public int CalculateTotal(int[] results, int[] indexes)
        {
            int total = 0;
            for (int i = 0; i < indexes.Length; i++)
            {
                total += results[indexes[i]];
            }
            return total;
        }
        private int FindBestFreeRunner(int[] results, bool[] isSelected)
        {
            int bestIndex = -1;
            for (int i = 0; i < results.Length; i++)
            {
                if (!isSelected[i] && (bestIndex == -1 || results[i] < results[bestIndex]))
                {
                    bestIndex = i;
                }
            }
            return bestIndex;
        }
        private int[] GetSelectedIndexes(bool[] isSelected, int teamSize)
        {
            int[] indexes = new int[teamSize];
            int count = 0;
            for (int i = 0; i < isSelected.Length; i++)
            {
                if (isSelected[i])
                {
                    indexes[count] = i;
                    count++;
                }
            }
            return indexes;
        }
    }
}