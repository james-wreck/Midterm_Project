using System;
using SinglyLibrary;

namespace SinglyLibrary.Operation
{
    internal class SearchStudent
    {
        public Node Execute(Node head, int id)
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