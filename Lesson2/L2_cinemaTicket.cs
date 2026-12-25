using System.ComponentModel.Design;
using System.Threading;

public class L2_cinemaTicket
{
    public static void Run()
    {
        string[] ticketType = ["Free", "Child ticket", "Adult ticket"];
        int age = 0;

        Thread.Sleep(2000);
        Console.WriteLine($"******** Welcome to Qasri Javonon Cinema*******");
        Thread.Sleep(2000);



        do
        {
            Console.Write("Enter your age to get the ticket type (Valid Ages are between 1 to 100 years old):");
            age = int.Parse(Console.ReadLine()!);
        }
        while (age <= 0 || age > 100);
            Console.WriteLine($"\nCalculating the ticket type...");
            Thread.Sleep(4000);
            Console.WriteLine($"\nResult:");
            Thread.Sleep(3000);

        if (age < 7)
        {
            Console.WriteLine($"The ticket type is {ticketType[0]}");
            Thread.Sleep(3000);
        }

        else if (age >= 7 && age <= 17)
        {
            Console.WriteLine($"The ticket type is {ticketType[1]}");
            Thread.Sleep(3000);
        }

        else
        {
            Console.WriteLine($"The ticket type is {ticketType[2]}");
            Thread.Sleep(3000);
        }

    }




 }

            
   





