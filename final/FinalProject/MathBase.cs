using System.Diagnostics;
using System.Globalization;

abstract class MathBase
{
    private float _height;
    private float _weight;
    private string _gender;
    private int _age;
    private bool _pregnant;
    private float _bmi;
    private string _bmiCategory;
    protected double _carbs;
    private double _fats;
    protected double _protein;

    public MathBase(float height, float weight, string gender, int age, bool pregnant)
    {
        _height = height;
        _weight = weight;
        _gender = gender;
        _age = age;
        _pregnant = pregnant;
    }

    public static (string gender, int age, float height, float weight, bool pregnant, int trimester) InitialData()
    {
        Console.WriteLine("What is your gender ('m' or 'f')?");
        string gender = Console.ReadLine();
        Console.WriteLine("What is your age in years? ");
        int age = int.Parse(Console.ReadLine());
        Console.WriteLine("What is your height in inches?");
        float height = float.Parse(Console.ReadLine());
        bool pregnant = false;
        int trimester = 0;
        if (gender == "f")
        {
            Console.WriteLine("Are you currently pregnant? (true or false)");
            pregnant = bool.Parse(Console.ReadLine());
        }
        else
        {
            pregnant = false;
        }
        float weight;
        if (pregnant == true)
        {
            Console.WriteLine("What trimester are you in (1, 2, or 3)? ");
            trimester = int.Parse(Console.ReadLine());
            Console.WriteLine("What was your weight before pregnancy, in pounds?");
            weight = float.Parse(Console.ReadLine());
        }
        else
        {
            Console.WriteLine("What is your weight in pounds?");
            weight = float.Parse(Console.ReadLine());
        }
        Console.Clear();
        Console.Write("Thank you! ");
        Spinner(5);

        return (gender, age, height, weight, pregnant, trimester);
    }

    public float BMI(float _height, float _weight)
    {
        _bmi = (_weight * 703) / (_height * _height);
        return _bmi;
    }

    public string BMIType(float bmi)
    {
        if (bmi < 18.5)
        {
            _bmiCategory = "Underweight";
        }
        else if (bmi >= 18.5 && bmi < 24.99999999999999)
        {
            _bmiCategory = "Normal";
        } 
        else if (bmi >= 25 && bmi < 29.9999999999999)
        {
            _bmiCategory = "Overweight";
        }
        else
        {
            _bmiCategory = "Obese";
        }

        return _bmiCategory;
    }

    public abstract double CalcCals();
    public virtual double CalcCarbs(double Calories)
    {
        _carbs = Calories * .5;
        return _carbs;
    }
    public virtual double CalcFats(double Calories)
    {
        _fats = Calories * .3;
        return _fats;
    }
    public virtual double CalcProt(double Calories)
    {
        _protein = Calories * .2;
        return _protein;
    }

    public static void Spinner(int seconds)
    {
        Console.CursorVisible = false;
        DateTime endtime = DateTime.Now.AddSeconds(seconds);
        while (DateTime.Now < endtime)
        {
            Console.Write("\\");
            Thread.Sleep(200);
            Console.Write("\b");
            Console.Write("|");
            Thread.Sleep(200);
            Console.Write("\b");
            Console.Write("/");
            Thread.Sleep(200);
            Console.Write("\b");
            Console.Write("-");
            Thread.Sleep(200);
            Console.Write("\b");
        }
        Console.CursorVisible = true;
    }
}