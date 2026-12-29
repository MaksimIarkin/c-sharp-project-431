using System;
class Menu
{
    public static void Main()
    {
        
        Console.WriteLine("Please enter the game number and press Enter.");
        Console.WriteLine("1 - Greet");
        Console.WriteLine("2 - Even");
        Console.WriteLine("0 - Exit");
        Console.Write("Your choice: ");
        var choice = Console.ReadLine();
        Console.WriteLine("");
            if(choice == "0")
        {
            Console.WriteLine("See you again!");
        }
            if(choice == "1")
        {
            Cli.Greet();
        }
            else if(choice == "2")
        {
            Even.checkParity();
        }


    }
}