using System.Diagnostics;

abstract class MathBase
{
    private float _beforeMath;
    private float _afterMath;
    private float _height;
    private float _weight;
    private float _bmi;
    private int _totalCal;
    private int _carbs;
    private int _fats;
    protected int _protein;

    public float BMI(float _height, float _weight)
    {
        _bmi = _height / _weight;
        return _bmi;
    }
}