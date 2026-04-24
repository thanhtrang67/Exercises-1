namespace Exercises_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Program 1: to Add / Sum Two Numbers.");
            Console.WriteLine("Nhập số thứ nhất: ");
            String num1 = Console.ReadLine();
            int number1 = Convert.ToInt32(num1);
            Console.WriteLine("Nhập số thứ hai: ");
            String num2 = Console.ReadLine();
            int number2 = Convert.ToInt32(num2);
            int sum = number1 + number2;
            Console.WriteLine("Tổng của hai số là: {0}", sum);
        }
    }
}
