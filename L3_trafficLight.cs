public class L3_trafficLight{


    public static void Run()
    {

        Console.Write("Light (1, 2 or 3): ");
        Light light = (Light)int.Parse(Console.ReadLine());

        switch (light)
        {
            case Light.Red:
                Console.WriteLine("Stop");
                break;
            // write the rest here
            case Light.Yellow:
                Console.WriteLine("Wait");
                break;
            case Light.Green:
                Console.WriteLine("Go");
                break;
            default:
                Console.WriteLine("Wrong light");
                break;
        }
    }
enum Light { Red = 1, Yellow = 2, Green = 3 }

}