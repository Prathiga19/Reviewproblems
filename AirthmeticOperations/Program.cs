// See https://aka.ms/new-console-template for more information

class Program

{
    static void Main(string[] args) //startpunktet for programmet
    {
        Console.WriteLine("Enter first integer:");       //skriver teksten "enter first integer" ud på skærmen
        string firstInput = Console.ReadLine();          //Venter på at brugeren skriver noget og trykker Enter
        int firstNumber = int.Parse(firstInput);         //konverterer teksten i firstInput til et heltal int

        Console.WriteLine("Enter second integer:"); 
        string secondInput = Console.ReadLine();
        int secondNumber = int.Parse(secondInput);

        int sum = firstNumber + secondNumber;            //lægger de to tal sammen + gemmer tallet i sum
        int product = firstNumber * secondNumber;        // ganger de to tal sammen
        int difference = firstNumber - secondNumber;
        int quotient = firstNumber / secondNumber;
        int remainder = firstNumber % secondNumber;     // % er modulo-operatoren = resten ved division

        Console.WriteLine("Sum: " + sum);               // skriver summen ud 
        Console.WriteLine("Product: " + product);
        Console.WriteLine("Difference: " + difference);
        Console.WriteLine("Quotient: " + quotient);
        Console.WriteLine("Remainder: " + remainder);
    }
}

                                                        // lukker main + program metode og klasse