using System;

public class AgeCheck
{
    public static void Main(string [] args)
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();
        
        int age;
        Console.Write("Enter your age: ");
        while (!int.TryParse(Console.ReadLine(), out age))
        {
            Console.WriteLine("Invalid! Enter valid number.");
            Console.Write("Enter your age: ");
        }
        
        Console.WriteLine("My name is: " + name);
        Console.WriteLine($"{name} is {age} years old");
        
        if (age < 21)
        {
            Console.WriteLine($"{name} is not old enough to drink. Must Be 21 years old!!");
        }
        else 
        {
            Console.WriteLine($"{name} is old enough to drink!");
        }
    }
}