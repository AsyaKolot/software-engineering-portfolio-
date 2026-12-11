using System;
using System.Collections.Generic;

namespace MovieSorter
{
    public static class Sorter
    {
        public static void MergeSort(List<Movie> list, int left, int right, Func<Movie, Movie, bool> isBetter)
        {
            if (left < right)
            {
                int mid = left + (right - left) / 2;
                MergeSort(list, left, mid, isBetter);
                MergeSort(list, mid + 1, right, isBetter);
                Merge(list, left, mid, right, isBetter);
            }
        }

        private static void Merge(List<Movie> list, int left, int mid, int right, Func<Movie, Movie, bool> isBetter)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;

            Movie[] L = new Movie[n1];
            Movie[] R = new Movie[n2];

            for (int i = 0; i < n1; i++) L[i] = list[left + i];
            for (int j = 0; j < n2; j++) R[j] = list[mid + 1 + j];

            int iIdx = 0, jIdx = 0, k = left;

            while (iIdx < n1 && jIdx < n2)
            {
                if (isBetter(L[iIdx], R[jIdx]))
                {
                    list[k] = L[iIdx];
                    iIdx++;
                }
                else
                {
                    list[k] = R[jIdx];
                    jIdx++;
                }
                k++;
            }

            while (iIdx < n1)
            {
                list[k] = L[iIdx];
                iIdx++;
                k++;
            }

            while (jIdx < n2)
            {
                list[k] = R[jIdx];
                jIdx++;
                k++;
            }
        }
        public static bool CompareMultiField(Movie a, Movie b)
        {
            int genreCompare = string.Compare(a.Genre, b.Genre, StringComparison.OrdinalIgnoreCase);
            if (genreCompare != 0)
            {
                return genreCompare < 0; 
            }

            if (Math.Abs(a.AverageRating - b.AverageRating) > 0.0001)
            {
                return a.AverageRating > b.AverageRating; 
            }

            return a.Year < b.Year; 
        }
    }
}