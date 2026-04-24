namespace Program_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Program 3: to Multiply two Floating Point Numbers");
            Console.WriteLine("Nhập số thứ nhất: ");
            string num1 = Console.ReadLine();
            float number1 = float.Parse(num1);
            Console.WriteLine("Nhập số thứ hai: ");
            string num2 = Console.ReadLine();
            float number2 = float.Parse(num2);
            float multiply = number1 * number2;
            Console.WriteLine("Tích của 2 số là: {0}", multiply);
        }
    }
}
