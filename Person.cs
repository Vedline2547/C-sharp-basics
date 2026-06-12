using System;
namespace MyFirstApp;

public class Person
{
    // fields
    private string name;
    private int age;
    // Constructor function
    public Person(string name,int age)
    {
        this.name = name;
        this.age = age;
    }
    // Properties (accessors for private fields)
    public string Name
    {
        get {return name;}
        set {name = value;}
    }
    public int Age
    {
        get {return age;}
        set {age = value;}
    }
    public void Greet()
    {
        Console.WriteLine($"Hello,my name is {Name}. I am {Age} years old.");
    }
}
