using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Tracker
{
    internal class Node
    {
        public Task task;

        public Node next;

        public Node previous;

        public Node(Task task)
        {
            this.task = task;
        }

    }
}
