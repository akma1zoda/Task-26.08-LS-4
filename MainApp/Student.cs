using System;

namespace MainApp;

public class Student : Person
{
    public void Study()
    {
        System.Console.WriteLine($"The {Name} is studying");
    }
    public Student(string name):base (name){}

}
