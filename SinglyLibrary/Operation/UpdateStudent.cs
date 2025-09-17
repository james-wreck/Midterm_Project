using System;
using SinglyLibrary;

namespace SinglyLibrary.Operation
{
    internal class UpdateStudent
    {
        public void Execute(Node head, int id, string newName, int newAge, string newCourse, int newYearLevel, double newGpa)
        {
            Node student = SearchStudent(head, id);
            if (student == null)
            {
                Console.WriteLine($" Error: Student ID {id} not found.");
                return;
            }

            if (newYearLevel < 1 || newYearLevel > 4)
            {
                Console.WriteLine(" Error: Year Level must be between 1 and 4.");
                return;
            }

            if (newGpa < 0 || newGpa > 5.0)
            {
                Console.WriteLine(" Error: GPA must be between 0.0 and 5.0.");
                return;
            }

            student.Name = newName;
            student.Age = newAge;
            student.Course = newCourse;
            student.YearLevel = newYearLevel;
            student.GPA = newGpa;

            Console.WriteLine($" Student ID {id} updated successfully.");
        }

        private Node SearchStudent(Node head, int id)
        {
            Node temp = head;
            while (temp != null)
            {
                if (temp.StudentID == id)
                    return temp;
                temp = temp.Next;
            }
            return null;
        }
    }
}