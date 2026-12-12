using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace ConsoleApp1
{
    // --- 1. Strategy Interface (What VARIES) ---
    public interface IFlyBehavior
    {
        void Fly();
    }

    // --- 2. Concrete Strategies ---
    public class JetPackFly : IFlyBehavior
    {
        public void Fly() => Console.WriteLine("Flying high with twin jetpacks!");
    }

    public class PropellerFly : IFlyBehavior
    {
        public void Fly() => Console.WriteLine("Hovering steadily using quad-propellers.");
    }

    // Null Object Strategy: cleanly represents "cannot fly" without null checks or exceptions
    public class NoFly : IFlyBehavior
    {
        public void Fly() => Console.WriteLine("Cannot fly — staying on the ground.");
    }

    // --- 3. Base Class (What STAYS THE SAME + holds Strategy reference) ---
    public abstract class Robot
    {
        public string Name { get; }

        // Composition: Robot "HAS-A" fly behavior instead of inheriting it
        private IFlyBehavior _flyBehavior;

        protected Robot(string name, IFlyBehavior flyBehavior)
        {
            Name = name;
            _flyBehavior = flyBehavior ?? throw new ArgumentNullException(nameof(flyBehavior));
        }

        // Common to ALL robots (unchanging)
        public void RunMotors()
        {
            Console.WriteLine($"[{Name}] Powering up internal servo motors...");
        }

        // Delegates varying behavior to the strategy
        public void PerformFly()
        {
            Console.Write($"[{Name}] ");
            _flyBehavior.Fly();
        }

        // Bonus: Upgrade a ground robot with wings at runtime!
        public void SetFlyBehavior(IFlyBehavior newFlyBehavior)
        {
            _flyBehavior = newFlyBehavior ?? throw new ArgumentNullException(nameof(newFlyBehavior));
        }

        // Each robot type still has its own identity/display
        public abstract void Display();
    }

    // --- 4. Concrete Robots ---
    public class DroneRobot : Robot
    {
        public DroneRobot(string name) : base(name, new PropellerFly()) { }

        public override void Display() => Console.WriteLine($"I am {Name}, an aerial delivery drone.");
    }

    public class WarehouseGroundRobot : Robot
    {
        public WarehouseGroundRobot(string name) : base(name, new NoFly()) { }

        public override void Display() => Console.WriteLine($"I am {Name}, a heavy-duty floor robot.");
    }
    public class SimUDuckStrategy_Pattern
    {
        static void Main(string[] args)
        {
            Robot drone = new DroneRobot("AeroBot-1");
            drone.Display();
            drone.RunMotors();   // Common method from base class
            drone.PerformFly();  // Delegates to PropellerFly

            Console.WriteLine();

            Robot floorBot = new WarehouseGroundRobot("CargoBot-9");
            floorBot.Display();
            floorBot.RunMotors();   // Common method from base class
            floorBot.PerformFly();  // Delegates to NoFly

            // Runtime upgrade: attach a jetpack to CargoBot-9!
            Console.WriteLine("\n--- Attaching Jetpack Upgrade to CargoBot-9 ---");
            floorBot.SetFlyBehavior(new JetPackFly());
            floorBot.PerformFly();  // Now delegates to JetPackFly!
        }
    }
}
