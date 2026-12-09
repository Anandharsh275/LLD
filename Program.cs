using System;

namespace ConsoleApp1
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("All creational design pattern:- ");

            Console.WriteLine();
            Console.WriteLine("Prototype Design Pattern:- ");
            Console.WriteLine("Solving a Scenario with the Traditional Method 🎮\r\nLet’s imagine we’re working on a video game where players can create custom characters. Each character has a name, health, attack power, and level. However, some players want to create characters that are very similar to others but with a few small changes (e.g., a different name or level). 🤔\r\n\r\n‍\r\n\r\nWithout the Prototype pattern, we might approach this problem like this:\r\n\r\nTraditional Approach \U0001f9d1‍💻\r\nIn the traditional approach, we create a new character object every time, manually setting all the attributes even if most of them stay the same. ⚙️The Prototype pattern is named so because it allows you to create a new object by cloning an existing prototype and modifying only what’s necessary. It’s like using a template (prototype) to create multiple similar objects with small variations.");

            Prototype_Design_Pattern example = new Prototype_Design_Pattern("Harsh", 100000);
            string Name1 = example.Name;
            Console.WriteLine("Before Modification :- ");
            example.display();
            Prototype_Design_Pattern curr = (Prototype_Design_Pattern)example.clone();
            Console.WriteLine("After Modification :- ");
            curr.Name = "Mohit";
            curr.display();
            
         
        }
    }
}