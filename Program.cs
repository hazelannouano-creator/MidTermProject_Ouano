using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SchoolProject
{
    public class Constants
    {
        public const string FilePath = "students.txt";
        public const string StudentPrefix = "STU";
    }

    public class Grade
    {
        public double GradeValue { get; set; }
    }

    public class Subject
    {
        public string? SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public Grade? GradeInfo { get; set; }
    }

    public class Student
    {
        public string? StudentId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleInitial { get; set; }
        public string? LastName { get; set; }
        public DateTime Birthdate { get; set; }
        public int Age { get; set; }
        public string? Address { get; set; }
        public string? ContactNumber { get; set; }
        public string? Course { get; set; }
        public int Year { get; set; }
        public List<Subject> Subjects { get; set; } = new List<Subject>();
    }

    class Program
    {
        static List<Student> studentList = new List<Student>();
        static int studentNumber = 1;

        static void Main()
        {
            LoadData();

            bool programRunning = true;

            while (programRunning)
            {
                Console.Clear();
                ShowMenu();

                string choice = Console.ReadLine() ?? string.Empty;

                if (choice == "1")
                {
                    RegisterStudent();
                }
                else
                {
                    if (choice == "2")
                    {
                        EnrollStudentSubjects();
                    }
                    else
                    {
                        if (choice == "3")
                        {
                            EnterGrades();
                        }
                        else
                        {
                            if (choice == "4")
                            {
                                ShowGradesByStudent();
                            }
                            else
                            {
                                if (choice == "5")
                                {
                                    programRunning = false;
                                }
                            }
                        }
                    }
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine("║        STUDENT MANAGEMENT          ║");
            Console.WriteLine("╠════════════════════════════════════╣");
            Console.WriteLine("║ 1. Register Student                ║");
            Console.WriteLine("║ 2. Enroll Student Subjects         ║");
            Console.WriteLine("║ 3. Enter Grades                    ║");
            Console.WriteLine("║ 4. Show Grades by Student          ║");
            Console.WriteLine("║ 5. Exit                            ║");
            Console.WriteLine("╚════════════════════════════════════╝");
            Console.Write("Choice: ");
        }

        static void RegisterStudent()
        {
            Console.Clear();

            Student student = new Student();

            student.StudentId = Constants.StudentPrefix + "-" + DateTime.Now.Year + "-" + studentNumber.ToString("0000");

            Console.Write("First Name: ");
            student.FirstName = Console.ReadLine() ?? string.Empty;

            Console.Write("Middle Initial: ");
            student.MiddleInitial = Console.ReadLine() ?? string.Empty;

            Console.Write("Last Name: ");
            student.LastName = Console.ReadLine() ?? string.Empty;

            Console.Write("Birthdate (yyyy-mm-dd): ");
            string birthdateInput = Console.ReadLine() ?? string.Empty;

            student.Birthdate = DateTime.Parse(birthdateInput);
            student.Age = CalculateAge(student.Birthdate);

            Console.Write("Address: ");
            student.Address = Console.ReadLine() ?? string.Empty;

            Console.Write("Contact Number: ");
            student.ContactNumber = Console.ReadLine() ?? string.Empty;

            Console.Write("Course: ");
            student.Course = Console.ReadLine() ?? string.Empty;

            Console.Write("Year: ");
            string yearInput = Console.ReadLine() ?? string.Empty;
            student.Year = int.Parse(yearInput);

            student.Subjects = new List<Subject>();

            studentList.Add(student);

            studentNumber = studentNumber + 1;

            SaveData();

            Console.WriteLine("Student registered.");
            Console.ReadKey();
        }

        static void EnrollStudentSubjects()
        {
            Console.Clear();

            Console.Write("Enter Student ID: ");
            string studentIdInput = Console.ReadLine() ?? string.Empty;

            Student? targetStudent = null;

            foreach (Student student in studentList)
            {
                if (student.StudentId == studentIdInput)
                {
                    targetStudent = student;
                }
            }

            if (targetStudent != null)
            {
                Subject subject = new Subject();

                subject.SubjectId = Guid.NewGuid().ToString();

                Console.Write("Subject Name: ");
                subject.SubjectName = Console.ReadLine() ?? string.Empty;

                subject.GradeInfo = new Grade();

                targetStudent.Subjects.Add(subject);

                SaveData();

                Console.WriteLine("Subject enrolled.");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }

            Console.ReadKey();
        }

        static void EnterGrades()
        {
            Console.Clear();

            Console.Write("Enter Student ID: ");
            string studentIdInput = Console.ReadLine() ?? string.Empty;

            Student? targetStudent = null;

            foreach (Student student in studentList)
            {
                if (student.StudentId == studentIdInput)
                {
                    targetStudent = student;
                }
            }

            if (targetStudent != null)
            {
                foreach (Subject subject in targetStudent.Subjects)
                {
                    Console.Write("Grade for " + subject.SubjectName + ": ");

                    string gradeInput = Console.ReadLine() ?? string.Empty;

                    subject.GradeInfo!.GradeValue = double.Parse(gradeInput);
                }

                SaveData();

                Console.WriteLine("Grades saved.");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }

            Console.ReadKey();
        }

        static void ShowGradesByStudent()
        {
            Console.Clear();

            Console.Write("Enter Student ID: ");
            string studentIdInput = Console.ReadLine() ?? string.Empty;

            foreach (Student student in studentList)
            {
                if (student.StudentId == studentIdInput)
                {
                    Console.WriteLine("╔════════════════════════════════════╗");
                    Console.WriteLine("Student: " + student.FirstName + " " + student.LastName);
                    Console.WriteLine("Course: " + student.Course);
                    Console.WriteLine("Year: " + student.Year);
                    Console.WriteLine("╠════════════════════════════════════╣");

                    foreach (Subject subject in student.Subjects)
                    {
                        Console.WriteLine(subject.SubjectName + " : " + subject.GradeInfo!.GradeValue);
                    }

                    Console.WriteLine("╚════════════════════════════════════╝");
                }
            }

            Console.ReadKey();
        }

        static int CalculateAge(DateTime birthdate)
        {
            DateTime today = DateTime.Today;

            int age = today.Year - birthdate.Year;

            if (today.Month < birthdate.Month)
            {
                age = age - 1;
            }
            else
            {
                if (today.Month == birthdate.Month)
                {
                    if (today.Day < birthdate.Day)
                    {
                        age = age - 1;
                    }
                }
            }

            return age;
        }

        static void SaveData()
        {
            if (File.Exists(Constants.FilePath))
            {
                string json = JsonSerializer.Serialize(studentList);
                File.WriteAllText(Constants.FilePath, json);
            }
        }

        static void LoadData()
        {
            if (File.Exists(Constants.FilePath))
            {
                FileInfo fileInfo = new FileInfo(Constants.FilePath);

                if (fileInfo.Length > 0)
                {
                    string json = File.ReadAllText(Constants.FilePath);

                    List<Student>? loadedStudents =
                        JsonSerializer.Deserialize<List<Student>>(json);

                    if (loadedStudents != null)
                    {
                        studentList = loadedStudents;
                    }
                }
            }
        }
    }
}