using System;
using System.Collections.Generic;
namespace CoffeeShop
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public Beverage Beverage { get; set; }
        public int Quantity { get; set; }
        public decimal ItemPrice { get; set; }

        public OrderItem(int orderItemId, Beverage beverage, int quantity = 1)
        {
            OrderItemId = orderItemId;
            Beverage = beverage;
            Quantity = quantity;
            ItemPrice = beverage.CalculatePrice();
        }

       
        public decimal GetSubtotal()
        {
            return ItemPrice * Quantity;
        }

        public override string ToString()
        {
            return $"{Beverage.Type} ({Beverage.Size}) x{Quantity} @ {ItemPrice:F2}€ = {GetSubtotal():F2}€";
        }
    }
}