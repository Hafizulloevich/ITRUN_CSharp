using System.ComponentModel.Design;
using System.Threading;

public class HW2_shopDiscount
{
    public static void Run()
    {

        Thread.Sleep(2000);
        Console.WriteLine($"******** Welcome to Amid Shop Checkout*******");
        Thread.Sleep(2000);

        decimal price = 0m;
        int count = 0;
        int paymentType = 0;
        string paymentOption = "";
        decimal totalBeforeDiscount = 0m;
        decimal totalAfterDiscount = 0m;
        decimal discountAmount = 0m;

        do
        {
            Console.Write("Enter item price (from 1 to 100000): ");
            price = decimal.Parse(Console.ReadLine()!);
            Thread.Sleep(2000);

            Console.Write("Enter number of items (from 1 to 100000): ");
            count = int.Parse(Console.ReadLine()!);
            Thread.Sleep(2000);

        }
        while (price <= 0 || price > 100000 || count <= 0 || count > 100000);

        totalBeforeDiscount = price * count;


        Console.Write("Select payment type! Enter 1 for Cash, enter 2 for Card: ");
        paymentType = int.Parse(Console.ReadLine()!);

        Thread.Sleep(2000);
        Console.WriteLine($"\nPrice: {price}");

        Thread.Sleep(2000);
        Console.WriteLine($"Count: {count}");

        Thread.Sleep(2000);
        Console.WriteLine($"Pay with (1 or 2): {paymentType}");
        
        Thread.Sleep(2000);
        Console.WriteLine($"Total: {totalBeforeDiscount}");

        if (totalBeforeDiscount > 500)
        {
            discountAmount = totalBeforeDiscount * 0.1m;
            totalAfterDiscount = totalBeforeDiscount - discountAmount;

        }
        else
        {
            discountAmount = totalBeforeDiscount * 0m;
            totalAfterDiscount = totalBeforeDiscount - discountAmount;
        }
        Thread.Sleep(2000);
        Console.WriteLine($"Discount: {discountAmount}");
        
        Thread.Sleep(2000);
        Console.WriteLine($"To Pay: {totalAfterDiscount}");

        switch (paymentType)
        {
            case 1:
                Thread.Sleep(2000);
                Console.WriteLine("Payment: Cash");
                break;
            case 2:
                Thread.Sleep(2000);
                Console.WriteLine("Payment: Card");
                break;
            default:
                Thread.Sleep(2000);
                Console.WriteLine("Payment: Invalid Payment type!");
                break;
        }

    }
}




        

            
   





