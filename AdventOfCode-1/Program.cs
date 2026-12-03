using AdventOfCodeShared;

int SolvePuzzleOne(string[] inputs)
{
	var counts = new Dictionary<int, int>();
	foreach (var input in inputs)
	{
		if (!int.TryParse(input, out var number)) continue;
		counts[number] = counts.GetValueOrDefault(number) + 1;
	}

	var result = counts.OrderByDescending(x => x.Value).Take(3).Aggregate(1, (accumulator, value) => accumulator * value.Key);
	return result;
}

int SolvePuzzleTwo(string[] inputs)
{
	var counts = new Dictionary<int, int>();
	foreach (var input in inputs)
	{
		if (!int.TryParse(input, out var number)) continue;
		counts[number] = counts.GetValueOrDefault(number) + 1;
	}

	var result = counts.OrderBy(x => x.Value).Take(3).Aggregate(1, (accumulator, value) => accumulator * value.Key);
	return result;
}

var inputFile = await AdventOfCode.GetInputLinesAsync();
AdventOfCode.FirstSolution(SolvePuzzleOne(inputFile));
AdventOfCode.SecondSolution(SolvePuzzleTwo(inputFile));
