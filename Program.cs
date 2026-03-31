using Design_Patterns.Creational.Factory;
using Design_Patterns.Creational.Singleton;

Console.WriteLine("SingleTon design pattern");
var cacheInstance = CacheConfig.Instance;
var cacheData = cacheInstance.ReturnCacheData();
Console.WriteLine(cacheData);

Console.WriteLine();
Console.WriteLine("Factory design pattern");
IPaymentProcessor processor = PaymentFactory.GetPaymentProcessor("paypal");
processor.ProcessPayment(250.00m);

processor = PaymentFactory.GetPaymentProcessor("upi");
processor.ProcessPayment(100.00m);


