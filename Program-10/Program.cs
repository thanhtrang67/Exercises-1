namespace Program_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Program 10: to convert days to years, weeks and days");
            Console.WriteLine("Nhập số ngày: ");
            int totalDays = int.Parse(Console.ReadLine());
            int years = totalDays / 365;
            int remainingDays = totalDays % 365;
            int weeks = remainingDays / 7;
            int days = remainingDays % 7;
            Console.WriteLine("{0} ngày = {1} năm, {2} tuần và {3} ngày", totalDays, years, weeks, days);
        }
    }
}
