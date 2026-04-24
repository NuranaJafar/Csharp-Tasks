using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6
{
    internal class TaskItem
    {
        public enum TaskStatus
        {
            Pending = 1,
            InProgress,
            Completed
        }
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public TaskStatus Status { get; set; }

            public TaskItem(int id, string title, string description)
            {
                Id = id;
                Title = title;
                Description = description;
                Status = TaskStatus.Pending; 
            }

            public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Status: {Status}");
        }
    }
}
