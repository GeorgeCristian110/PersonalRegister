/* Svar på fråga 1 och 2 

Uppgift 1) Vilka klasser bör ingå i programmet?

Från mitt hänsyn så behöver vi ha ett klass för arbetare och en klass for registret.
1.Arbetare klassen är för att definiera vad och vilka egenskaper 
en arbetare objekt innehåller för att beskrivas.

2.Registret klassen har som ansvar att lagra de anställda som restauragen lägger till
i en lista samt skicka ut infromationen om de anställda till consolen.

Uppgift 2) Vilka attribut och metoder bör ingå i dess klasser?

1. Klassen Arbetare innehåller olika egenskaper som första namn familj namn, ålder
position och lön för den anställd. Alla dessa definierar och bekriver vad arbetare som objekt innehåller.
I denna klass har vi som metod med en constructor som vi använder 
för att definiera alla dessa egenskaper när vi skapar ett ny arbetare.


2. Klasses Register innehåller en list<employee> som har ansvaret 
för att lagra de anställda som blir tillagda i registret.
De olika metoderna som denna klass innehåller är en AddEmployee() som använnds för att ta emot den infromtion 
och sedan lägger den inne i listan.
Vi har också en metod där vi kontrollerar registrer om den är tomt då får vi 
meddelande att listan är tom och återgår till menyn.
Sedan har vi en PrintEmployeeInfromation() som används 
för att programmet ska printa ut den infromationen som vi har på de anställda som finns registrerade.
*/

namespace PersonalRegister
{

    class Program
    {
        static void Main(string[] args)
        {
            Registry myRegistry = new Registry();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n----Restaurant Registry-----");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Show the employee infromation");
                Console.WriteLine("3. Exit the registry");
                Console.WriteLine("Choose and option from 1 to 3");
                string choice = Console.ReadLine();

                switch (choice) 
                {
                    case "1":
                        Console.WriteLine("Add a new employee!");
                        Console.Write("Enter first name: ");
                        string fName = Console.ReadLine();

                        Console.Write("Enter last name: ");
                        string lName = Console.ReadLine();

                        Console.Write("Enter age: ");
                        int age = int.Parse(Console.ReadLine());

                        Console.Write("Enter position: ");
                        string pos = Console.ReadLine();

                        Console.Write("Enter salary: ");
                        double sal = double.Parse(Console.ReadLine());

                        myRegistry.AddEmployee(fName, lName, age, pos, sal);
                        Console.WriteLine("Employee added with sucess");
                        break;

                    case "2":
                        myRegistry.PrintEmployeeInformation();
                        break;

                    case "3":
                        Console.WriteLine("Closing registry...");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("\nInvalid choice!");
                        break;
                }
            }
        }
    }
}