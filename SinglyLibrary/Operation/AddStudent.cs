using System;
using SinglyLibrary;

namespace SinglyLibrary.Operation
{
    internal class AddStudent
    {
        public void Execute(ref Node head, int id, string name, int age, string course, int yearLevel, double gpa, int choice, int index = 0)
        {
            if (SearchForDuplicate(head, id) != null)
            {
                Console.WriteLine($" Error: Student ID {id} already exists.");
                return;
            }

            if (yearLevel < 1 || yearLevel > 4)
            {
                Console.WriteLine(" Error: Year Level must be between 1 and 4.");
                return;
            }

            if (gpa < 0 || gpa > 5.0)
            {
                Console.WriteLine(" Error: GPA must be between 0.0 and 5.0.");
                return;
            }

            Node newNode = new Node(id, name, age, course, yearLevel, gpa);

            if (head == null)
            {
                head = newNode;
                Console.WriteLine($" Student {name} added as the first record.");
                return;
            }

            if (choice == 1)
            {
                newNode.Next = head;
                head = newNode;
            }
            else if (choice == 2)
            {
                Node temp = head;
                while (temp.Next != null)
                    temp = temp.Next;
                temp.Next = newNode;
            }
            else if (choice == 3)
            {
                if (index < 1)
                {
                    Console.WriteLine(" Invalid index!");
                    return;
                }

                Node t = head;
                for (int i = 0; i < index - 1 && t != null; i++)
                    t = t.Next;

                if (t == null)
                {
                    Console.WriteLine(" Index out of range!");
                    return;
                }

                newNode.Next = t.Next;
                t.Next = newNode;
            }
            else
            {
                Console.WriteLine(" Invalid choice. Student not added.");
                return;
            }

            Console.WriteLine($" Student {name} (ID: {id}) added successfully.");
        }

        private Node SearchForDuplicate(Node head, int id)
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