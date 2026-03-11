using Design_Patterns.Creational.Singleton;

Console.WriteLine("SingleTon design pattern");
var cacheInstance = CacheConfig.Instance;
var cacheData = cacheInstance.ReturnCacheData();
Console.WriteLine(cacheData);