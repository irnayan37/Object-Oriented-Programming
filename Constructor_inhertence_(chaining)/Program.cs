class BaseExample
{
    public BaseExample(string message) 
    {
        Console.WriteLine(message);
    }
}
class SubclassExample:BaseExample
{
    public SubclassExample():base("Hello world")
    {
        Console.WriteLine("this is subclass constructor");
    }
}

class Program
{
    static void Main(string[] args)
    {
        SubclassExample obj = new SubclassExample();
    }
}