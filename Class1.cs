using System;

public class Test
{
    public int Mid;
    public int Fimal;

    public double GetAvg()
    {
        return (Mid + Fimal) / 2.0;
    }

    public void SetGrade(int m, int f)
    {
        Mid = m;
        Fimal = f;

    }
}
