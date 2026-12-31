public class L3_multTable
{


    public static void Run()
    {

        Console.Write("Number: ");
        int n = int.Parse(Console.ReadLine());

        // write the for loop here
        // one line looks like this: 7 x 1 = 7
        for (int i = 1; i <= 10; i++)
        {
            int result = n * i;
            Console.WriteLine($"{n} * {i} = {result}");

        }

    }
}