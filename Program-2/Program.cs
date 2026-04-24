namespace Program_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Program 2: to Swap Values of Two Variables.");
            Console.WriteLine("Nhập số thứ nhất: ");
            string num1 = Console.ReadLine();
            Console.WriteLine("Nhập số thứ hai: ");
            string num2 = Console.ReadLine();
            string temp;
            temp = num1;
            num1 = num2;
            num2 = temp;
            Console.WriteLine("Số thứ nhất sau khi đổi: " + num1);
            Console.WriteLine("Số thứ hai sau khi đổi: " + num2);
        }
    }
}
