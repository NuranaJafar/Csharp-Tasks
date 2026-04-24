using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Task6
{
    internal class TaskManager
    {

        private List<TaskItem> tasks = new List<TaskItem>();
        private int nextId = 1;

        public void AddTask(string title, string description)
        {
            TaskItem newTask = new TaskItem(nextId++, title, description);
            tasks.Add(newTask);
            Console.WriteLine("Task uğurla elave edildi.");
        }

        public void ShowAllTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("Siyahı boşdur.");
                return;
            }
            foreach (var task in tasks)
            {
                task.ShowInfo();
            }
        }

        public TaskItem FindTaskById(int id)
        {
            return tasks.FirstOrDefault(t => t.Id == id);
        }

        public void ChangeStatus(int id, TaskStatus newStatus)
        {
            var task = FindTaskById(id);
            if (task != null)
            {
                TaskStatus statusToSet = newStatus;
                task.Status = (TaskItem.TaskStatus)statusToSet;
                Console.WriteLine("Status yenilendi.");
            }
            else
            {
                Console.WriteLine("Tapılmadı.");
            }
        }
    }
}

