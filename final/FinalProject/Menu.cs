class Menu
{
    private int _userInput;

    public int RunMenu()
    {
        Console.WriteLine("1. Calculate BMI");
        Console.WriteLine("2. Total Calorie Needs");
        Console.WriteLine("3. Carbohydrates");
        Console.WriteLine("4. Protein");
        Console.WriteLine("5. Fats");
        Console.WriteLine("6. Personal Details");
        Console.WriteLine("7. Quit");
        Console.Write("> ");
        _userInput = int.Parse(Console.ReadLine());
        

        return _userInput;
    }
}