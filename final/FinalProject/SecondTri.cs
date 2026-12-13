class SecondTri : Pregnancy
{
    private float _exCals;
    private float _exCarbs;
    private float _exProt;
    private float _exFats;
    public SecondTri(float height, float weight, string gender, int age, bool pregnant, float exCals, float exCarbs, float exProt, float exFats)
    : base(height, weight, gender, age, pregnant, exCals, exCarbs, exProt, exFats)
    {
        _exCals = exCals;
        _exCarbs = exCarbs;
        _exProt = exProt;
        _exFats = exFats;
    }

    protected override string DisplayExtra()
    {
        return $"{base.DisplayExtra()}second trimester, you need extra calories - {_exCals} more, {base.DisplayEnd()}";
    }
}