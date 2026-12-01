public class Person
{
    //property, the long way
    /*
    private string _name;
    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
             _name = value;
        }
    }*/

    //autoproperty
    public string Name {get; set;}

    //age needs a longer property because I want to restrict it
    private int _age;
    public int Age
    {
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

    public void Print()
    {
        Console.WriteLine($"Name: {Name}, age: {Age}");
    }
}