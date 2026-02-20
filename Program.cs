namespace StringsDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine( "Вашето име:");
            //String s = Console.ReadLine();
            //Console.WriteLine($"Hello, {s}!");
            //Console.WriteLine(s.Length);
            //var s2 = string.Copy(s);
            //Console.WriteLine(s2);
            //s=s.Replace('e', 'i');
            //Console.WriteLine(s);
            String a = "";
            string fruits = "banana, apple, kiwi, banana, apple";
            Console.WriteLine(fruits.LastIndexOf("banana"));//0
            Console.WriteLine(fruits.LastIndexOf("banana"));//0
            Console.WriteLine(fruits.IndexOf("a")); //1
            Console.WriteLine(fruits.Contains("kiwi"));//
        }
    }
}
