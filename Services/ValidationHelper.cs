namespace OnlineStores.Services
{// فئة ثابتة للتحقق من صحة البيانات
    public static class ValidationHelper
    {
        public static bool IsValidPrice(double price)
        {
            return price > 0;
        }
    }
}