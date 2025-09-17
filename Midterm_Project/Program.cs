using SinglyLibrary;
using System;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        StudentList list = new StudentList();
        int choice = 0;

        do
        {
            Console.Clear();
            Console.WriteLine("===== Student Management System =====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Delete Student");
            Console.WriteLine("3. Search Student");
            Console.WriteLine("4. Update Student");
            Console.WriteLine("5. Display Students");
            Console.WriteLine("6. Exit");
            Console.Write("Enter choice: ");

            int.TryParse(Console.ReadLine(), out choice);

            if (choice == 1)
            {
                Console.Clear();
                int id, age, year, insertChoice, index = 0;
                double gpa;
                string name, course;

                Console.Write("Enter ID: ");
                while (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
                    Console.Write(" Invalid. Enter positive ID: ");

                Console.Write("Enter Name: ");
                name = Console.ReadLine()!;
                while (string.IsNullOrWhiteSpace(name))
                {
                    Console.Clear();
                    Console.Write(" Name cannot be empty. Enter Name: ");
                    name = Console.ReadLine()!;
                }

                Console.Write("Enter Age: ");
                while (!int.TryParse(Console.ReadLine(), out age) || age < 16 || age > 100)
                    Console.Write(" Invalid. Enter Age (16–100): ");

                Console.Write("Enter Course: ");
                course = Console.ReadLine()!;
                while (string.IsNullOrWhiteSpace(course))
                {
                    Console.Write(" Course cannot be empty. Enter Course: ");
                    course = Console.ReadLine()!;
                }

                Console.Write("Enter Year Level (1–4): ");
                while (!int.TryParse(Console.ReadLine(), out year) || year < 1 || year > 4)
                    Console.Write(" Invalid. Enter Year Level (1–4): ");

                Console.Write("Enter GPA (0.0–5.0): ");
                while (!double.TryParse(Console.ReadLine(), out gpa) || gpa < 0 || gpa > 5.0)
                    Console.Write(" Invalid. Enter GPA (0.0–5.0): ");

                Console.Write("Insert at (1.Beginning 2.End 3.Index): ");
                while (!int.TryParse(Console.ReadLine(), out insertChoice) || insertChoice < 1 || insertChoice > 3)
                    Console.Write(" Invalid choice. Enter 1, 2, or 3: ");

                if (insertChoice == 3)
                {
                    Console.Write("Enter index: ");
                    while (!int.TryParse(Console.ReadLine(), out index) || index < 0)
                        Console.Write(" Invalid. Enter index >= 0: ");
                }

                list.AddStudent(id, name, age, course, year, gpa, insertChoice, index);
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
            else if (choice == 2)
            {
                Console.Clear();
                int delChoice, delId = 0;

                Console.Write("Delete (1.Beginning 2.End 3.By ID): ");
                while (!int.TryParse(Console.ReadLine(), out delChoice) || delChoice < 1 || delChoice > 3)
                    Console.Write(" Invalid choice. Enter 1, 2, or 3: ");

                if (delChoice == 3)
                {
                    Console.Write("Enter ID to delete: ");
                    while (!int.TryParse(Console.ReadLine(), out delId) || delId <= 0)
                        Console.Write(" Invalid. Enter positive ID: ");
                }

                list.DeleteStudent(delChoice, delId);
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
            else if (choice == 3)
            {
                Console.Clear();
                int searchId;

                Console.Write("Enter ID to search: ");
                while (!int.TryParse(Console.ReadLine(), out searchId) || searchId <= 0)
                    Console.Write(" Invalid. Enter positive ID: ");

                Node found = list.SearchStudent(searchId);
                if (found != null)
                {
                    Console.WriteLine("\n Student Found:");
                    Console.WriteLine($"ID: {found.StudentID}");
                    Console.WriteLine($"Name: {found.Name}");
                    Console.WriteLine($"Age: {found.Age}");
                    Console.WriteLine($"Course: {found.Course}");
                    Console.WriteLine($"Year: {found.YearLevel}");
                    Console.WriteLine($"GPA: {found.GPA:F2}");
                }
                else
                {
                    Console.WriteLine($" Student ID {searchId} not found.");
                }
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
            else if (choice == 4)
            {
                Console.Clear();
                int updId, newAge, newYear;
                double newGpa;
                string newName, newCourse;

                Console.Write("Enter ID to update: ");
                while (!int.TryParse(Console.ReadLine(), out updId) || updId <= 0)
                    Console.Write(" Invalid. Enter positive ID: ");

                Console.Write("Enter new Name: ");
                newName = Console.ReadLine()!;
                while (string.IsNullOrWhiteSpace(newName))
                {
                    Console.Write(" Name cannot be empty. Enter new Name: ");
                    newName = Console.ReadLine()!;
                }

                Console.Write("Enter new Age: ");
                while (!int.TryParse(Console.ReadLine(), out newAge) || newAge < 16 || newAge > 100)
                    Console.Write(" Invalid. Enter Age (16–100): ");

                Console.Write("Enter new Course: ");
                newCourse = Console.ReadLine()!;
                while (string.IsNullOrWhiteSpace(newCourse))
                {
                    Console.Write(" Course cannot be empty. Enter new Course: ");
                    newCourse = Console.ReadLine()!;
                }

                Console.Write("Enter new Year Level (1–4): ");
                while (!int.TryParse(Console.ReadLine(), out newYear) || newYear < 1 || newYear > 4)
                    Console.Write(" Invalid. Enter Year Level (1–4): ");

                Console.Write("Enter new GPA (0.0–5.0): ");
                while (!double.TryParse(Console.ReadLine(), out newGpa) || newGpa < 0 || newGpa > 5.0)
                    Console.Write(" Invalid. Enter GPA (0.0–5.0): ");

                list.UpdateStudent(updId, newName, newAge, newCourse, newYear, newGpa);
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
            else if (choice == 5)
            {
                Console.Clear();
                list.DisplayStudents();
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
            else if (choice == 6)
            {
                Console.WriteLine(" Exiting program...");
            }

        } while (choice != 6);
    }
}