namespace AdventUtils;

public static class AdventUtils
{
    public static List<String> GetInput(string path)
    {
        var listToReturn = File.OpenText(path).ReadToEnd().Split("\n").ToList();
        return listToReturn[..^1];
    }
}