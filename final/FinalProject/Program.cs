using System;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Menu myMenu = new Menu();

        (string gender, int age, float height, float weight, bool pregnant, int trimester) = MathBase.InitialData();

        MathBase person;
        
        if (gender == "m")
        {
            person = new Male(height, weight, gender, age, pregnant);
        }
        else if (pregnant)
        {
            switch (trimester)
            {
                case 1: person = new FirstTri(height, weight, gender, age, pregnant, 0, 0, 0, 0); break;
                case 2: person = new SecondTri(height, weight, gender, age, pregnant, 340, 43, 17, 11); break;
                default: person = new ThirdTri(height, weight, gender, age, pregnant, 450, 57, 23, 15); break;
            }
        }
        else
        {
            person = new Female(height, weight, gender, age, pregnant);
        }

        double _totalCals = person.CalcCals();

        int _userInput = 0;

        while (_userInput < 7)
        {
            Console.Clear();
            _userInput = myMenu.RunMenu();
            switch (_userInput)
            {
                case 1:
                    float bmi = person.BMI(height, weight);
                    Console.WriteLine($"Your current BMI is: {bmi:F0} ");
                    string category = person.BMIType(bmi);
                    Console.Write($"Your BMI is in the {category} category. ");
                    MathBase.Spinner(4);
                    break;
                case 2:
                    Console.WriteLine($"Total Caloric Need: {_totalCals:N2} ");
                    if (person is Pregnancy preg)
                    {
                        preg.ShowExtra();
                    }
                    else
                    {
                        MathBase.Spinner(4);
                    }
                    break;
                case 3:
                    double _carbs = person.CalcCarbs(_totalCals);
                    Console.Write($"Total Carbohydrates Needed: {_carbs:N2} ");
                    MathBase.Spinner(4);
                    break;
                case 4:
                    double _protein = person.CalcProt(_totalCals);
                    Console.Write($"Total Protien Needed: {_protein:N2} ");
                    MathBase.Spinner(4);
                    break;
                case 5:
                    double _fats = person.CalcFats(_totalCals);
                    Console.Write($"Total Fats Needed: {_fats:N2} ");
                    MathBase.Spinner(4);
                    break;
                case 6:
                    Console.Write($"Gender: {gender}\nAge: {age}\nHeight: {height}\nWeight: {weight}\nPregnant: {pregnant}\n");
                    MathBase.Spinner(4);
                    break;
            }
        }
    }
}