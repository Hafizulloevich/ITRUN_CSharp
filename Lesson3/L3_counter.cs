using System.ComponentModel.Design;
using System.Threading;
public class L3_counter
{
    public static void Run()
    {
        decimal total = 0m;
        int items = 0;
        string code = "";

        while(code != "0")
        {
            Console.Write("Scan: ");
            code = Console.ReadLine();

            if(code == "111")
            {
                total += 3.5m;
                items++;

            }
            else if(code == "222"){
                total += 12m;
                items++;
            }
            else 
            {
                Console.WriteLine("The code not found!");
            }
        }

        Console.WriteLine($"The total: {total}");
        Console.WriteLine($"Number of items: {items}");

    }

}

            
   





