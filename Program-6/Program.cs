namespace Program_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Program 6: to find the Size of data types");
            Console.WriteLine("Kích thước của các kiểu dữ liệu:");
            Console.WriteLine("short: {0} bytes", sizeof(short));
            Console.WriteLine("int: {0} bytes", sizeof(int));
            Console.WriteLine("long: {0} bytes", sizeof(long));
            Console.WriteLine("float: {0} bytes", sizeof(float));
            Console.WriteLine("double: {0} bytes", sizeof(double));
            Console.WriteLine("decimal: {0} bytes", sizeof(decimal));
            Console.WriteLine("char: {0} bytes", sizeof(char));
            Console.WriteLine("bool: {0} bytes", sizeof(bool));
            Console.WriteLine("byte: {0} bytes", sizeof(byte));
        }
    }
}
