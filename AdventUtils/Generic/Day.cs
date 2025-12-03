namespace AdventUtils.Generic;

public abstract class Day
{
    private int _day;
    protected List<String> inputList;

    public Day(int dayNumber, string path)
    {
        _day = dayNumber;
        string inputPath = path + $"input{_day:00}.txt";
        inputList = global::AdventUtils.AdventUtils.GetInput(inputPath);
    }
}