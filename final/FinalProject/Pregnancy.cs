abstract class Pregnancy : Female
{

    private float _exCals;
    private float _exCarbs;
    private float _exProt;
    private float _exFats;
    public Pregnancy(float height, float weight, string gender, int age, bool pregnant, float exCals, float exCarbs, float exProt, float exFats)
    : base(height, weight, gender, age, pregnant)
    {
    }
    public override double CalcCals()
    {
        return base.CalcCals() + _exCals;
    }

    public override double CalcCarbs(double Calories)
    {
        return base.CalcCarbs(Calories) + _exCarbs;
    }

    public override double CalcProt(double Calories)
    {
        return base.CalcProt(Calories) + _exProt;
    }

    public override double CalcFats(double Calories)
    {
        return base.CalcFats(Calories) + _exFats;
    }
    protected virtual string DisplayExtra()
    {
        return "During pregnancy, certain nutrients should be watched more carefully. In the ";
    }
    protected string DisplayEnd()
    {
        return "but you need to focus on nutrient dense foods. You need more vitamins and minerals now than you usually do.";
    }

    public void ShowExtra()
    {
        Console.WriteLine(DisplayExtra());
        Spinner(12);
    }
}