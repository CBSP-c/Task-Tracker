using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Tracker
{
    internal class List
    {
        public Node first;

        public int licznik = 0;

        private Node GetNodeAt(int index)
        {
            Node temp = first;
            for (int i = 0; i < index - 1; i++)
            {
                if (temp.next != null)
                    temp = temp.next;
                else
                    break;
            }
            return temp;
        }

        public void Add(Task task)
        {
            Node nowy = new Node(task);
            if (first == null)
            {
                first = nowy;
            }
            else
            {
                Node temp = first;
                while (temp.next != null)
                {
                    temp = temp.next;
                }
                nowy.previous = temp;
                temp.next = nowy;
            }
            licznik++;
        }

        public void Remove()
        {
            if (first == null) return;

            if (first.next == null)
            {
                first = null;
                licznik--;
                return;
            }

            Node temp = first;
            while (temp.next != null)
            {
                temp = temp.next;
            }

            temp.previous.next = null;
            licznik--;
        }

        public void AddIndex(int index, Task task)
        {
            Node nowy = new Node(task);
            if (first == null)
            {
                first = nowy;
            }
            else
            {
                Node temp = GetNodeAt(index);
                nowy.next = temp.next;
                if (temp.next != null)
                {
                    temp.next.previous = nowy;
                }
                temp.next = nowy;
                nowy.previous = temp;
            }
            licznik++;
        }

        public void RemoveIndex(int index)
        {
            Node temp = first;
            if (first == null)
            {
                return;
            }
            else if (temp.next == null)
            {
                first = null;
                licznik--;
                return;
            }

            temp = GetNodeAt(index);

            if (temp.next == null)
            {
                temp.previous.next = temp.next;
                temp.previous = null;
            }
            else
            {
                if (temp.previous == null)
                {
                    first = temp.next;
                    first.previous = null;
                }
                else
                {
                    temp.previous.next = temp.next;
                    temp.next.previous = temp.previous;
                }
            }
            licznik--;
        }

        public void Show()
        {
            Node temp = first;
            int i = 1;

            if (first == null)
            {
                Console.WriteLine("Lista jest pusta");
                return;
            }

            while (temp != null)
            {
                Console.WriteLine($"{i}. {temp.task.description} [{temp.task.status}]");
                i++;
                temp = temp.next;
            }
        }

        public void ChangeStatus(int index, TaskStatus status)
        {
            if (first == null) { Console.WriteLine("Lista jest pusta"); return; }
            Node temp = GetNodeAt(index);
            temp.task.status = status;
            temp.task.updatedAt = DateTime.Now;
        }

        public void ChangeName(int index, string description)
        {
            if (first == null) { Console.WriteLine("Lista jest pusta"); return; }
            Node temp = GetNodeAt(index);
            temp.task.description = description;
            temp.task.updatedAt = DateTime.Now;
        }

        public void ShowDetails(int index)
        {
            if (first == null) { Console.WriteLine("Lista jest pusta"); return; }
            Node temp = GetNodeAt(index);
            Console.WriteLine($"Index: {index}");
            Console.WriteLine($"Opis: {temp.task.description}");
            Console.WriteLine($"Status: {temp.task.status}");
            Console.WriteLine($"Data utworzenia: {temp.task.createdAt}");
            Console.WriteLine($"Data zmodyfikowania: {temp.task.updatedAt}");
        }

        public void Clear()
        {
            Node temp = first;
            while (temp != null)
            {
                Node nastepny = temp.next;

                temp.next = null;
                temp.previous = null;

                temp = nastepny;
            }
            first = null;
            licznik = 0;
        }
    }
}
