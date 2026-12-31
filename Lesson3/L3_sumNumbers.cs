public class L3_sumNumbers
{


    public static void Run()
    {

        int sum = 0;
        int n = -1;

        while (n != 0)
        {
            Console.Write("Number: ");
            // read the number and add it to sum
            n = int.Parse(Console.ReadLine());
            sum += n;
        }

        // show the sum here
        Console.WriteLine($"Sum: {sum}");
    }

}
