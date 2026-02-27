using System;
using System.Collections.Generic;
namespace CoffeeShop
{
    public class Beverage
    {
        public int BeverageId { get; set; }
        public BeverageType Type { get; set; }
        public Size Size { get; set; }
        public decimal BasePrice { get; set; }
        public List<Extra> Extras { get; set; }

        public Beverage(int beverageId, BeverageType type, Size size, decimal basePrice)
        {
            BeverageId = beverageId;
            Type = type;
            Size = size;
            BasePrice = basePrice;
            Extras = new List<Extra>();
        }

        public void AddExtra(Extra extra)
        {
            Extras.Add(extra);
        }

        public void RemoveExtra(Extra extra)
        {
            Extras.Remove(extra);
        }

        
        public decimal CalculatePrice()
        {
            decimal total = BasePrice;
            foreach (var extra in Extras)
            {
                total += extra.Cost;
            }
            return total;
        }

        public override string ToString()
        {
            string result = $"{Type} ({Size}) - Base: {BasePrice:C}";
            foreach (var extra in Extras)
            {
                result += $"\n    {extra}";
            }
            result += $"\n    Item Total: {CalculatePrice():C}";
            return result;
        }
    }
}