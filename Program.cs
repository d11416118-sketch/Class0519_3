namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            IName p1 = new Student();
           

            Console.WriteLine(p1.GetName());
            
        }
    }
}
