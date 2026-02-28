using System;

namespace lisson_17;

public class Student:Person
{
    public void Study()
    {
        Console.WriteLine("I'm studying");
    }

    public void ShowAge()
    {
        Console.WriteLine($"My age is {age} years old");
    }
}
