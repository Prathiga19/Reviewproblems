// See https://aka.ms/new-console-template for more information

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a integer:");
        string input = Console.ReadLine();
        int number = int.Parse(input);
        
        int sum = 0;
        
        while (number > 0)
        {
            int remainder = number % 10;
            sum = sum + remainder;
            number = number / 10;
        }
        Console.WriteLine("Sum: " + sum);
    }
}