using System.ComponentModel.Design;
using System.Threading;
internal class L1_amidShop
{
    private static void Main(string[] args)
    {
        string name = "";
        decimal breadPrice = 3.5m;

        int breadQuantity = 0;

        decimal milkPrice = 12m;

        int milkQuantity = 0;

        decimal amountPaid = 0m;

        decimal totalAmount = 0m;
        decimal cashbackAmount = 0m;
        double discount = 0.1;
        decimal discountAmount = 0m;
        string abilityToPay = "no";


        
        
            Console.WriteLine($"******** Welcome to AMID Shop********");
            Console.WriteLine("\nChecking available goods...");
            Thread.Sleep(4000);
            Console.WriteLine($"\n\nAvailable items:\nMilk: ${milkPrice} per pack\nBread: ${breadPrice} per piece");
            Thread.Sleep(4000);


        do
        {
                Console.Write("\nHow many breads do you want to buy? ");
                breadQuantity = int.Parse(Console.ReadLine());

                Console.Write("\nHow many milks do you want to buy? ");
                milkQuantity = int.Parse(Console.ReadLine());

                if (milkQuantity <= 0 && breadQuantity <= 0)
                {
                    Console.WriteLine("\nQuantity of at least 1 item should be > 0!Try valid quantities");
                }
            }
            while (milkQuantity <= 0 && breadQuantity <= 0);

            decimal milkAmount = milkPrice * milkQuantity;
            decimal breadAmount = breadPrice * breadQuantity;
            totalAmount = breadAmount + milkAmount;

            discountAmount = totalAmount * (decimal)discount;
            decimal totalToPay = totalAmount - discountAmount;

            Console.WriteLine("\nWe're checking the inventory for your goods...");
            Thread.Sleep(4000);
            Console.WriteLine("Your goods are available in stock");


        Console.WriteLine($"The total amount to pay after discount: {totalToPay} ");

            Console.Write("\nHow much do you pay? ");
            amountPaid = decimal.Parse(Console.ReadLine());

            Console.WriteLine("\nCounting on process...");
            Thread.Sleep(4000);

        cashbackAmount = amountPaid - totalToPay;
        if (amountPaid < totalToPay)
            {
                Console.WriteLine("\nInsufficient funds. Do you wish to buy on loan?");
                abilityToPay = Console.ReadLine().ToLower();

            while (abilityToPay != "yes" || abilityToPay != "no")
            {
                Console.Write("Invalid choice. Please enter 'Yes' or 'No':");
                abilityToPay = Console.ReadLine().ToLower();

                if (abilityToPay == "yes")
                {
                    Console.Write("Please enter your name:");
                    name = Console.ReadLine();

                    Console.WriteLine("We're processing your request...");
                    Thread.Sleep(4000);

                    Console.WriteLine($"{name} you have successfully been registered to our system\n\nHere are the purchase details:");
                    
                    Thread.Sleep(1500);

                    Console.WriteLine($"Customer name: {name}");
                    Thread.Sleep(1500);
                    Console.WriteLine($"Bread amount: {breadAmount}");
                    Thread.Sleep(1500);
                    Console.WriteLine($"Milk amount: {milkAmount}");
                    Thread.Sleep(1500);
                    Console.WriteLine($"Total amount: {totalAmount}");
                    Thread.Sleep(1500);
                    Console.WriteLine($"Discount amount: {discountAmount}");
                    Thread.Sleep(1500);
                    Console.WriteLine($"To Pay after discount: {totalToPay}");

                    if (cashbackAmount < 0)
                    {
                        Thread.Sleep(1500);
                        Console.WriteLine($"Loan amount: {cashbackAmount * (-1)} ");
                    }
                    else
                    {
                        Thread.Sleep(1500);
                        Console.WriteLine($"Cashback amount: {cashbackAmount}");
                    }
                    Thread.Sleep(1500);
                    Console.WriteLine($"Enough money status: {amountPaid >= totalToPay}");
                    Thread.Sleep(1500);
                    Console.WriteLine("\n********Thank you for purchase!********");
                    break;

                }

                else if (abilityToPay == "no")
                {
                    Console.Write("You can't purchase with deficient balance. Please come another time!\n");
                    break;

                }
            }
            }
        else
        {
            Thread.Sleep(1500);
            Console.WriteLine($"Bread amount: {breadAmount}");
            Thread.Sleep(1500);
            Console.WriteLine($"Milk amount: {milkAmount}");
            Thread.Sleep(1500);
            Console.WriteLine($"Total amount: {totalAmount}");
            Thread.Sleep(1500);
            Console.WriteLine($"Discount amount: {discountAmount}");
            Thread.Sleep(1500);
            Console.WriteLine($"To Pay after discount: {totalToPay}");
            Thread.Sleep(1500);
            Console.WriteLine($"Cashback amount: {cashbackAmount}");
            Thread.Sleep(1500);
            Console.WriteLine($"Enough money status: {amountPaid >= totalToPay}");
            Thread.Sleep(1500);
            Console.WriteLine("\n********Thank you for purchase!********");
            
        }
       
        }
    }

            
        
    
