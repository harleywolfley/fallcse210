abstract class Pregnancy
{
    private int _trimester;
    protected string _extraNutr;
    protected virtual string DisplayExtra()
    {
        return "During pregnancy, certain nutrients should be watched more carefully. For the trimester you're in, ";
    }
}