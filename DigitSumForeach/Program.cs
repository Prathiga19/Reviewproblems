// See https://aka.ms/new-console-template for more information


class Program
//vi laver en klasse med navnet program. i et konsolprogrom er det normalt, at main-metoden ligger i en klasse f.eks. program
{
    static void Main(string[] args) //Dette er startpunktet for programmet. når du kører programmet, er det denne metode, der bliver kørt først. - string[] args bruger vi ikke her, men det er en del af standardformen. 
    {
        Console.WriteLine("Enter an integer:");  //skriver teksten Enter and integer: ud i konsollen. det er en besked til brugeren om at skrive et helt tal
        string input = Console.ReadLine(); //her venter programmet på, at brugeren skriver npget og trykker Enter, Det brugeren skriver, bliver læst som tekst (en string) og gemt i variablen input. Eksempel hvis brugeren skriver 1090, så er input nu 1090 en tekst ikke et tal endnu.

        int sum = 0; //vi laver en variabel sum af typen int (heltal), vi sætter den til 0, fordi vi skal til at lægge cifre sammen, og vi vil starte fra 0. - sum skal ende med at indeholde summen af alle cifrene i tallet. 

        foreach (char ch in input) //her starter et foreach-loop, det betyder: for hvert tegn ch i teksten input, gør følgende, hvis input for eksempel er 1090, så vil ch være: først '1', så '0', så '9', så '0' igen, vi behandler et tegn af gangen. 
        {
            string digitString = ch.ToString(); //ch er et tegn (char), f.eks. '1', vi laver det om til en streng (Tekst) med Tostring(), f.eks. 1. - resultat gemmer vi i digitstring, vi gør det her fordi int.parse arbejder med tekst, ikke med char. 
            int digit = int.Parse(digitString); //her laver vi tekst-cifret om til et rigtigt heltal, hvis digitstring er "1", bliver digit til tallet 1. - hvis digit string er 9 så bliver digit til 9 
                                                //nu kan vi regne med digit
            
            sum = sum + digit;  //vi lægger cifret til vores samlede sum, 
                                //først gang (med 1090): 
                                    //sum var 0, digit er 1-> sum bliver 1
                                //anden gang: digit er 0->sum bliver stadig 1
                                //tredje gang: digit er 9 -> sum bliver 10
                                //fjerde gang: digit er 0-> sum bliver stadig 10
                                //når foreach er færdig, indeholder sum summen af alle cifrene. 
        }
        //slut på foreach-loopet
        //alt indenfor {} er det, der bliver gentaget for hvert tegn i input

        Console.WriteLine("Sum: " + sum);
        //til sidst skriver vi resultatet ud
        //hvis sum f.eks. er 10, skriver programmet: sum 10
        //"sum:"+sum betyder, at vi sætter teksten "Sum:" sammen med tallet i sum. 
    }
}
//lukker main metoden og derefter program klassen