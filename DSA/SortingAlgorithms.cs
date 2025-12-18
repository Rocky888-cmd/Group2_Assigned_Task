namespace StudentManagementSystem
{
    public static class SortingAlgorithms
    {
        // Assigned: Clarissa Abondo
        public static void BubbleSortByGPA(Student[] students, int count)
        {
            for (int i = 0; i < count - 1; i++)
                for (int j = 0; j < count - i - 1; j++)
                    if (students[j].GPA < students[j + 1].GPA)
                    {
                        Student temp = students[j];
                        students[j] = students[j + 1];
                        students[j + 1] = temp;
                    }
        }

        // Assigned: Eulin, Jona Mae
        public static void QuickSortByName(Student[] students, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(students, low, high);
                QuickSortByName(students, low, pi - 1);
                QuickSortByName(students, pi + 1, high);
            }
        }

        private static int Partition(Student[] students, int low, int high)
        {
            Student pivot = students[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
                if (string.Compare(students[j].Name, pivot.Name, true) <= 0)
                {
                    i++;
                    Student temp = students[i];
                    students[i] = students[j];
                    students[j] = temp;
                }

            Student temp1 = students[i + 1];
            students[i + 1] = students[high];
            students[high] = temp1;

            return i + 1;
        }
    }
}
