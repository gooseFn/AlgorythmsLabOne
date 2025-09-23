using AlgorythmsLab.Benchmark;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    public class TimSortTask(int[] data) : ITask
    {
        private const int MIN_MERGE = 32;
        private const int MIN_GALLOP = 7;

        public void Run()
        {
            if (data == null || data.Length <= 1)
                return;

            int n = data.Length;
            int minRun = MinRunLength(n);

            // Разбиваем на подмассивы и сортируем их
            for (int i = 0; i < n; i += minRun)
            {
                int end = Math.Min(i + minRun - 1, n - 1);
                InsertionSort(data, i, end);
            }

            // Многофазное слияние
            for (int size = minRun; size < n; size = 2 * size)
            {
                for (int left = 0; left < n; left += 2 * size)
                {
                    int mid = Math.Min(left + size - 1, n - 1);
                    int right = Math.Min(left + 2 * size - 1, n - 1);

                    if (mid < right)
                    {
                        Merge(data, left, mid, right);
                    }
                }
            }
        }

        // Вычисление минимального размера подмассива
        private static int MinRunLength(int n)
        {
            int r = 0;
            while (n >= MIN_MERGE)
            {
                r |= (n & 1);
                n >>= 1;
            }
            return n + r;
        }

        // Оптимизированная сортировка вставками для double
        private static void InsertionSort(int[] array, int left, int right)
        {
            for (int i = left + 1; i <= right; i++)
            {
                int current = array[i];
                int j = i - 1;

                // Сдвигаем элементы больше текущего
                while (j >= left && array[j] > current)
                {
                    array[j + 1] = array[j];
                    j--;
                }
                array[j + 1] = current;
            }
        }

        // Основное слияние для double
        private static void Merge(int[] array, int left, int mid, int right)
        {
            int len1 = mid - left + 1;
            int len2 = right - mid;

            int[] leftArr = new int[len1];
            int[] rightArr = new int[len2];

            Array.Copy(array, left, leftArr, 0, len1);
            Array.Copy(array, mid + 1, rightArr, 0, len2);

            int i = 0, j = 0, k = left;

            while (i < len1 && j < len2)
            {
                if (leftArr[i] <= rightArr[j])
                {
                    array[k] = leftArr[i];
                    i++;
                }
                else
                {
                    array[k] = rightArr[j];
                    j++;
                }
                k++;
            }

            // Копируем остатки из левого массива
            while (i < len1)
            {
                array[k] = leftArr[i];
                i++;
                k++;
            }

            // Копируем остатки из правого массива
            while (j < len2)
            {
                array[k] = rightArr[j];
                j++;
                k++;
            }
        }
    }
}

