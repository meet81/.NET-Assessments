using System;
using System.Collections.Generic;

class Student
{
    // 🔹 Private fields
    private int studentId;
    private string name;
    private string department;
    private int year;
    private int marks;

    // 🔹 Constructor
    public Student(int studentId, string name, string department, int year, int marks)
    {
        this.studentId = studentId;
        this.name = name;
        this.department = department;
        this.year = year;
        this.marks = marks;
    }

    // 🔹 Properties (Encapsulation)
    public int StudentId { get { return studentId; } }
    public string Name { get { return name; } }
    public string Department { get { return department; } }
    public int Year { get { return year; } }
    public int Marks { get { return marks; } }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>();

        // 🔹 Task 4: Create multiple student objects
        students.Add(new Student(1, "Meet", "CS", 2, 88));
        students.Add(new Student(2, "Snjay", "IT", 3, 72));
        students.Add(new Student(3, "NIj", "CS", 1, 95));
        students.Add(new Student(4, "Amit", "EC", 4, 81));
        students.Add(new Student(5, "Jay", "IT", 2, 78));

        // 🔹 Task 5: Display all student records
        Console.WriteLine("\n--- All Student Records ---");
        foreach (Student s in students)
        {
            Console.WriteLine($"{s.StudentId} | {s.Name} | {s.Department} | Year {s.Year} | {s.Marks}");
        }

        // 🔹 Task 6: Find students with marks > 75
        Console.WriteLine("\n--- Students with Marks > 75 ---");
        foreach (Student s in students)
        {
            if (s.Marks > 75)
            {
                Console.WriteLine($"{s.Name} - {s.Marks}");
            }
        }

        // 🔹 Task 7: Sort students by marks (descending)
        for (int i = 0; i < students.Count - 1; i++)
        {
            for (int j = i + 1; j < students.Count; j++)
            {
                if (students[i].Marks < students[j].Marks)
                {
                    Student temp = students[i];
                    students[i] = students[j];
                    students[j] = temp;
                }
            }
        }

        Console.WriteLine("\n--- Students Sorted by Marks ---");
        foreach (Student s in students)
        {
            Console.WriteLine($"{s.Name} - {s.Marks}");
        }

        // 🔹 Task 8: Display top 3 scorers
        Console.WriteLine("\n--- Top 3 Scorers ---");
        for (int i = 0; i < 3 && i < students.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {students[i].Name} - {students[i].Marks}");
        }
    }
}
