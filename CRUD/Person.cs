namespace CRUD;

public class Person
{
    public string _firstName{get;}
    public string _lastName{get;}
    public int _id { get; }

    public Person(string firstName, string lastName, int id)
    {
        _firstName = firstName;
        _lastName = lastName;
        _id = id;
    }
}