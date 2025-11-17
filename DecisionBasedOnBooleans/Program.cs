// See https://aka.ms/new-console-template for more information

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Is the lecture topic interesting?");
        string lectureInput = Console.ReadLine();
        bool lectureInteresting = lectureInput == "y";
        
        Console.WriteLine("Does one of your friends join?");
        string friendInput = Console.ReadLine();
        bool friendJoins = friendInput == "y";
        
        Console.WriteLine("Do you have problems with the assignment?");
        string problemsInput = Console.ReadLine();
        bool hasProblems = problemsInput == "y";
        
        if (lectureInteresting && (friendJoins || hasProblems))
        {
            Console.WriteLine("GO:(");
        }
        else
        {
            Console.WriteLine("Stay:)");
        }
    }
}