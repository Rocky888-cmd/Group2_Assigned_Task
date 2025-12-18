namespace StudentManagementSystem
{
    public class Student
    {
        public string ID;
        public string Name;
        public int Age;
        public double GPA;
        public string Course;

        public Student(string id, string name, int age, double gpa, string course)
        {
            ID = id;
            Name = name;
            Age = age;
            GPA = gpa;
            Course = course;
        }

        public override string ToString()
        {
            return $"{ID}\t{Name,-20}\t{Age}\t{GPA:F2}\t{Course}";
        }
    }
}
