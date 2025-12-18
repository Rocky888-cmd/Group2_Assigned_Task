using System;
using System.Collections;
using System.Text.RegularExpressions;

namespace StudentManagementSystem
{
    class Program
    {
        // ===============================
        // SHARED DATA STRUCTURES
        // ===============================
        static Student[] students = new Student[100];                 // Array
        static int studentCount = 0;
        static Hashtable studentTable = new Hashtable();              // Hash Table
        static Stack<Student> undoStack = new Stack<Student>();       // Undo Stack
        static Stack<Student> redoStack = new Stack<Student>();       // Redo Stack
        static EnrollmentQueue enrollQueue = new EnrollmentQueue(50); // Queue
        static StudentGraph studentGraph = new StudentGraph();        // Graph

        static void Main()
        {
            InitializeSampleData();

            while (true)
            {
                Console.WriteLine("\n===== STUDENT INFORMATION SYSTEM =====");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View All Students");
                Console.WriteLine("3. Search Student by ID");
                Console.WriteLine("4. Undo Last Add");
                Console.WriteLine("5. Redo Last Add");
                Console.WriteLine("6. Queue Enrollment");
                Console.WriteLine("7. Process Enrollment");
                Console.WriteLine("8. Exit");
                Console.Write("Enter Choice from 1 - 8: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1": AddStudent(); break;          // Assigned: Irene Cebuano
                    case "2": ViewStudents(); break;        // Assigned: Jennie Señar
                    case "3": SearchStudent(); break;       // Assigned: Ariane Polo
                    case "4": UndoLastAdd(); break;         // Assigned: Dizon, Judy Marie
                    case "5": RedoLastFunction(); break;    // Assigned: Carpio, Lyndel
                    case "6": QueueEnroll(); break;         // Assigned: Balansag, Geraldine (Enqueue)
                    case "7": ProcessEnroll(); break;       // Assigned: Dela Cerna, Nicole (Dequeue)
                    case "8":
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("❌ Invalid choice!");
                        break;
                }
            }
        }

        // ===============================
        // INITIAL SAMPLE DATA
        // ===============================
        static void InitializeSampleData()
        {
            AddStudentToSystem(new Student("100001", "Alice Johnson", 20, 3.8, "Computer Science"));
            AddStudentToSystem(new Student("100002", "Bob Smith", 21, 3.5, "Mathematics"));
            AddStudentToSystem(new Student("100003", "Charlie Brown", 22, 3.9, "Physics"));
            AddStudentToSystem(new Student("100004", "Diana Prince", 20, 3.7, "Engineering"));
            AddStudentToSystem(new Student("100005", "Evan Wright", 23, 3.6, "Biology"));

            studentGraph.AddConnection("100001", "100002");
            studentGraph.AddConnection("100001", "100003");
            studentGraph.AddConnection("100002", "100004");
            studentGraph.AddConnection("100003", "100005");
        }

        static void AddStudentToSystem(Student student)
        {
            if (studentCount < students.Length)
            {
                students[studentCount++] = student;
                studentTable[student.ID] = student;
                studentGraph.AddStudent(student.ID);
            }
        }

        // ==================================================
        // ADD STUDENT
        // Assigned: Irene Cebuano
        // ==================================================
        static void AddStudent()
        {
            Console.WriteLine("\n--- ADD STUDENT ---");

            string id;
            while (true)
            {
                Console.Write("Enter Student ID (6 digits): ");
                id = Console.ReadLine() ?? "";
                if (Regex.IsMatch(id, @"^\d{6}$") && !studentTable.ContainsKey(id))
                    break;
                Console.WriteLine("❌ Invalid or duplicate ID!");
            }

            Console.Write("Enter Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Age: ");
            int age = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter GPA: ");
            double gpa = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter Course: ");
            string course = Console.ReadLine() ?? "";

            Student newStudent = new Student(id, name, age, gpa, course);
            AddStudentToSystem(newStudent);

            undoStack.Push(newStudent);
            redoStack.Clear();

            Console.WriteLine("✔ Student added successfully!");
        }

