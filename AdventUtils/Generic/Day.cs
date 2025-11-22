namespace AdventUtils.Generic;

public abstract class Day
{
    private int _day;
    protected List<String> inputList;

    public Day(int dayNumber)
    {
        _day = dayNumber;
        string inputPath = $"G:\\Salvatore\\RiderProjects\\AdventOfCode2024\\AdventOfCode\\Input\\input{_day:00}.txt";
        inputList = global::AdventUtils.AdventUtils.GetInput(inputPath);
    }
}