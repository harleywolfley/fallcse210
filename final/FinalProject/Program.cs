using System;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Menu myMenu = new Menu();

        Console.WriteLine("What is your height in inches?");
        float height = float.Parse(Console.ReadLine());
        Console.WriteLine("What is your weight in pounds?");
        float weight = float.Parse(Console.ReadLine());
        Console.WriteLine("What is your gender ('m' or 'f')?");
        string gender = Console.ReadLine();

        MathBase person;

        if (gender == "m")
        {
            person = new Male(height, weight, gender);
        }
        else
        {
            person = new Female(height, weight, gender);
        }

        int _userInput = 0;

        while (_userInput < 6)
        {
            Console.Clear();
            _userInput = myMenu.RunMenu();
            switch (_userInput)
            {
                case 1:
                    break;
            }
        }
    }
}