using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Grade
{
    public int Score { get; set; }
}

class Subject
{
    public string SubjectName { get; set; }
    public string SubjectID { get; set; }

    public Grade Grade { get; set; } = new Grade();
}

class Student
{
    public string FirstName { get; set; }
    public string MiddleInitial { get; set; }
    public string LastName { get; set; }
    public string Birthdate { get; set; }
    public int Age { get; set; }
    public string Address { get; set; }
    public string ContactNumber { get; set; }
    public string Course { get; set; }
    public string Year { get; set; }

    public List<Subject> Subjects { get; set; } = new List<Subject>();
}

class Program
{
    static string filePath = "C:\\Users\\You Are\\Documents\\CSharp\\IntermidateLevelProject\\IntermidateLevelProject\\StudentList.txt";
    static List<Student> students = new List<Student>();

    static void Main(string[] args)
    {
        LoadData();

        while (true)
        {
            Console.WriteLine("\n===== MAIN MENU =====");
            Console.WriteLine("1. Register Student");
            Console.WriteLine("2. Enroll Student Subjects");
            Console.WriteLine("3. Enter Grades");
            Console.WriteLine("4. Show Grades");
            Console.WriteLine("5. Exit");

            Console.Write("Choose: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    RegisterStudent();
                    break;

                case "2":
                    EnrollSubjects();
                    break;

                case "3":
                    EnterGrades();
                    break;

                case "4":
                    ShowGrades();
                    break;

                case "5":
                    SaveData();
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void RegisterStudent()
    {
        Student s = new Student();

        Console.WriteLine("\n--- Register Student ---");

        Console.Write("First Name: ");
        s.FirstName = Console.ReadLine();

        Console.Write("Middle Initial: ");
        s.MiddleInitial = Console.ReadLine();

        Console.Write("Last Name: ");
        s.LastName = Console.ReadLine();

        Console.Write("Birthdate: ");
        s.Birthdate = Console.ReadLine();

        Console.Write("Age: ");
        s.Age = int.Parse(Console.ReadLine());

        Console.Write("Address: ");
        s.Address = Console.ReadLine();

        Console.Write("Contact Number: ");
        s.ContactNumber = Console.ReadLine();

        Console.Write("Course: ");
        s.Course = Console.ReadLine();

        Console.Write("Year: ");
        s.Year = Console.ReadLine();

        students.Add(s);

        SaveData();

        Console.WriteLine("Student registered successfully!");
    }

    static void EnrollSubjects()
    {
        Console.Write("\nEnter Student Last Name: ");
        string lastName = Console.ReadLine();

        Student student = students.Find(s => s.LastName.ToLower() == lastName.ToLower());

        if (student == null)
        {
            Console.WriteLine("Student not registered.");
            return;
        }

        Subject subject = new Subject();

        Console.Write("Subject Name: ");
        subject.SubjectName = Console.ReadLine();

        Console.Write("Subject ID: ");
        subject.SubjectID = Console.ReadLine();

        student.Subjects.Add(subject);

        SaveData();

        Console.WriteLine("Subject enrolled successfully.");
    }

    static void EnterGrades()
    {
        Console.Write("\nEnter Student Last Name: ");
        string lastName = Console.ReadLine();

        Student student = students.Find(s => s.LastName.ToLower() == lastName.ToLower());

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        foreach (var subject in student.Subjects)
        {
            Console.Write($"Enter grade for {subject.SubjectName}: ");
            subject.Grade.Score = int.Parse(Console.ReadLine());
        }

        SaveData();

        Console.WriteLine("Grades saved successfully.");
    }

    static void ShowGrades()
    {
        Console.Write("\nEnter Student Last Name: ");
        string lastName = Console.ReadLine();

        Student student = students.Find(s => s.LastName.ToLower() == lastName.ToLower());

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        Console.WriteLine($"\n{student.LastName}, {student.FirstName} {student.Course}-{student.Year}");
        Console.WriteLine("----------------------------------");

        foreach (var subject in student.Subjects)
        {
            Console.WriteLine($"{subject.SubjectName} -------- {subject.Grade.Score}");
        }
    }

    static void SaveData()
    {
        string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }

    static void LoadData()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            students = JsonSerializer.Deserialize<List<Student>>(json);
        }
    }
}