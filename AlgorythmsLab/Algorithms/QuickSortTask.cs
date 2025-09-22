using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    internal class QuickSortTask
    {
        public static void QuickSort(double[] array)
        {
            if (array == null || array.Length <= 1)
                return;

            QuickSort(array, 0, array.Length - 1);
        }

        private static void QuickSort(double[] array, int left, int right)
        {
            if (left < right)
            {
                int pivotIndex = Partition(array, left, right);

                QuickSort(array, left, pivotIndex - 1);  // Сортировка левой части
                QuickSort(array, pivotIndex + 1, right); // Сортировка правой части
            }
        }

        private static int Partition(double[] array, int left, int right)
        {
            double pivot = array[right];  // Опорный элемент (последний)
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                if (array[j] <= pivot)
                {
                    i++;
                    Swap(array, i, j);
                }
            }

            Swap(array, i + 1, right);
            return i + 1;
        }

        private static void Swap(double[] array, int i, int j)
        {
            double temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }
}
