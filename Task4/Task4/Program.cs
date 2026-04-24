using System;
using System.Security.Cryptography.X509Certificates;

namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
                
                Order myOrder = new Order(1, "Nurana", "Pizza Margherita", 15.50);

                
                myOrder.ShowOrder();
                myOrder.UpdateState(OrderState.Cooking);
                myOrder.ShowOrder();
                myOrder.UpdateState(OrderState.Ready);
                myOrder.ShowOrder();
            }
        }

    }


