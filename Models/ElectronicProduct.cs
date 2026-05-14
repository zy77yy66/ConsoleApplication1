using System;

namespace OnlineStores.Models
{// فئة تمثل المنتجات الإلكترونية
    public class ElectronicProduct : Product
    {
        public int WarrantyMonths { get; set; }

        public ElectronicProduct(string productName, double price, int warrantyMonths)
            : base(productName, price)
        {
            WarrantyMonths = warrantyMonths;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Electronic Product");
            Console.WriteLine("Product Name: " + ProductName);

            Console.WriteLine("Price: " + Price + " $");

            Console.WriteLine("Warranty: "
                + WarrantyMonths + " Months");
        }
    }
}