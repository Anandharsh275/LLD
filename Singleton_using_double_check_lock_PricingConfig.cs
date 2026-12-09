using System;
using System.Collections.Generic;
using System.Text;

/*
* Stage 4: Attempt 3 — Double-Checked Locking (Fast + Thread-Safe)
Why lock the door if the object is already built? Let’s check _instance == null before acquiring the lock, 
and check it again inside the lock just in case two threads slipped past the first check together
 */
namespace ConsoleApp1
{
    public class Singleton_using_double_check_lock_PricingConfig
    {
        private static volatile Singleton_using_double_check_lock_PricingConfig? _instance;
        private static readonly object _lock = new object();

        private Singleton_using_double_check_lock_PricingConfig() { }

        public static Singleton_using_double_check_lock_PricingConfig Instance
        {
            get
            {
                if (_instance == null) // Check 1: Fast path (no lock!)
                {
                    lock (_lock)
                    {
                        if (_instance == null) // Check 2: Safe path (inside lock)
                        {
                            _instance = new Singleton_using_double_check_lock_PricingConfig();
                        }
                    }
                }
                return _instance;
            }
        }
    }
}

