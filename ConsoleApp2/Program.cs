var d1 = new Dog("nick", 1);
Console.WriteLine(d1.Describe());

class Dog
{
    string _name, _breed;
    int _weight;

    public Dog(string name, string breed, int weight)
    {
        _name = name;
        _breed = breed;
        _weight = weight;
    }

    public Dog(string name, int weight) :this(name, "mixed", weight)
    {
    }

    public string Describe()
    {
        string alfa;

        switch(_weight)
        {
            case >40:
                alfa = "big";
                break;
            case > 20:
                alfa = "medium";
                break;
            default:
                alfa = "small";
                break;
        }
        string ret = $"name: {_name}, size: {alfa}";
        return ret;
    }

}