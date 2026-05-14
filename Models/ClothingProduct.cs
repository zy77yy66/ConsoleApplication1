using System;

namespace OnlineStores.Models
{// فئة تمثل منتجات الملابس
    public class ClothingProduct : Product
    {
        public string Size { get; set; }

        public ClothingProduct(string productName, double price, string size)
            : base(productName, price)
        {
            Size = size;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Clothing Product");
            Console.WriteLine("Product Name: "
    + ProductName);

            Console.WriteLine("Price: "
                + Price + " $");

            Console.WriteLine("Size: " + Size);
        }
    }
}