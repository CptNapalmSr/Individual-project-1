using System;

namespace TodoApp
{
    public class TaskItem
    {
        public string Title { get; set; }
        public DateTime DueDate { get; set; }
        public string Project { get; set; }
        public bool IsDone { get; set; }

        public override string ToString()
        {
            return $"{(IsDone ? "[X]" : "[ ]")} {Title} | Due: {DueDate:yyyy-MM-dd} | Project: {Project}";
        }
    }
}

