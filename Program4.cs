using System;
using System.Collections.Generic;
using System.Linq;

internal class Program
{
    private const int MinimumBags = 1;
    private const int MaximumBags = 300;
    private const int BasicTierLimit = 7;
    private const int StandardTierLimit = 15;
    private const double BasicBagRate = 36.00;
    private const double StandardBagRate = 34.50;
    private const double PremiumBagRate = 34.70;
    private const double WholesaleDiscountRate = 0.50;

    private class Order
    {
        public string BuyerName { get; }
        public int BagQuantity { get; }
        public bool WholesaleBuyer { get; }
        public double Subtotal { get; }
        public double DiscountValue { get; }
        public double FinalAmount => Subtotal - DiscountValue;

        public Order(string buyerName, int bagQuantity, bool wholesaleBuyer,
            double subtotal, double discountValue)
        {
            BuyerName = buyerName;
            BagQuantity = bagQuantity;
            WholesaleBuyer = wholesaleBuyer;
            Subtotal = subtotal;
            DiscountValue = discountValue;
        }
    }

    private static void Main()
    {
        List<Order> orderRecords = new List<Order>();

        do
        {
            Console.Write("Enter Customer Name: ");
            var buyerName = Console.ReadLine();
            while (buyerName != null && string.IsNullOrWhiteSpace(buyerName))
            {
                Console.Write("Please enter a customer name: ");
                buyerName = Console.ReadLine();
            }

            if (buyerName == null)
                break;

            int? bagQuantity = ReadInt("Enter Number Of Coffee Bags (1-200): ", MinimumBags, MaximumBags);
            if (!bagQuantity.HasValue)
                break;

            Console.Write("Is Customer A Reseller? (y/Y For Yes): ");
            var wholesaleResponse = Console.ReadLine();
            if (wholesaleResponse == null)
                break;

            bool wholesaleBuyer = IsYes(wholesaleResponse);
            double subtotal = CalculateBagCost(bagQuantity.Value);
            double discountValue = CalculateDiscount(subtotal, wholesaleBuyer);

            Order currentOrder = new Order(buyerName.Trim(), bagQuantity.Value,
                wholesaleBuyer, subtotal, discountValue);
            orderRecords.Add(currentOrder);
            PrintBill(currentOrder);

            Console.Write("Input Y/y To Continue Or Any Other Key To Exit: ");
            var continueResponse = Console.ReadLine();
            Console.WriteLine();
            if (continueResponse == null || !IsYes(continueResponse))
                break;
        } while (true);

        PrintSessionSummary(orderRecords);
    }

    private static int? ReadInt(string message, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(message);
            var userInput = Console.ReadLine();
            if (userInput == null)
                return null;

            if (!int.TryParse(userInput, out int parsedNumber))
                Console.WriteLine("Please enter a whole number.");
            else if (parsedNumber < minimum || parsedNumber > maximum)
                Console.WriteLine($"Value must be between {minimum} and {maximum}.");
            else
                return parsedNumber;
        }
    }

    private static bool IsYes(string response)
    {
        return string.Equals(response.Trim(), "y", StringComparison.OrdinalIgnoreCase);
    }

    private static double CalculateBagCost(int bagQuantity)
    {
        if (bagQuantity <= BasicTierLimit)
            return Math.Round(bagQuantity * BasicBagRate, 2);

        if (bagQuantity <= StandardTierLimit)
            return Math.Round(bagQuantity * StandardBagRate, 2);

        return Math.Round(bagQuantity * PremiumBagRate, 2);
    }

    private static double CalculateDiscount(double subtotal, bool wholesaleBuyer)
    {
        return wholesaleBuyer ? Math.Round(subtotal * WholesaleDiscountRate, 2) : 0.0;
    }

    private static void PrintBill(Order currentOrder)
    {
        Console.WriteLine();
        Console.WriteLine($"Customer Name: {currentOrder.BuyerName}");
        Console.WriteLine($"Number Of Coffee Bags: {currentOrder.BagQuantity}");
        Console.WriteLine($"Total Cost Of Bags: ${currentOrder.Subtotal:F2}");
        Console.WriteLine($"Discount: ${currentOrder.DiscountValue:F2}");
        Console.WriteLine($"Amount Payable: ${currentOrder.FinalAmount:F2}");
        Console.WriteLine();
    }

    private static void PrintSessionSummary(List<Order> orderRecords)
    {
        Console.WriteLine("== SESSION SUMMARY ==");
        foreach (Order currentOrder in orderRecords)
        {
            Console.WriteLine($"{currentOrder.BuyerName} - {currentOrder.BagQuantity} bags - ${currentOrder.FinalAmount:F2}");
        }

        Console.WriteLine($"Total Orders: {orderRecords.Count}");
        Console.WriteLine($"Total Sales: ${orderRecords.Sum(currentOrder => currentOrder.FinalAmount):F2}");
    }
}
