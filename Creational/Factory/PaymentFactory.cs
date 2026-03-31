

namespace Design_Patterns.Creational.Factory
{
    public static class PaymentFactory
    {
        public static IPaymentProcessor GetPaymentProcessor(string method)
        {
            return method.ToLower() switch
            {
                "creditcard" => new CreditCardPayment(),
                "paypal" => new PayPalPayment(),
                "upi" => new UpiPayment(),
                _ => throw new ArgumentException("Invalid payment method")
            };
        }
    }
}
