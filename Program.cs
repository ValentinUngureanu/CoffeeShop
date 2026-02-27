using System;
using System.Text;
namespace CoffeeShop
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
           
            CoffeeShop shop = new CoffeeShop(1, "Sarah's Coffee", "Strada Victoriei 10, Bucuresti");

            
            Barista barista1 = new Barista(1, "Alex");
            Barista barista2 = new Barista(2, "Elena");
            shop.AddBarista(barista1);
            shop.AddBarista(barista2);

          
            Extra extraShot = new Extra(1, "Extra Shot Espresso", 0.80m);
            Extra vanillaSyrup = new Extra(2, "Vanilla Syrup", 0.50m);
            Extra caramelSyrup = new Extra(3, "Caramel Syrup", 0.50m);
            Extra whippedCream = new Extra(4, "Whipped Cream", 0.60m);

      
            Customer customer1 = new Customer(1, "Maria Popescu", "maria@email.com", MembershipType.REGULAR);
            Customer customer2 = new Customer(2, "Ion Vasilescu", "ion@email.com", MembershipType.GOLD);

          
            Beverage latte1 = new Beverage(1, BeverageType.LATTE, Size.LARGE, 4.50m);
            latte1.AddExtra(vanillaSyrup);
            latte1.AddExtra(whippedCream);

            Beverage espresso1 = new Beverage(2, BeverageType.ESPRESSO, Size.SMALL, 2.50m);
            espresso1.AddExtra(extraShot);

            Order order1 = new Order(1, customer1, barista1, shop);
            order1.AddItem(new OrderItem(1, latte1, 2));
            order1.AddItem(new OrderItem(2, espresso1, 1));

            barista1.PrepareOrder(order1);
            shop.PlaceOrder(order1);

            Console.WriteLine(order1);
            Console.WriteLine(customer1);
            Console.WriteLine();

           
            Beverage cappuccino1 = new Beverage(3, BeverageType.CAPPUCCINO, Size.LARGE, 5.00m);
            cappuccino1.AddExtra(caramelSyrup);

            Order order2 = new Order(2, customer2, barista2, shop);
            order2.AddItem(new OrderItem(3, cappuccino1, 100));

            barista2.PrepareOrder(order2);
            shop.PlaceOrder(order2);

            Console.WriteLine(order2);
            Console.WriteLine(customer2);
            Console.WriteLine();

           
            Console.WriteLine(shop);
            Console.WriteLine("===== 2.2 - Final Price Calculation =====");
            Console.WriteLine($"Order #1 Subtotal: {order1.GetSubtotal():F2}€");
            Console.WriteLine($"Order #1 Discount: {order1.GetDiscount():F2}€");
            Console.WriteLine($"Order #1 Total:    {order1.CalculateTotalPrice():F2}€");
            Console.WriteLine();
            Console.WriteLine($"Order #2 Subtotal: {order2.GetSubtotal():F2}€");
            Console.WriteLine($"Order #2 Discount: {order2.GetDiscount():F2}€");
            Console.WriteLine($"Order #2 Total:    {order2.CalculateTotalPrice():F2}€");
            Console.WriteLine();

            
            Console.WriteLine("===== 2.3 - Top Spending Customer =====");
            Console.WriteLine($"Top customer: {shop.GetTopSpendingCustomerDetails()}");
            Console.WriteLine();

            
            Console.WriteLine(shop.GetPopularProductsReport());
        }
    }
}