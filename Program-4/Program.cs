namespace Program_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Program 4: to convert feet to meter");
            Console.WriteLine("Nhập số (feet): ");
            float feet = float.Parse(Console.ReadLine());
            float meter = feet * 0.3048f;
            Console.WriteLine("{0} feet = {1} meter", feet, meter);
        }
    }
}
