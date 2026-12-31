public class L3_numberGuessing
{


    public static void Run()
    {

        int secret = Random.Shared.Next(1, 101);
        int guess = 0;

        while (guess != secret)
        {
            Console.Write("Your number: ");
            guess = int.Parse(Console.ReadLine());

            // Bigger, Smaller or You win?
            if(guess > secret)
            {
                Console.WriteLine("Your guess is bigger!");
            }

            else if(guess < secret)
            {
                Console.WriteLine("Your guess is smaller");
            }
        }
        Console.WriteLine("You win!");
    }

}
