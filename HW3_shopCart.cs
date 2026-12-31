public class HW3_shopCart
{


    public static void Run()
    {

        int count = -1;
        int productType = 0;
        decimal totalBeforeDiscount = 0m;
        decimal totalToPay = 0m;
        decimal discount = 0m;
        decimal breadTotal = 0m;
        int breadQuantity = 0;
        decimal milkTotal = 0m;
        int milkQuantity = 0;
        decimal sugarTotal = 0m;
        int sugarQuantity = 0;

        Thread.Sleep(2000);
        Console.WriteLine("*****Welcome to Amid Shop*****");
        Thread.Sleep(2000);
        Console.WriteLine("Our Products:\nBread-1\nMilk-2\nSugar-3");

        while(count != 0)
        {
            Console.Write("\nProduct:");
            productType = int.Parse(Console.ReadLine());

            Console.Write("Count:");
            count = int.Parse(Console.ReadLine());

            switch (productType)
            {
                case 1:
                    breadQuantity += count;
                    breadTotal = 3.5m * breadQuantity;
                    Console.WriteLine($"Bread: ${breadTotal}");

                    break;
                case 2:
                    milkQuantity += count;
                    milkTotal = 12m * milkQuantity;
                    Console.WriteLine($"Milk: ${milkTotal}");
                    break;
                case 3:
                    sugarQuantity += count;
                    sugarTotal = 15m * sugarQuantity;
                    Console.WriteLine($"Sugar: ${sugarTotal}");
                    break;
                default:
                    Console.WriteLine("Wrong product!");
                    break;
            }
        }
        totalBeforeDiscount = breadTotal + milkTotal + sugarTotal;
        
        if(totalBeforeDiscount > 100)
        {
            discount = totalBeforeDiscount * 0.1m;
            totalToPay = totalBeforeDiscount - discount;
        }

        else
        {
            totalToPay = totalBeforeDiscount;
        }
        Thread.Sleep(2000);
        Console.WriteLine($"Total: ${totalBeforeDiscount}");
        Thread.Sleep(2000);
        Console.WriteLine($"Discount: ${discount}");
        Thread.Sleep(2000);
        Console.WriteLine($"To Pay: ${totalToPay}");

        Thread.Sleep(2000);
        Console.WriteLine($"Thanks for purchase! AMID");

    }
}