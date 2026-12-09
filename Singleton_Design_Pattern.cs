using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;
//Naive Singleton Design Pattern


/*Stage 1: The Intuition(Why do we need it?)
Imagine you are building Uber’s backend. You have a PricingConfig class that loads base fares and surge multipliers from a file or database.
If every ride request calls new PricingConfig(), you read the configuration 10,000 times a second, waste memory, and risk two rides seeing different configs at the same time.
What you want is one shared object in memory that everyone uses, and no one is allowed to call new to create a second copy.*/

namespace ConsoleApp1
{
    public class Singleton_Design_Pattern
    {
       private static Singleton_Design_Pattern? instance;

        private Singleton_Design_Pattern()
        {
            Console.WriteLine("Singleton Design Pattern is getting called...");
        }
        public static Singleton_Design_Pattern getInstance()
        {
            if (instance == null)
            {
                instance = new Singleton_Design_Pattern();
            }
            return instance;
        }

    }
}
