using System.Diagnostics;

abstract class MathBase
{
    private float _height;
    private float _weight;
    private string _gender;
    private float _bmi;
    private int _totalCal;
    private int _carbs;
    private int _fats;
    protected int _protein;

    public MathBase(float height, float weight, string gender)
    {
        _height = height;
        _weight = weight;
        _gender = gender;
    }

    public void InitialData()
    {
        Console.WriteLine("What is your height in inches?");
        
    }

    public float BMI(float _height, float _weight)
    {
        _bmi = _height / _weight;
        return _bmi;
    }
}