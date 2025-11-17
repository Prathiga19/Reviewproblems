// See https://aka.ms/new-console-template for more information

class Program
//her definerer vi en klasse med navnet program
//det er beholdern for vores kode
//i et konsolprogram ligger main-metoden inde i sådan en klasse
{
    static void Main(string[] args)  //dette er startpunktet for programmet, 
                                    //Når du kører programmet, er det denne metode, der bliver kørt først
                                    //string[] args bruger vi ikke her, men den skal stå der ifølge standard skabelon. 
    {
        Console.WriteLine("Enter dividend:");  //skriver teksten Enter dividend: ud i konsollen 
                                                //det er en besked til brugeren om at skrive det første tal (det tal der skal deles). 
       
        string dividendInput = Console.ReadLine(); //venter på at brugeren skriver noget og trykker enter
                                                    //det, brugeren skriver, bliver gemt som tekst i variablen dividendInput
        
        decimal dividend = decimal.Parse(dividendInput);    //konverterer teksten (dividendinput) til et komma-/decimal-tal
                                                            //gemmer tallet i variablen dividend af typen decimal
                                                            //nu kan vi regne med tallet plus, minus, divider osv. 
        

        Console.WriteLine("Enter divisor:"); //skriver enter divisor: i konsollen
                                             //beder brugeren om tal nummer to- det tal, vi skal dividere med. 
        
        string divisorInput = Console.ReadLine();   //læser det, brugeren skriver, som tekst
                                                    //gemmer det i variablen divisorInput
        
        
        decimal divisor = decimal.Parse(divisorInput);  //konverterer teksten til et decimal tal 
                                                        //gemmer tallet i vairablen divisor
                                                        //nu har vi begge tal som rigtige tal (decimal), ikke bare tekst
        

        decimal remainder = dividend % divisor; //beregner resten af division: dividend modulo divisor
                                                // //% betyder modulo = resten, når man dividerer
                                                // // reslutat bliver gemt i remainder
        

        if (remainder == 0)
        {
            Console.WriteLine("Multiples");
        }
        else
        {
            Console.WriteLine("Not multiples");
        }
        //her laver vi et if-else-tjek
        //if (remainder == 0) 
            // hvis resten er nul, betyder dt, at dividend er et multiplum af divisor
            //f.eks. 20% 5 -> 0, så er 20 et mulitiplum af 5. 
            // i dette tilfælde er det vi skriver:
            
        //console.writeline("multiples");
        
        //else, hvis resten ikke er nul, så er det ikke multiplum, derfor skriver vi console.writeline(" not multiples");
            
        
    }
    //lukker main.metoden

}
//lukker program-klassen
