using System;

public class Person
{
    //autoproperty
    public string Name {get; set;}
    

    //Age property
    //this is the long way

    private int _age;
    public int Age
    {
        //get, set, init
        get
        {
            return _age;
        }
        set
        {
            if (value >= 0)
            {
                _age = value;
            }
        }
    }

    //this is the autoproperty (short) way
    //public int Age {get; set;}

    public Person(string n)
    {
        Name = n;
    }

    public void Print()
    {
        //Bob is 20 years old
        Console.WriteLine($"{Name} is {Age} years old");
    }
}