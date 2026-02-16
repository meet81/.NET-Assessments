using System;
using System.Collections.Generic;

class StudentDetails
{
    public int student_id;
    public string name;
    public string department;
    public int marks;
}

class Program
{
    static void Main()
    {
        List<StudentDetails> students = new List<StudentDetails>();

        // 🔹 Task 1: Accept student details
        Console.Write("Enter number of students: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("\nEnter Student Details");

            StudentDetails s = new StudentDetails();

            Console.Write("Student ID: ");
            s.student_id = int.Parse(Console.ReadLine());

            Console.Write("Name: ");
            s.name = Console.ReadLine();

            Console.Write("Department: ");
            s.department = Console.ReadLine();

            Console.Write("Marks: ");
            s.marks = int.Parse(Console.ReadLine());

            students.Add(s);
        }

        // 🔹 Task 2: Display all student records
        Console.WriteLine("\n--- All Student Records ---");
        foreach (StudentDetails s in students)
        {
            Console.WriteLine($"{s.student_id} | {s.name} | {s.department} | {s.marks}");
        }

        // 🔹 Task 3: Display only name and department
        Console.WriteLine("\n--- Name and Department ---");
        foreach (StudentDetails s in students)
        {
            Console.WriteLine($"{s.name} - {s.department}");
        }

        // 🔹 Task 4: Students with marks > 75
        Console.WriteLine("\n--- Students with Marks > 75 ---");
        foreach (StudentDetails s in students)
        {
            if (s.marks > 75)
            {
                Console.WriteLine($"{s.name} - {s.marks}");
            }
        }

        // 🔹 Task 5: Students from specific department
        Console.Write("\nEnter department to search: ");
        string dept = Console.ReadLine();

        Console.WriteLine($"\n--- Students from {dept} Department ---");
        foreach (StudentDetails s in students)
        {
            if (s.department.Equals(dept, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(s.name);
            }
        }

        // 🔹 Task 6: Sort students by marks (descending order)
        for (int i = 0; i < students.Count - 1; i++)
        {
            for (int j = i + 1; j < students.Count; j++)
            {
                if (students[i].marks < students[j].marks)
                {
                    StudentDetails temp = students[i];
                    students[i] = students[j];
                    students[j] = temp;
                }
            }
        }

        Console.WriteLine("\n--- Students Sorted by Marks (Descending) ---");
        foreach (StudentDetails s in students)
        {
            Console.WriteLine($"{s.name} - {s.marks}");
        }

        // 🔹 Task 7: Display top scorer
        StudentDetails top = students[0];
        Console.WriteLine("\n--- Top Scorer ---");
        Console.WriteLine($"{top.name} ({top.marks})");
    }
}
