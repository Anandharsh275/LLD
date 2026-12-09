using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class Lazy_Singleton_Design_Pattern
    {
        private static readonly Lazy<Lazy_Singleton_Design_Pattern> _instance =
        new Lazy<Lazy_Singleton_Design_Pattern>(() => new Lazy_Singleton_Design_Pattern());

        public static Lazy_Singleton_Design_Pattern Instance => _instance.Value;

        private Lazy_Singleton_Design_Pattern() { }
    }
}
