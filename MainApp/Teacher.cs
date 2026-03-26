using System;

namespace MainApp;

public class Teacher : Person
{
    public void Explain()
    {
        System.Console.WriteLine($"The {Name} is explaining");
    }
    public Teacher(string name) : base(name){}

}
