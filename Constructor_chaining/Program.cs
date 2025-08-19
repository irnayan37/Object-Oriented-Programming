using System;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Country { get; set; }

    // 1. Default constructor
    public Person() : this("Unknown", 0, "Unknown")
    {
        Console.WriteLine("Default constructor called.");
    }

    // 2. Constructor with 1 parameter
    public Person(string name) : this(name, 0, "Unknown")
    {
        Console.WriteLine("Constructor with 1 parameter called.");
    }

    // 3. Constructor with 2 parameters
    public Person(string name, int age) : this(name, age, "Unknown")
    {
        Console.WriteLine("Constructor with 2 parameters called.");
    }

    // 4. Main constructor with 3 parameters
    public Person(string name, int age, string country)
    {
        Name = name;
        Age = age;
        Country = country;
        Console.WriteLine("Constructor with 3 parameters called.");
    }

    public void Display()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}, Country: {Country}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Person p1 = new Person();
        p1.Display();

        Console.WriteLine();

        Person p2 = new Person("Rahim");
        p2.Display();

        Console.WriteLine();

        Person p3 = new Person("Karim", 25);
        p3.Display();

        Console.WriteLine();

        Person p4 = new Person("Selina", 30, "Bangladesh");
        p4.Display();
    }
}
