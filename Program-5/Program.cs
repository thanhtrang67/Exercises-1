namespace Program_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Program 5: to convert Celsius to Fahrenheit and vice versa");
            Console.WriteLine("Nhập nhiệt độ Celsius: ");
            float celsius = float.Parse(Console.ReadLine());
            float fahrenheit = celsius * 9 / 5 + 32;
            Console.WriteLine("{0} Celsius = {1} Fahrenheit", celsius, fahrenheit);

            Console.WriteLine("\nNhập nhiệt độ Fahrenheit: ");
            float fahrenheit2 = float.Parse(Console.ReadLine());
            float celsius2 = (fahrenheit2 - 32) * 5 / 9;
            Console.WriteLine("{0} Fahrenheit = {1} Celsius", fahrenheit2, celsius2);
        }
    }
}
