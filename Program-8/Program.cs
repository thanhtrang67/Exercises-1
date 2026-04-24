namespace Program_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Program 8: to Calculate Area of Circle");
            Console.WriteLine("Nhập bán kính (radius): ");
            float radius = float.Parse(Console.ReadLine());
            float area = (float)Math.PI * radius * radius;
            Console.WriteLine("Diện tích hình tròn: {0}", area);
        }
    }
}
