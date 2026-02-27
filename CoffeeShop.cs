using System;
using System.Collections.Generic;

namespace CoffeeShop
{
    public class CoffeeShop
    {
        public int ShopId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public List<Barista> Baristas { get; set; }
        public List<Order> Orders { get; set; }

        public CoffeeShop(int shopId, string name, string address)
        {
            ShopId = shopId;
            Name = name;
            Address = address;
            Baristas = new List<Barista>();
            Orders = new List<Order>();
        }

        public void AddBarista(Barista barista)
        {
            Baristas.Add(barista);
        }

        public void RemoveBarista(Barista barista)
        {
            Baristas.Remove(barista);
        }

        public void PlaceOrder(Order order)
        {
            Orders.Add(order);
            order.Customer.EarnPoints(order.TotalPrice);
        }

        public List<Order> GetOrders()
        {
            return Orders;
        }

     
        public string GetTopSpendingCustomer()
        {
            Dictionary<int, decimal> customerSpending = new Dictionary<int, decimal>();
            Dictionary<int, string> customerNames = new Dictionary<int, string>();

            foreach (var order in Orders)
            {
                int id = order.Customer.CustomerId;

                if (!customerSpending.ContainsKey(id))
                {
                    customerSpending[id] = 0;
                    customerNames[id] = order.Customer.Name;
                }

                customerSpending[id] += order.TotalPrice;
            }

         
            string topCustomerName = "No orders found";
            decimal maxSpent = 0;

            foreach (var entry in customerSpending)
            {
                if (entry.Value > maxSpent)
                {
                    maxSpent = entry.Value;
                    topCustomerName = customerNames[entry.Key];
                }
            }

            return topCustomerName;
        }

       
        public string GetTopSpendingCustomerDetails()
        {
            Dictionary<int, decimal> customerSpending = new Dictionary<int, decimal>();
            Dictionary<int, string> customerNames = new Dictionary<int, string>();

            foreach (var order in Orders)
            {
                int id = order.Customer.CustomerId;

                if (!customerSpending.ContainsKey(id))
                {
                    customerSpending[id] = 0;
                    customerNames[id] = order.Customer.Name;
                }

                customerSpending[id] += order.TotalPrice;
            }

            string topCustomerName = "No orders found";
            decimal maxSpent = 0;

            foreach (var entry in customerSpending)
            {
                if (entry.Value > maxSpent)
                {
                    maxSpent = entry.Value;
                    topCustomerName = customerNames[entry.Key];
                }
            }

            return $"{topCustomerName} - Total spent: {maxSpent:F2}€";
        }
        public Dictionary<string, int> GetPopularProducts()
        {
            Dictionary<string, int> productQuantities = new Dictionary<string, int>();

            foreach (var order in Orders)
            {
                foreach (var item in order.Items)
                {
                    
                    string productName = $"{item.Beverage.Type} ({item.Beverage.Size})";

                    if (!productQuantities.ContainsKey(productName))
                    {
                        productQuantities[productName] = 0;
                    }

                    productQuantities[productName] += item.Quantity;
                }
            }

            return productQuantities;
        }

       
        public string GetPopularProductsReport()
        {
            Dictionary<string, int> products = GetPopularProducts();

            
            List<KeyValuePair<string, int>> sortedProducts = new List<KeyValuePair<string, int>>(products);
            sortedProducts.Sort((a, b) => b.Value.CompareTo(a.Value));

            string report = "===== Popular Products =====\n";
            int rank = 1;

            foreach (var product in sortedProducts)
            {
                report += $"  #{rank}. {product.Key} - {product.Value} sold\n";
                rank++;
            }

            report += "============================\n";
            return report;
        }

        public override string ToString()
        {
            return $"CoffeeShop #{ShopId}: {Name} - {Address} ({Baristas.Count} baristas, {Orders.Count} orders)";
        }
    }
}