using System;

namespace Laba10
{
    internal class Program
    {
        private const int UniqueArrayLength = 20;
        private const int UniqueMinValue = 1;
        private const int UniqueMaxValue = 100;
        private const int PeopleCount = 30;
        private const int MinBirthYear = 1990;
        private const int MaxBirthYear = 2005;
        private const int ListLength = 15;
        private const int MinAge = 18;
        private const int MaxAge = 80;
        private const int RunnerCount = 23;
        private const int MinRunTime = 1000;
        private const int MaxRunTime = 1500;
        private const int RelayTeamSize = 4;
        private static readonly ArrayHelper _arrayHelper = new ArrayHelper();
        private static readonly ExtremeAlgorithm _extremeAlgorithm = new ExtremeAlgorithm();
        private static readonly RelayTeamAlgorithm _relayTeamAlgorithm = new RelayTeamAlgorithm();
        static void Main(string[] args)
        {
            while (true)
            {
                ShowMenu();
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Ошибка: введите целое число.");
                    continue;
                }
                if (choice == 0)
                {
                    break;
                }
                Console.WriteLine();
                RunTask(choice);
                Console.WriteLine("\nНажмите любую клавишу, чтобы продолжить...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        private static void ShowMenu()
        {
            Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №10 (вариант 11)");
            Console.WriteLine("ВЫБЕРИТЕ НОМЕР ЗАДАЧИ (0 - 4)");
            Console.WriteLine(" 0. Выход из программы");
            Console.WriteLine(" 1. Задание 1 (№11): массив из неповторяющихся случайных чисел");
            Console.WriteLine(" 2. Задание 2 (№11): самый старший человек (первый и последний)");
            Console.WriteLine(" 3. Задание 2 (№22): кто в списке раньше - самый старый или самый молодой");
            Console.WriteLine(" 4. Задание 2 (№33): команда из четырех лучших бегунов для эстафеты");
            Console.Write("\nВаш выбор: ");
        }
        private static void RunTask(int choice)
        {
            switch (choice)
            {
                case 1:
                    RunUniqueArrayTask();
                    break;
                case 2:
                    RunOldestPersonTask();
                    break;
                case 3:
                    RunOldestOrYoungestTask();
                    break;
                case 4:
                    RunRelayTeamTask();
                    break;
                default:
                    Console.WriteLine("Такой задачи нет в списке (от 1 до 4).");
                    break;
            }
        }
        // ЗАДАНИЕ 1
        private static void RunUniqueArrayTask()
        {
            Console.WriteLine("Задание 1 (№11): Массив из неповторяющихся случайных чисел");
            int[] numbers = _arrayHelper.CreateUniqueArray(UniqueArrayLength, UniqueMinValue, UniqueMaxValue);
            _arrayHelper.PrintArray("Массив", numbers);
        }
        // ЗАДАНИЕ 2
        private static void RunOldestPersonTask()
        {
            Console.WriteLine("Задание 2 (№11): Самый старший человек по году рождения");
            int[] birthYears = _arrayHelper.CreateRandomArray(PeopleCount, MinBirthYear, MaxBirthYear);
            _arrayHelper.PrintArray("Годы рождения", birthYears);

            int firstIndex = _extremeAlgorithm.FindMinimumIndex(birthYears, true);
            int lastIndex = _extremeAlgorithm.FindMinimumIndex(birthYears, false);
            Console.WriteLine($"а) Номер первого из самых старших: {firstIndex + 1}");
            Console.WriteLine($"б) Номер последнего из самых старших: {lastIndex + 1}");
        }
        // ЗАДАНИЕ 2
        private static void RunOldestOrYoungestTask()
        {
            Console.WriteLine("Задание 2 (№22): Самый старый или самый молодой человек в списке");
            int[] ages = _arrayHelper.CreateRandomArray(ListLength, MinAge, MaxAge);
            _arrayHelper.PrintArray("Возраст", ages);

            int oldestIndex = _extremeAlgorithm.FindMaximumIndex(ages, true);
            int youngestIndex = _extremeAlgorithm.FindMinimumIndex(ages, true);
            Console.WriteLine($"Самый старый: номер {oldestIndex + 1}, самый молодой: номер {youngestIndex + 1}");
            if (oldestIndex == youngestIndex)
            {
                Console.WriteLine("Возраст у всех одинаковый, это один и тот же человек.");
            }
            else if (oldestIndex < youngestIndex)
            {
                Console.WriteLine("Раньше указан самый старый человек.");
            }
            else
            {
                Console.WriteLine("Раньше указан самый молодой человек.");
            }
        }
        // ЗАДАНИЕ 2
        private static void RunRelayTeamTask()
        {
            Console.WriteLine("Задание 2 (№33): Команда для эстафеты 4 x 100 м");
            int[] results = _arrayHelper.CreateRandomArray(RunnerCount, MinRunTime, MaxRunTime);
            _arrayHelper.PrintArray("Результаты (в сотых долях секунды)", results);

            int[] team = _relayTeamAlgorithm.SelectBestRunners(results, RelayTeamSize);
            Console.WriteLine("Лучшие бегуны (номер: результат):");
            for (int i = 0; i < team.Length; i++)
            {
                Console.WriteLine($"  {team[i] + 1}: {results[team[i]]}");
            }
            Console.WriteLine($"Сумма результатов: {_relayTeamAlgorithm.CalculateTotal(results, team)}");
        }
    }
}