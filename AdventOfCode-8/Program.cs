using AdventOfCodeShared;

string GeneratePassword(int start1, int length1, string s)
{
	var minSize = (start1 + length1) - 1;
	Span<char> password = new char[minSize];
	s.AsSpan().CopyTo(password[..s.Length]);
	var index = 0;
	var copyLength = 1;
	var end = s.Length;
	while (end < minSize)
	{
		var slice = password.Slice(index, copyLength);
		for (var i = slice.Length - 1; i >= 0; i--)
		{
			var c = slice[i];
			password[end] = c;
			end++;
			if(end >= minSize) break;
		}

		index++;
		copyLength++;
	}
	return password.Slice(start1 - 1, length1).ToString();
}

string SolvePuzzleOne(string[] input)
{
	var inputs = new Dictionary<string, string>();
	foreach (var line in input)
	{
		var segments = line.ToLowerInvariant().Split(": ");
		if(segments.Length != 2) continue;
		inputs.Add(segments[0], segments[1]);
	}
	var seed = inputs["seed"];
	var start = int.Parse(inputs["password start"]);
	var length = int.Parse(inputs["password length"]);
	return GeneratePassword(start, length, seed);
}

char GetPasswordCharacter(ReadOnlySpan<char> seed, long index)
{
	if (index < seed.Length) return seed[(int)index];

	var offset = index - seed.Length;
	var block = (long)((Math.Sqrt(8d * offset + 1) - 1) / 2);
	while (block * (block + 1) / 2 > offset) block--;
	while ((block + 1) * (block + 2) / 2 <= offset) block++;

	var positionInBlock = offset - block * (block + 1) / 2;
	var sourceIndex = 2 * block - positionInBlock;
	return sourceIndex >= index ? '\0' : GetPasswordCharacter(seed, sourceIndex);
}

ReadOnlySpan<char> GetPasswordCharacters(ReadOnlySpan<char> seed, long start, int length)
{
	var span = new char[length];
	for (var i = 0; i < span.Length; i++) span[i] = GetPasswordCharacter(seed, start + i);
	return span;
}

string SolvePuzzleTwo(string[] input)
{
	var inputs = new Dictionary<string, string>();
	foreach (var line in input)
	{
		var segments = line.ToLowerInvariant().Split(": ");
		if(segments.Length != 2) continue;
		inputs.Add(segments[0], segments[1]);
	}
	var seed = inputs["seed"];
	var start = 100000000000000L + int.Parse(inputs["password start"]) ;
	var length = int.Parse(inputs["password length"]);
	return GetPasswordCharacters(seed, start - 1, length).ToString();
}

var input = await AdventOfCode.GetInputLinesAsync();
AdventOfCode.FirstSolution(SolvePuzzleOne(input));
AdventOfCode.SecondSolution(SolvePuzzleTwo(input));