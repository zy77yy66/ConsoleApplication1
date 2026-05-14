using System;


namespace OnlineStores.Models
{// إدارة الطلبات والأحداث
    public class OrderManager
    {
        public delegate void OrderPlacedHandler(string message);
        // حدث يتم إطلاقه عند تنفيذ طلب
        public event OrderPlacedHandler OrderPlaced;

        public void PlaceOrder(string customerName)
        {
            Console.WriteLine("Order is being processed...");

            OnOrderPlaced(
                "Order completed successfully for "
                + customerName);
        }

        protected virtual void OnOrderPlaced(string message)
        {
            if (OrderPlaced != null)
            {
               if (OrderPlaced != null)
{
    OrderPlaced(message);
}
            }
        }
    }
}