namespace Program_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Program 9: to Calculate Area of Square");
            Console.WriteLine("Nhập cạnh (side): ");
            float side = float.Parse(Console.ReadLine());
            float area = side * side;
            Console.WriteLine("Diện tích hình vuông: {0}", area);
        }
    }
}
