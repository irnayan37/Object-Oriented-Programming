class Example
{
   

    public Example(int a,int b)
    {
        Console.WriteLine("this is first constructor & sum is {0}",a+b);
    }
    public Example(int a,int b,int c)
    {
        Console.WriteLine("this is second constructor & sum is {0}", a+b+c);
    }
    public Example(string a,string b,string c)
    {
        Console.WriteLine("this is third constructor & substring is {0}", a + b + c);
    }
    public Example()
    {
        Console.WriteLine("this is a default constructor");
    }
}
class Program
{
    static void Main(string[] args)
    {
        //CONSTRUCTOR OVERLOAD
        Example example = new Example();
        Example obj = new Example(20,25,14);
        Example obj1 = new Example(20, 25);
        Example obj2 = new Example("A","B","C");

    }
}