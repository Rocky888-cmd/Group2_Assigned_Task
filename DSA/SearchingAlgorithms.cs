namespace StudentManagementSystem
{
    public static class SearchingAlgorithms
    {
        // Assigned: Senobio, Denzel R.
        public static Student? LinearSearchByID(Student[] students, int count, string id)
        {
            for (int i = 0; i < count; i++)
                if (students[i].ID == id)
                    return students[i];
            return null;
        }

        // Assigned: Tuballas, Ronabel
        public static Student? BinarySearchByID(Student[] students, int count, string id)
        {
            Student[] sorted = new Student[count];
            System.Array.Copy(students, sorted, count);
            System.Array.Sort(sorted, (a, b) => string.Compare(a.ID, b.ID));

            int left = 0, right = count - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                int cmp = string.Compare(sorted[mid].ID, id);
                if (cmp == 0) return sorted[mid];
                if (cmp < 0) left = mid + 1;
                else right = mid - 1;
            }
            return null;
        }
    }
}
