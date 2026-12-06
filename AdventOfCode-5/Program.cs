using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Data;
using System.Globalization;
using System.Numerics;
using System.Runtime.InteropServices.JavaScript;
using AdventOfCodeShared;

var limit_inputs_to_four_digits = false;

IEnumerable<Instruction> ParseInstructions(string program)
{
	var position = 0;
	var current = () => position < program.Length ? program[position] : '\0';
	var next = () => { position++; };
	var expect = (ReadOnlySpan<char> seq) =>
	{
		foreach (var c in seq)
		{
			if(current() != c) throw new Exception($"Failed to parse: expected {seq} but got {program.Substring(position, seq.Length)}");
			next();
		}
	};
	var parseLiteral = () =>
	{
		var start = position;
		while (char.IsDigit(current())) next();
		var end = position - 1;
		return new LiteralExpression(new TextSpan(start, end));
	};
	var parseMultiplyExpression = () =>
	{
		next();
		var lit = parseLiteral();
		return new MultiplyExpression(lit);
	};
	var parseDivideExpression = () =>
	{
		next();
		var lit = parseLiteral();
		return new DivideExpression(lit);
	};
	var parseOctExpression = () => { expect("oct"); return new OctExpression(); };
	var parseBkspExpression = () => { expect("bksp"); return new BkspExpression(); };
	Func<Expression> parseExpression = () =>
	{
		if(current() == '*') return parseMultiplyExpression();
		if(current() == '/') return parseDivideExpression();
		if(current() == 'o') return parseOctExpression();
		if(current() == 'b') return parseBkspExpression();

		var lit = parseLiteral();
		if (current() != '-') return lit;
		expect("->");
		var secondLit = parseLiteral();
		return new ReplaceExpression(lit, secondLit);
	};
	var parseInstruction = () =>
	{
		next();
		var start = position;
		var expression = parseExpression();
		var end = position - 1;
		next();
		return new Instruction(expression, new TextSpan(start, end));
	};
	
	while (current() != '\0')
	{
		if (current() == '[')
		{
			yield return parseInstruction();
			continue;
		}

		if (char.IsWhiteSpace(current()))
		{
			next();
			continue;
		}
		
		Console.WriteLine($"Bad token {current()}");
		next();
	}
}

int ExecuteProgram(string source, IEnumerable<Instruction> program)
{
	var state = 0;
	var stringToState = (ReadOnlySpan<char> str) =>
	{
		if (limit_inputs_to_four_digits && str.Length > 4) return;
		state = int.Parse(str.ToString(), CultureInfo.InvariantCulture);
	};
	var stateAsString = () => (ReadOnlySpan<char>)state.ToString(CultureInfo.InvariantCulture);
	var parseLitToInt = (LiteralExpression lit) => int.Parse(lit.Span.Text(source), CultureInfo.InvariantCulture);
	foreach (var instruction in program)
	{
		switch (instruction.Expression)
		{
			case BkspExpression:
			{
				if (state < 10)
				{
					state = 0;
					continue;
				}
				var stateString = stateAsString();
				stringToState(stateString[..^1]);
				continue;
			}
			case DivideExpression divideExpression:
			{
				var divisor = parseLitToInt(divideExpression.Literal);
				state /= divisor;
				continue;
			}
			case MultiplyExpression multiplyExpression:
			{
				var multiplier = parseLitToInt(multiplyExpression.Literal);
				var result = state * multiplier;
				if (!(limit_inputs_to_four_digits && result > 9999)) state = result;
				continue;
			}
			case LiteralExpression literalExpression:
			{
				if(state == 0)
				{
					state = parseLitToInt(literalExpression);
					continue;
				}
				stringToState(string.Concat(stateAsString(), literalExpression.Span.Text(source)));
				continue;
			}
			case ReplaceExpression replaceExpression:
			{
				//Bad memory allocations but i'm too lazy to fix it
				stringToState(stateAsString().ToString().Replace(replaceExpression.A.Span.Text(source).ToString(), replaceExpression.B.Span.Text(source).ToString()));
				continue;
			}
			case OctExpression:
			{
				if(state < 8) continue;
				stringToState(Convert.ToString(state, 8));
				continue;
			}
			default: throw new InvalidExpressionException();
		}
	}
	return state;
}

IEnumerable<string> GetAllPrograms(string[] instructions, int length)
{
	var instructionSetSize = instructions.Length;
	var instructionIndexes = new int[length];
	var output = new string[length];

	while (instructionIndexes[^1] < instructionSetSize)
	{
		for (var i = 0; i < length; i++)
		{
			output[i] = instructions[instructionIndexes[i]];
		}
		yield return string.Concat(output);
		for (var j = 0; j < instructionIndexes.Length; j++)
		{
			instructionIndexes[j]++;
			if(instructionIndexes[j] >= instructionSetSize)
			{
				instructionIndexes[j] = 0;
				if (j == instructionIndexes.Length - 1) yield break;
				continue;
			}
			break;
		}
	}
}

IEnumerable<int> GetAllPossibleOutputs(string instructions)
{
	var instructionSet = instructions.Split(" ");
	foreach (var program in GetAllPrograms(instructionSet, 3)) yield return ExecuteProgram(program, ParseInstructions(program));
}

int SolvePuzzleOne(string input)
{
	limit_inputs_to_four_digits = false;
	return GetAllPossibleOutputs(input).Distinct().Sum();
}

int SolvePuzzleTwo(string input)
{
	limit_inputs_to_four_digits = true;
	var instructions = ParseInstructions(input).ToImmutableArray();
	var reachable = new HashSet<int>();
	var nodes = new List<SearchNode>();
	var program = new List<Instruction>();

	SearchNode(-1);
	for (var i = 0; i < nodes.Count; i++) SearchNode(i);
	return reachable.Sum();

	void SearchNode(int node)
	{
		program.Clear();
		for (var i = node; i >= 0; i = nodes[i].Parent) program.Add(nodes[i].Instruction);
		program.Reverse();

		foreach (var instruction in instructions)
		{
			program.Add(instruction);
			if (reachable.Add(ExecuteProgram(input, program))) nodes.Add(new SearchNode(node, instruction));
			program.RemoveAt(program.Count - 1);
		}
	}
}

var input = await AdventOfCode.GetInputAsync();
AdventOfCode.FirstSolution(SolvePuzzleOne(input));
AdventOfCode.SecondSolution(SolvePuzzleTwo(input));
