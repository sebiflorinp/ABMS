namespace Domain.Conditions.FieldComparison;

public class Evaluator : IEvaluator
{
    public ComparisonOperation Comparison { get; set; }
    public object FirstValue { get; set; }
    public object SecondValue { get; set; }

    public Evaluator(ComparisonOperation comparison, object firstValue, object secondValue)
    {
        Comparison = comparison;
        FirstValue = firstValue;
        SecondValue = secondValue;
    }
    
    public bool Evaluate()
    {
        if (FirstValue is int fi && SecondValue is int si)
            return CompareNumbers(fi, si);

        if (FirstValue is int fii && SecondValue is string sss)
            return CompareNumbers(fii, Int32.Parse(sss));

        if (FirstValue is string fis && SecondValue is int sii)
            return CompareNumbers(Int32.Parse(fis), sii);

        if (FirstValue is double fd && SecondValue is double sd)
            return CompareNumbers(fd, sd);

        if (FirstValue is bool fb && SecondValue is bool sb)
            return CompareBools(fb, sb);

        if (FirstValue is string fs && SecondValue is string ss)
            return CompareStrings(fs, ss);

        return false; 
    }


    private bool CompareNumbers(int firstInt, int secondInt)
    {
        switch (Comparison)
        {
            case ComparisonOperation.Equal:
                return firstInt == secondInt;
            case ComparisonOperation.NotEqual:
                return firstInt != secondInt;
            case ComparisonOperation.GreaterThan:
                return firstInt > secondInt;
            case ComparisonOperation.GreaterThanOrEqual:
                return firstInt >= secondInt;
            case ComparisonOperation.LessThan:
                return firstInt < secondInt;
            case ComparisonOperation.LessThanOrEqual:
                return firstInt <= secondInt;
            default:
                return false;
        }
    }

    private bool CompareNumbers(double firstDouble, double secondDouble)
    {
        double epsilon = 1e-10;
        switch (Comparison)
        {
            case ComparisonOperation.Equal:
                return Math.Abs(firstDouble - secondDouble) < epsilon;
            case ComparisonOperation.NotEqual:
                return Math.Abs(firstDouble - secondDouble) >= epsilon;
            case ComparisonOperation.GreaterThan:
                return firstDouble > secondDouble;
            case ComparisonOperation.GreaterThanOrEqual:
                return firstDouble >= secondDouble;
            case ComparisonOperation.LessThan:
                return firstDouble < secondDouble;
            case ComparisonOperation.LessThanOrEqual:
                return firstDouble <= secondDouble;
            default:
                return false;
        } 
    }

    private bool CompareStrings(string firstString, string secondString)
    {
        switch (Comparison)
        {
            case  ComparisonOperation.Equal:
                return firstString.Equals(secondString);
            case  ComparisonOperation.NotEqual:
                return !firstString.Equals(secondString);
            default:
                return false;
        }
    }

    private bool CompareBools(bool firstBool, bool secondBool)
    {
        switch (Comparison)
        {
            case ComparisonOperation.Equal:
                return firstBool == secondBool;
            case ComparisonOperation.NotEqual:
                return firstBool != secondBool;
            default:
                return false;
        }
    }
}