using System;

namespace PaymentSystem
{
    public class Order
    {
        public string CustomerName { get; set; }
        public decimal Amount { get; set; }
    }

    public class OrderService
    {
        public void Checkout(Order order, string paymentType)
        {
            if (paymentType == "cash")
            {
                Console.WriteLine($"Paid cash for customer {order.CustomerName} with amount {order.Amount} SAR.");
            }
            else if (paymentType == "card")
            {
                Console.WriteLine($"Paid by card for customer {order.CustomerName} with amount {order.Amount} SAR.");
            }
            else if (paymentType == "applepay")
            {
                Console.WriteLine($"Paid via Apple Pay for customer {order.CustomerName} with amount {order.Amount} SAR.");
            }
            else if (paymentType == "stcpay")
            {
                Console.WriteLine($"Paid via STC Pay for customer {order.CustomerName} with amount {order.Amount} SAR.");
            }
            else
            {
                Console.WriteLine("Unknown payment type!");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            OrderService service = new OrderService();

            Order order1 = new Order { CustomerName = "Ahmad", Amount = 150 };
            service.Checkout(order1, "cash");

            Order order2 = new Order { CustomerName = "Sara", Amount = 320 };
            service.Checkout(order2, "card");

            Order order3 = new Order { CustomerName = "Mohammad", Amount = 75 };
            service.Checkout(order3, "applepay");

            Order order4 = new Order { CustomerName = "Noura", Amount = 500 };
            service.Checkout(order4, "stcpay");
        }
    }
}