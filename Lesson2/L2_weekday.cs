using System.ComponentModel.Design;
using System.Threading;

public class L2_weekday
{
    public static void Run()
    {
        string[] dayOrder = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];
 

        Thread.Sleep(2000);
        Console.WriteLine($"******** Welcome to Weekday Count Analyzer*******");
        Thread.Sleep(2000);
        int day = 0;

        while (day <= 0 || day > 7)
        {
            Console.Write("Day number: ");
            day = int.Parse(Console.ReadLine()!);
            switch (day)
            {
                case 1:
                    Console.WriteLine(dayOrder[0]);
                    break;
                case 2:
                    Console.WriteLine(dayOrder[1]);
                    break;
                case 3:
                    Console.WriteLine(dayOrder[2]);
                    break;
                case 4:
                    Console.WriteLine(dayOrder[3]);
                    break;
                case 5:
                    Console.WriteLine(dayOrder[4]);
                    break;
                case 6:
                    Console.WriteLine(dayOrder[5]);
                    break;
                case 7:
                    Console.WriteLine(dayOrder[6]);
                    break;
                default:
                    Console.WriteLine("There are only 7 days in the week (1 to 7)!");
                    break;
            }
        }
        


    }

 }

            
   





