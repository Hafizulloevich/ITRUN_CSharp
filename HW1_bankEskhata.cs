using System.ComponentModel.Design;
using System.Threading;
public class HW1_bankEskhata
{
    public static void Run()
    {
        string name = "";
        decimal amountInAccount = 1500m;

        decimal amountToWithraw = 0m;

        int hundredQuantity = 0;

        int fiftyQuantity = 0;

        int twentyQuantity = 0;

        int tenQuantity = 0;

        int oneQuantity = 0;

        bool isEnoughMoney = false;
        decimal amountLeftAfterDivision = 0m;

        //decimal totalAmount = 0m;
        //decimal cashbackAmount = 0m;
        //double discount = 0.1;
        //decimal discountAmount = 0m;
        //string abilityToPay = "no";



        Thread.Sleep(2000);
        Console.WriteLine($"******** Welcome to Eskhata Bank*******");
        Thread.Sleep(2000);

        Console.Write("Enter your name to login to your account:");
        name = Console.ReadLine();
        Console.WriteLine($"\nChecking for user {name}...");
        Thread.Sleep(4000);
        Console.WriteLine($"\nWe've found a match for user {name}");
        Thread.Sleep(3000);
        Console.WriteLine($"You currently have {amountInAccount} somoni available to withdraw");
        Thread.Sleep(3000);
        Console.Write($"How much do you want to withdraw in(TJS): ");
        amountToWithraw = decimal.Parse(Console.ReadLine());

        while (amountToWithraw <= 0 || amountToWithraw > amountInAccount)
        {
            Thread.Sleep(3000);
            Console.WriteLine("Invalid amount. Amount should be >= 1 and < 1500 somoni");
            Console.Write($"How much do you want to witdraw in(TJS): ");
            amountToWithraw = decimal.Parse(Console.ReadLine());
        }

            if (amountToWithraw > 0 && amountToWithraw <= amountInAccount) {
                isEnoughMoney = true;
                Console.WriteLine("\nCalculating is in progress...");
                Thread.Sleep(4000);
                decimal bankFee = amountToWithraw * 0.01m;

                amountInAccount = amountInAccount - (amountToWithraw + bankFee);

                hundredQuantity = (int)amountToWithraw / 100;
                amountLeftAfterDivision = (decimal)amountToWithraw % 100;

                fiftyQuantity = (int)amountLeftAfterDivision / 50;
                amountLeftAfterDivision = (decimal)amountLeftAfterDivision % 50;

                twentyQuantity = (int)amountLeftAfterDivision / 20;
                amountLeftAfterDivision = (decimal)amountLeftAfterDivision % 20;

                tenQuantity = (int)amountLeftAfterDivision / 10;
                amountLeftAfterDivision = (decimal)amountLeftAfterDivision % 10;

                oneQuantity = (int)amountLeftAfterDivision / 1;
                amountLeftAfterDivision = (decimal)amountLeftAfterDivision % 1;

                int totalNoteQuantity = hundredQuantity + fiftyQuantity+ twentyQuantity + tenQuantity + oneQuantity;
                Console.WriteLine("Calculation has been completed!");
                Thread.Sleep(1500);
                Console.WriteLine("\nResult:");
                Thread.Sleep(1500);
                Console.WriteLine($"Client: {name}");
                Thread.Sleep(1500);
                Console.WriteLine($"Take: {amountToWithraw}");
                Thread.Sleep(1500);
                Console.WriteLine($"100 x {hundredQuantity}");
                Thread.Sleep(1500);
                Console.WriteLine($"50 x {fiftyQuantity}");
                Thread.Sleep(1500);
                Console.WriteLine($"20 x {twentyQuantity}");
                Thread.Sleep(1500);
                Console.WriteLine($"10 x {tenQuantity}");
                Thread.Sleep(1500);
                Console.WriteLine($"1 x {oneQuantity}");
                Thread.Sleep(1500);
                Console.WriteLine($"Notes: {totalNoteQuantity}");
                Thread.Sleep(1500);
                Console.WriteLine($"Fee: {bankFee}");
                Thread.Sleep(1500);
                Console.WriteLine($"Left In bank: {amountInAccount}");
                Thread.Sleep(1500);
                Console.WriteLine($"Enough money: {isEnoughMoney}");



            }


        }





    }
            
   





