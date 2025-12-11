using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace TodoApp
{
    public class TaskManager
    {
        private const string FilePath = "tasks.json";
        public List<TaskItem> Tasks { get; private set; } = new List<TaskItem>();

        public void Load()
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                Tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new();
            }
        }

        public void Save()
        {
            string json = JsonSerializer.Serialize(Tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }

        public void AddTask(TaskItem task) => Tasks.Add(task);

        public void RemoveTask(int index) => Tasks.RemoveAt(index);

        public void MarkDone(int index) => Tasks[index].IsDone = true;

        public void EditTask(int index, string title, DateTime dueDate, string project)
        {
            Tasks[index].Title = title;
            Tasks[index].DueDate = dueDate;
            Tasks[index].Project = project;
        }

        public IEnumerable<TaskItem> SortByDate() => Tasks.OrderBy(t => t.DueDate);

        public IEnumerable<TaskItem> SortByProject() => Tasks.OrderBy(t => t.Project);
    }
}
