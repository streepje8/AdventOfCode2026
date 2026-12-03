using System.Text;
using AdventOfCodeShared;

int GetProgramDistance(string program)
{
	Span<char> checkpoints = ['r', 'o', 'y', 'g', 'b', 'v'];
	var current = 0;
	var distance = 0;
	foreach (var waypoint in program)
	{
		do
		{
			current++;
			if (current >= checkpoints.Length) current -= checkpoints.Length;
			distance++;
		} while (checkpoints[current] != waypoint);
	}

	return distance;
}

Dictionary<char, int> GetInstructionCounts(string program)
{
	var dict = new Dictionary<char, int>() { {'r', 0}, {'o', 0}, {'y', 0}, {'g', 0}, {'b', 0}, {'v', 0} };
	foreach (var instruction in program) dict[instruction]++;
	return dict;
}

string GetLongestProgramWithInstructions(string program)
{
	var counts = GetInstructionCounts(program);
	var builder = new StringBuilder();
	Span<char> checkpoints = ['r', 'o', 'y', 'g', 'b', 'v'];
	var current = 0;
	while (builder.Length < program.Length)
	{
		while (counts[checkpoints[current]] < 1)
		{
			current--;
			if (current < 0) current += checkpoints.Length;
		}
		counts[checkpoints[current]]--;
		builder.Append(checkpoints[current]);
	}
	return builder.ToString();
}

int SolvePuzzleOne(string input)
{
	var distance = GetProgramDistance(input);
	return distance;
}

int SolvePuzzleTwo(string input)
{
	var longestProgram = GetLongestProgramWithInstructions(input);
	var longestDistance = GetProgramDistance(longestProgram);
	return longestDistance;
}

var inputFile = await AdventOfCode.GetInputAsync();
AdventOfCode.FirstSolution(SolvePuzzleOne(inputFile));
AdventOfCode.SecondSolution(SolvePuzzleTwo(inputFile));