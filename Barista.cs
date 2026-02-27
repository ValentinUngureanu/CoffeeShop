using System;
using System.Collections.Generic;
namespace CoffeeShop
{


    public class Barista
    {
        public int BaristaId { get; set; }
        public string Name { get; set; }

        public Barista(int baristaId, string name)
        {
            BaristaId = baristaId;
            Name = name;
        }

        public void PrepareOrder(Order order)
        {
            Console.WriteLine($"Barista {Name} is preparing Order #{order.OrderId}...");
        }

        public override string ToString()
        {
            return $"Barista #{BaristaId}: {Name}";
        }
    }
}