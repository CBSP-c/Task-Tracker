using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Tracker
{
    internal class Task
    {
        public String description;
        public TaskStatus status = TaskStatus.todo;
        public DateTime createdAt;
        public DateTime updatedAt;

        public Task(String description)
        {
            this.description = description;
            this.createdAt = DateTime.Now;
            this.updatedAt = DateTime.Now;
        }
    }
}
