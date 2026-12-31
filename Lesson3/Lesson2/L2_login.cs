using System.ComponentModel.Design;
using System.Threading;

public class L2_login
{
    public static void Run()
    { 

        Thread.Sleep(2000);
        Console.WriteLine($"******** Welcome to ITRUN School*******");
        Thread.Sleep(3000);

        Console.Write("Enter your name: ");
        string name = Console.ReadLine();

        Console.Write("Ente your password: ");
        string password = Console.ReadLine();

        // write one if / else here
        if(name=="admin" && password == "1234") {
            Console.WriteLine("Access is granted!");
        }

        else
        {
            Console.WriteLine("No access granted! Incorrect credentials!");
        }
    }

}

            
   





