class Menu
{
    private int _userInput;

    public int RunMenu()
    {
        Console.WriteLine("");
        _userInput = int.Parse(Console.ReadLine());

        return _userInput;
    }
}