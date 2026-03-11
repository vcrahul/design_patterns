using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_Patterns.Creational.Singleton
{
    //Class is sealed to prevent inheritance
    public sealed class CacheConfig
    {
        private static CacheConfig _instance = null;
        private static readonly object lockObj = new object();

        //Private constructor to prevent object creation
        private CacheConfig() { }

        //Method to get instance
        public static CacheConfig Instance
        {
            get
            {

                if (_instance == null)
                {
                    //Thread safe locking
                    lock (lockObj)
                    {
                        if (_instance == null)
                        {
                            _instance = new CacheConfig();
                        }
                    }
                }
                return _instance;

            }
        }

        public string ReturnCacheData()
        {
            return "This is Cache data";
        }

    }
}
