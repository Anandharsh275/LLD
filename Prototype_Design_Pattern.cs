using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public interface IPrototype
    {
       public IPrototype clone();
        void display();
    }
    public class Prototype_Design_Pattern : IPrototype
    {
        public string Name;
        private int salary;

        internal Prototype_Design_Pattern(string name,int salary)// when we donot specify any access modifier then it automatically becomes private
        {
            this.Name= name;
            this.salary = salary;
        }
        // override -> we are not allowed to write override in c# because we can only override which is already implemented either in base class,abstract class or it is virtual in java it okay btw.
        public IPrototype clone()
        {
            return new Prototype_Design_Pattern(Name, salary);
        }
        public void display()
        {
            Console.WriteLine($"[Employee] Name: {Name}, Salary: {salary}");
        }

    }
    public class Contractor : IPrototype
    {
        public string Name;
        public int HourlyRate;
        private string agencyName;

        public Contractor(string name, int hourlyRate, string agencyName)
        {
            this.Name = name;
            this.HourlyRate = hourlyRate;
            this.agencyName = agencyName;
        }

        public IPrototype clone()
        {
            return new Contractor(this.Name, this.HourlyRate, this.agencyName);
        }

        public void display()
        {
            Console.WriteLine($"[Contractor] Name: {Name}, Rate: {HourlyRate}/hr, Agency: {agencyName}");
        }
    }
}
