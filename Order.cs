using System;
using System.Collections.Generic;

namespace CoffeeShop
{
    public class Order
    {
        private const decimal DiscountThreshold = 500m;
        private const decimal DiscountPercentage = 0.10m;

        public int OrderId { get; set; }
        public Customer Customer { get; set; }
        public Barista Barista { get; set; }
        public CoffeeShop Shop { get; set; }
        public DateTime Timestamp { get; set; }
        public decimal TotalPrice { get; set; }
        public List<OrderItem> Items { get; set; }

        public Order(int orderId, Customer customer, Barista barista, CoffeeShop shop)
        {
            OrderId = orderId;
            Customer = customer;
            Barista = barista;
            Shop = shop;
            Timestamp = DateTime.Now;
            Items = new List<OrderItem>();
            TotalPrice = 0;
        }

        public void AddItem(OrderItem item)
        {
            Items.Add(item);
            TotalPrice = CalculateTotalPrice();
        }

       
        public decimal GetSubtotal()
        {
            decimal subtotal = 0;
            foreach (var item in Items)
            {
                subtotal += item.GetSubtotal();
            }
            return subtotal;
        }

        
        public decimal GetDiscount()
        {
            decimal subtotal = GetSubtotal();
            if (subtotal > DiscountThreshold)
            {
                return subtotal * DiscountPercentage;
            }
            return 0;
        }

        public bool HasDiscount()
        {
            return GetSubtotal() > DiscountThreshold;
        }

   
        public decimal CalculateTotalPrice()
        {
            TotalPrice = GetSubtotal() - GetDiscount();
            return TotalPrice;
        }

        public override string ToString()
        {
            string result = $"========================================\n";
            result += $"  Order #{OrderId} - {Shop.Name}\n";
            result += $"  Customer: {Customer.Name} ({Customer.Membership})\n";
            result += $"  Barista:  {Barista.Name}\n";
            result += $"  Date:     {Timestamp:dd/MM/yyyy HH:mm}\n";
            result += $"========================================\n";

            foreach (var item in Items)
            {
                result += $"  {item}\n";
            }

            result += $"----------------------------------------\n";
            result += $"  Subtotal:     {GetSubtotal():F2}€\n";

            if (HasDiscount())
            {
                result += $"  Discount:    -{GetDiscount():F2}€ (10%)\n";
            }

            result += $"  TOTAL:        {TotalPrice:F2}€\n";
            result += $"  Points earned: +{(int)(TotalPrice * (Customer.Membership == MembershipType.GOLD ? 2 : 1))} pts\n";
            result += $"========================================\n";

            return result;
        }
    }
}
