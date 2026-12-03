void SolutionOne(string[] inputs)
{
	var counts = new Dictionary<int, int>();
	foreach (var input in inputs)
	{
		if (!int.TryParse(input, out var number)) continue;
		counts[number] = counts.GetValueOrDefault(number) + 1;
	}

	var result = counts.OrderByDescending(x => x.Value).Take(3).Aggregate(1, (accumulator, value) => accumulator * value.Key);
	Console.WriteLine($"The answer to the first puzzle is: {result}");
}

void SolutionTwo(string[] inputs)
{
	var counts = new Dictionary<int, int>();
	foreach (var input in inputs)
	{
		if (!int.TryParse(input, out var number)) continue;
		counts[number] = counts.GetValueOrDefault(number) + 1;
	}

	var result = counts.OrderBy(x => x.Value).Take(3).Aggregate(1, (accumulator, value) => accumulator * value.Key);
	Console.WriteLine($"The answer to the second puzzle is: {result}");
}

var inputFile = await File.ReadAllLinesAsync("./input.txt");
SolutionOne(inputFile);
SolutionTwo(inputFile);
