using System.Reflection;
using Reflection_Practice;

class Program
{
    public static void Main(string[] args)
    {
        Student student = new Student();
        var studentClassInfo = typeof(Student);
        string assemblyName = studentClassInfo.Assembly.FullName;
        Console.WriteLine(assemblyName);
        var methodsInfo = studentClassInfo.GetMethods();
        foreach (var method in methodsInfo)
        {
            Console.WriteLine("Return Type: "+method.ReturnType+"Method Name :"+method.Name);
        }
        var property = studentClassInfo.GetProperties(BindingFlags.NonPublic|BindingFlags.Instance
            |BindingFlags.Public);
        foreach(var prop in property)
        {
            Console.WriteLine(prop.Name);
        }
        Console.ReadLine();
    }
}