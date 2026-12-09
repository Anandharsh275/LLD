using System;
using System.Collections.Generic;
using System.Text;

/*
 * 2. Eager Initialization
The object is created upfront before anyone ever asks for it—typically as soon as the class is loaded into memory.
When it runs: Before the first static member is touched (often right at startup/class load because the C# compiler marks classes
without explicit static constructors as beforefieldinit).
Best when: The object is lightweight and guaranteed to be needed immediately on every run,
and you want zero first-request latency.
 */

namespace ConsoleApp1
{
    public class Eager_Singleton_Design_Pattern
    {
        private static readonly Eager_Singleton_Design_Pattern _instance = new Eager_Singleton_Design_Pattern();

        public static Eager_Singleton_Design_Pattern Instance => _instance;

        private Eager_Singleton_Design_Pattern() { }
    }
}
