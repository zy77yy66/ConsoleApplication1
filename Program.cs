using System;
using System.Collections.Generic;
using OnlineStores.Models;
using OnlineStores.Services;

namespace OnlineStores
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Store System Started ===");
           // قائمة لتخزين جميع أنواع المنتجات
            List<Product> products = new List<Product>();

            products.Add(new ElectronicProduct("Laptop", 1200, 24));
            products.Add(new FoodProduct("Chocolate", 5, DateTime.Now.AddMonths(6)));
            products.Add(new ClothingProduct("T-Shirt", 20, "L"));

            foreach (Product product in products)
            {
                product.DisplayInfo();
                Console.WriteLine("----------------");
            }

            OrderManager orderManager = new OrderManager();

            orderManager.OrderPlaced += NotificationService.SendNotification;

            orderManager.PlaceOrder("Ahmad");

            Console.WriteLine("Total Products: " + Product.ProductCount);

            bool validPrice = ValidationHelper.IsValidPrice(100);
            Console.WriteLine("Price Validation: " + validPrice);

            Console.WriteLine("=== System Ended ===");

            Console.ReadLine();
        }
    }
}