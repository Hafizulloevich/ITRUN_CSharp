using System.ComponentModel.Design;
using System.Threading;

public class L2_calculator
{
    public static void Run()
    {
        double firstNumber = 0;
        double secondNumber = 0;

        Thread.Sleep(2000);
        Console.WriteLine($"******** Welcome to Calculator*******");
        Thread.Sleep(2000);


        
            Console.Write("First number: ");
            firstNumber = double.Parse(Console.ReadLine()!);
            Thread.Sleep(2000);

            Console.Write("Sign number: ");
            string sign = Console.ReadLine();
            Thread.Sleep(2000);

            Console.Write("Second number: ");
            secondNumber = double.Parse(Console.ReadLine()!);
        if (sign == "/" && secondNumber == 0)
        {
            Console.WriteLine("You can't divide by zero!");
        }
        else
        {
            switch (sign)
            {
                case "+":
                    Console.WriteLine(secondNumber + firstNumber);
                    break;
                case "-":
                    Console.WriteLine(firstNumber - secondNumber);
                    break;
                case "*":
                    Console.WriteLine(firstNumber * secondNumber);
                    break;
                case "/":
                    Console.WriteLine(firstNumber / secondNumber);
                    break;
                default:
                    Console.WriteLine("There are only these signs available: +, -, *, /");
                    break;
            }



        }
    }

 }

            
   





