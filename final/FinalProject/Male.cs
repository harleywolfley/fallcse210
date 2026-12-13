class Male : MathBase
{
    private double _totalCals;
    private string _gender;
    private float _height;
    private float _weight;
    private float _age;

    public Male(float height, float weight, string gender, int age, bool pregnant)
    : base(height, weight, gender, age, pregnant)
    {
        _gender = gender;
        _height = height;
        _weight = weight;
        _age = age;
    }

    public override double CalcCals()
    {
        _totalCals = 6.237 * _weight + 21.83 * _height - 6.875 * _age + 6.875;
        return _totalCals;
    }
}