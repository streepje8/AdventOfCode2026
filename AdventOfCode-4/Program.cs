using AdventOfCodeShared;

IEnumerable<char[]> GetAllCombinations(char[] chars, int length)
{
	var charsetSize = chars.Length;
	var charIndexes = new int[length];
	var output = new char[length];

	while (charIndexes[^1] < charsetSize)
	{
		for (var i = 0; i < length; i++)
		{
			output[i] = chars[charIndexes[i]];
		}
		yield return output;
		for (var j = 0; j < charIndexes.Length; j++)
		{
			charIndexes[j]++;
			if(charIndexes[j] >= charsetSize)
			{
				charIndexes[j] = 0;
				if (j == charIndexes.Length - 1) yield break;
				continue;
			}
			break;
		}
	}
}

bool IsValidInput(ReadOnlySpan<char> input, ReadOnlySpan<char> expectedOutput)
{
	for (var i = 0; i < expectedOutput.Length; i++)
	{
		if(expectedOutput[i] == '?') continue;
		if (input[i % input.Length] != expectedOutput[i]) return false;
	}
	return true;
}

bool IsAllQuestionMarks(ReadOnlySpan<char> input)
{
	foreach (var c in input)
	{
		if (c != '?') return false;
	}
	return true;
}

int GetRequiredInstructionsBruteForced(string input)
{
	if (IsAllQuestionMarks(input)) return 1;
	var charset = input.Where(c => c != '?').Distinct().ToArray();
	var minLength = charset.Length;
	var maxLength = input.Length;
	for (var length = minLength; length < maxLength; length++)
	{
		foreach (var combination in GetAllCombinations(charset, length))
		{
			if (!IsValidInput(combination, input)) continue;
			return length;
		}
	}
	return maxLength;
}

int GetRequiredInstructions(string input)
{
	outer: for (var length = 1; length < input.Length; length++)
	{
		var code = new char[length];
		for (var i = 0; i < input.Length; i++)
		{
			if(input[i] == '?') continue;
			if (code[i % length] == '\0')
			{
				code[i % length] = input[i];
				continue;
			}
			if(code[i % length] == input[i]) continue;
			continue outer;
		}
		return length;
	}
	return input.Length;
}


int SolvePuzzleOne(string[] inputs)
{
	var total = 0;
	foreach (var input in inputs)
	{
		total += GetRequiredInstructionsBruteForced(input);
	}
	return total;
}

int SolvePuzzleTwo(string input) => GetRequiredInstructions(input);

var inputFile = await AdventOfCode.GetInputLinesAsync();
var inputText = await AdventOfCode.GetInputAsync();
AdventOfCode.FirstSolution(SolvePuzzleOne(inputFile));
AdventOfCode.SecondSolution(SolvePuzzleTwo(inputText.ReplaceLineEndings(string.Empty)));