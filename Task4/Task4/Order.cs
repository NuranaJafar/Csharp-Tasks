using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    public enum OrderState
    {
        Waiting,
        Cooking,
        Ready,
        Served,
        Cancelled
    }

    public class Order
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public string FoodName { get; set; }
        public double Price { get; set; }
        public OrderState State { get; set; }

        public Order(int id, string customer, string food, double price)
        {
            OrderId = id;
            CustomerName = customer;
            FoodName = food;
            Price = price;
            State = OrderState.Waiting;
        }

        public void UpdateState(OrderState newState)
        {
            State = newState;
        }

        public void ShowOrder()
        {
            string message = "";

            if (State == OrderState.Waiting)
            {
                message = "Sifariş gözleyir";
            }
            else if (State == OrderState.Cooking)
            {
                message = "Sifariş hazırlanır";
            }
            else if (State == OrderState.Ready)
            {
                message = "Sifariş hazırdır";
            }
            else if (State == OrderState.Served)
            {
                message = "Sifariş verildi";
            }
            else if (State == OrderState.Cancelled)
            {
                message = "Sifariş leğv edildi";
            }
            else
            {
                message = "Status tapılmadı";
            }


            Console.WriteLine($"Custormer: {CustomerName}");
            Console.WriteLine($"Yemek:   {FoodName}");
            Console.WriteLine($"Qiymet:  {Price} AZN");
            Console.WriteLine($"Status:  {message}");

        }
    }

}