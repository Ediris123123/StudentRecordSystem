namespace StudentRecordSystem.Services;

public class WamCalculator
{
    public double CalculateWam(List<double> marks)
    {
        if (marks.Count == 0)
        {
            return 0;
        }

        double total = 0;

        foreach (double mark in marks)
        {
            total += mark;
        }

        return total / marks.Count;
    }
}