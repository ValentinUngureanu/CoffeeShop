using System;
using System.Collections.Generic;
namespace CoffeeShop
{
    public class Extra
    {
        public int ExtraId { get; set; }
        public string Name { get; set; }
        public decimal Cost { get; set; }

        public Extra(int extraId, string name, decimal cost)
        {
            ExtraId = extraId;
            Name = name;
            Cost = cost;
        }

        public override string ToString()
        {
            return $"+ {Name} ({Cost:F2}€)";
        }
    }
}