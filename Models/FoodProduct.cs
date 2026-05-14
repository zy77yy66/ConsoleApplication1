using System;

namespace OnlineStores.Models
{// فئة تمثل المنتجات الغذائية
    public class FoodProduct : Product
    {
        public DateTime ExpiryDate { get; set; }

        public FoodProduct(string productName, double price, DateTime expiryDate)
            : base(productName, price)
        {
            ExpiryDate = expiryDate;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Food Product");
            Console.WriteLine("Product Name: "
    + ProductName);

            Console.WriteLine("Price: "
                + Price + " $");

            Console.WriteLine("Expiry Date: "
                + ExpiryDate.ToShortDateString());
        }
    }
}