using System;
using System.Threading.Tasks;

namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
                TaskManager manager = new TaskManager();
                bool continueRunning = true;

                while (continueRunning)
                {
                    Console.WriteLine(" TASK MENYU");
                    Console.WriteLine("1. Task elave et");
                    Console.WriteLine("2. Taskları göster");
                    Console.WriteLine("3. Status deyiş");
                    Console.WriteLine("4. Çıxış");
                    Console.Write("Seçiminiz: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Console.Write("Başlıq: ");
                            string title = Console.ReadLine();
                            Console.Write("Açıqlama: ");
                            string desc = Console.ReadLine();
                            manager.AddTask(title, desc);
                            break;

                        case "2":
                            manager.ShowAllTasks();
                            break;

                        case "3":
                            Console.Write("Deyişmek istediyiniz Task ID: ");
                            if (int.TryParse(Console.ReadLine(), out int id))
                            {
                                Console.WriteLine("Yeni status seçin: 1.Pending, 2.InProgress, 3.Completed");
                                if (int.TryParse(Console.ReadLine(), out int statusId) && Enum.IsDefined(typeof(TaskStatus), statusId))
                                {
                                    manager.ChangeStatus(id, (TaskStatus)statusId);
                                }
                                else { Console.WriteLine("Yanlış status seçimi!"); }
                            }
                            break;

                        case "4":
                            continueRunning = false;
                            break;

                        default:
                            Console.WriteLine("Yanlış seçim!");
                            break;
                    }
                }
            }
        }

    }