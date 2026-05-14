namespace OnlineStores.Models
{// فئة مجردة تمثل المنتجات
    public abstract class Product : IEntity
    {
        private string productName;
        private double price;
        public static int ProductCount { get; private set; }

        public string ProductName
        {
            get { return productName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    productName = value;
                }
            }
        }

        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                {
                    price = value;
                }
            }
        }

        public Product(string productName, double price)
        {
            ProductName = productName;
            Price = price;
            ProductCount++;
        }
        // دالة مجردة لعرض معلومات المنتج
        public abstract void DisplayInfo();
    }
}