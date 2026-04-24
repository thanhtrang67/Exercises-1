namespace Program_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Program 7: to Print ASCII Value");
            Console.WriteLine("Nhập một ký tự: ");
            char character = char.Parse(Console.ReadLine());
            int asciiValue = (int)character;
            Console.WriteLine("ASCII value của '{0}' là: {1}", character, asciiValue);
        }
    }
}
