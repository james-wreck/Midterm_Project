using System;
using SinglyLibrary;

namespace SinglyLibrary.Operation
{
    internal class DisplayStudent
    {
        public void Execute(Node head)
        {
            if (head == null)
            {
                Console.WriteLine(" No students in the list.");
                return;
            }

            Node current = head;
            while (current != null)
            {
                Console.WriteLine("\n-------------------------------");
                Console.WriteLine($"ID: {current.StudentID}");
                Console.WriteLine($"Name: {current.Name}");
                Console.WriteLine($"Age: {current.Age}");
                Console.WriteLine($"Course: {current.Course}");
                Console.WriteLine($"Year Level: {current.YearLevel}");
                Console.WriteLine($"GPA: {current.GPA:F2}");
                Console.WriteLine("-------------------------------");
                Console.WriteLine("Press Enter for next...");
                Console.ReadLine();

                current = current.Next;
            }
        }
    }
}