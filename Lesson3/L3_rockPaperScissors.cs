public class L3_rockPaperScissors
{


    public static void Run()
    {

        Console.Write("1 rock, 2 paper, 3 scissors: ");
        Move you = (Move)int.Parse(Console.ReadLine());
        Move pc = (Move)Random.Shared.Next(1, 4);

        Console.WriteLine($"You: {you}");
        Console.WriteLine($"Computer: {pc}");

        if (you == pc)
        {
            Console.WriteLine("Draw");
        }

        else if(you == Move.Rock && pc == Move.Paper || you == Move.Paper && pc ==Move.Scissors || you==Move.Scissors && pc==Move.Rock)
        {
            Console.WriteLine("You Lost");
        }

        else
        {
            Console.WriteLine("You Won");
        }
    }
// when do you win? use && and ||

enum Move { Rock = 1, Paper = 2, Scissors = 3 }

}
