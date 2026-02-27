using System;
using System.Collections.Generic;
namespace CoffeeShop
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public MembershipType Membership { get; set; }
        public int LoyaltyPoints { get; set; }
        public List<Order> Orders { get; set; }

        public Customer(int customerId, string name, string email, MembershipType membership = MembershipType.REGULAR)
        {
            CustomerId = customerId;
            Name = name;
            Email = email;
            Membership = membership;
            LoyaltyPoints = 0;
            Orders = new List<Order>();
        }

        public void EarnPoints(decimal amountSpent)
        {
            int pointsPerEuro = Membership == MembershipType.GOLD ? 2 : 1;
            int earned = (int)(amountSpent * pointsPerEuro);
            LoyaltyPoints += earned;
        }

        public bool RedeemPoints(int points)
        {
            if (points <= LoyaltyPoints)
            {
                LoyaltyPoints -= points;
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            return $"Customer #{CustomerId}: {Name} ({Membership}) - {LoyaltyPoints} points";
        }
    }
}