        // ==================================================
        // VIEW STUDENTS
        // Assigned: Jennie Señar
        // ==================================================
        static void ViewStudents()
        {
            Console.WriteLine("\nID\t\tName\t\t\tAge\tGPA\tCourse");
            Console.WriteLine(new string('-', 70));

            for (int i = 0; i < studentCount; i++)
                Console.WriteLine(students[i]);

            Console.WriteLine("\nS - Sort by GPA (Bubble Sort)");
            Console.WriteLine("N - Sort by Name (Quick Sort)");
            Console.WriteLine("G - View Graph");
            Console.WriteLine("X - Back");

            string option = Console.ReadLine()?.ToUpper() ?? "";

            switch (option)
            {
                case "S": SortByGPA(); break;   // Assigned: Clarissa Abondo
                case "N": SortByName(); break;  // Assigned: Eulin, Jona Mae
                case "G": ViewGraph(); break;   // Assigned: LyDel
            }
        }

        // ==================================================
        // SEARCH STUDENT
        // Assigned: Ariane Polo
        // ==================================================
        static void SearchStudent()
        {
            Console.Write("Enter Student ID: ");
            string id = Console.ReadLine() ?? "";

            Console.WriteLine("L - Linear Search");
            Console.WriteLine("B - Binary Search");
            Console.WriteLine("T - BFS Traversal");

            string option = Console.ReadLine()?.ToUpper() ?? "";

            if (option == "L")
            {
                // Assigned: Senobio, Denzel R.
                var result = SearchingAlgorithms.LinearSearchByID(students, studentCount, id);
                Console.WriteLine(result != null ? $"Found: {result.Name}" : "Not found");
            }
            else if (option == "B")
            {
                // Assigned: Tuballas, Ronabel
                var result = SearchingAlgorithms.BinarySearchByID(students, studentCount, id);
                Console.WriteLine(result != null ? $"Found: {result.Name}" : "Not found");
            }
            else if (option == "T")
            {
                studentGraph.BFS(id);
            }
        }

        // ==================================================
        // UNDO
        // Assigned: Dizon, Judy Marie
        // ==================================================
        static void UndoLastAdd()
        {
            if (undoStack.Count == 0)
            {
                Console.WriteLine("No action to undo.");
                return;
            }

            Student removed = undoStack.Pop();
            redoStack.Push(removed);

            for (int i = 0; i < studentCount; i++)
            {
                if (students[i].ID == removed.ID)
                {
                    for (int j = i; j < studentCount - 1; j++)
                        students[j] = students[j + 1];
                    studentCount--;
                    break;
                }
            }

            studentTable.Remove(removed.ID);
            Console.WriteLine("✔ Undo successful.");
        }

        // ==================================================
        // REDO
        // Assigned: Carpio, Lyndel
        // ==================================================
        static void RedoLastFunction()
        {
            if (redoStack.Count == 0)
            {
                Console.WriteLine("No action to redo.");
                return;
            }

            Student restored = redoStack.Pop();
            AddStudentToSystem(restored);
            undoStack.Push(restored);

            Console.WriteLine("✔ Redo successful.");
        }

        // ==================================================
        // ENQUEUE
        // Assigned: Balansag, Geraldine
        // ==================================================
        static void QueueEnroll()
        {
            Console.Write("Enter Student ID: ");
            string id = Console.ReadLine() ?? "";
            enrollQueue.Enqueue(id);
        }

        // ==================================================
        // DEQUEUE
        // Assigned: Dela Cerna, Nicole
        // ==================================================
        static void ProcessEnroll()
        {
            string? id = enrollQueue.Dequeue();
            if (id != null)
                Console.WriteLine($"Processed enrollment for {id}");
            else
                Console.WriteLine("Queue empty.");
        }

        // ==================================================
        // BUBBLE SORT
        // Assigned: Clarissa Abondo
        // ==================================================
        static void SortByGPA()
        {
            SortingAlgorithms.BubbleSortByGPA(students, studentCount);
        }

        // ==================================================
        // QUICK SORT
        // Assigned: Eulin, Jona Mae
        // ==================================================
        static void SortByName()
        {
            SortingAlgorithms.QuickSortByName(students, 0, studentCount - 1);
        }

        // ==================================================
        // GRAPH BFS
        // Assigned: LyDel
        // ==================================================
        static void ViewGraph()
        {
            Console.Write("Enter Student ID: ");
            string id = Console.ReadLine() ?? "";
            var bfs = studentGraph.BFS(id);
            Console.WriteLine(string.Join(" -> ", bfs));
        }
    }
}
