// See https://aka.ms/new-console-template for more information

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter words of a sentence, one per line.");
        Console.Write("Press Enter on an empty line to finish.");

        string sentence = "";

        while (true)
        {
            string word = Console.ReadLine();

            if (word == "")
            {
                break;
            }

            if (sentence == "")
            {
                sentence = word;
            }
            else
            {
                sentence = sentence + "" + word;
            }
        }  
        Console.WriteLine(sentence);
    }
}