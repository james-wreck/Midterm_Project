using System;
using SinglyLibrary;

namespace SinglyLibrary.Operation
{
    internal class DeleteStudent
    {
        public void Execute(ref Node head, int choice, int id = 0)
        {
            if (head == null)
            {
                Console.WriteLine(" Error: The list is empty.");
                return;
            }

            if (choice == 1)
            {
                Console.WriteLine($" Deleted: {head.Name} (ID: {head.StudentID})");
                head = head.Next;
            }
            else if (choice == 2)
            {
                if (head.Next == null)
                {
                    Console.WriteLine($" Deleted: {head.Name} (ID: {head.StudentID})");
                    head = null;
                    return;
                }

                Node temp = head;
                while (temp.Next.Next != null)
                    temp = temp.Next;

                Console.WriteLine($" Deleted: {temp.Next.Name} (ID: {temp.Next.StudentID})");
                temp.Next = null;
            }
            else if (choice == 3)
            {
                if (head.StudentID == id)
                {
                    Console.WriteLine($" Deleted: {head.Name} (ID: {head.StudentID})");
                    head = head.Next;
                    return;
                }

                Node t = head;
                while (t.Next != null && t.Next.StudentID != id)
                    t = t.Next;

                if (t.Next == null)
                {
                    Console.WriteLine($" Error: Student ID {id} not found.");
                }
                else
                {
                    Console.WriteLine($" Deleted: {t.Next.Name} (ID: {t.Next.StudentID})");
                    t.Next = t.Next.Next;
                }
            }
            else
            {
                Console.WriteLine(" Invalid delete choice.");
            }
        }
    }
}