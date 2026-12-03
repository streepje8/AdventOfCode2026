namespace AdventOfCodeShared;

public static class AdventOfCode
{
	public static async Task<string> GetInputAsync()
	{
		var input = await File.ReadAllTextAsync("input.txt");
		return input.Trim();
	}
	
	public static async Task<string[]> GetInputLinesAsync()
	{
		var input = await File.ReadAllLinesAsync("input.txt");
		return input;
	}

	public static void FirstSolution(object solution)
	{
		Console.WriteLine($"The first puzzle solution is {solution}");
	}
	
	public static void SecondSolution(object solution)
	{
		Console.WriteLine($"The second puzzle solution is {solution}");
	}
}