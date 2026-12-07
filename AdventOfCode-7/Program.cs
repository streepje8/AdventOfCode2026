using AdventOfCodeShared;

string SolvePuzzleOne(string[] input)
{
	var database = new NodeDatabase();
	foreach (var line in input)
	{
		var node = Node.Parse(line);
		database.RegisterNode(node.Identifier,node);
	}
	database.BindAll();

	return database.Bind("SHOVEL").Evaluate(database).ToString();
}

string SolvePuzzleTwo(string[] input)
{
	//Put all the points into a system and solve for it, I don't know how to do that yet though.
	return "??,??";
}

var inputs = await AdventOfCode.GetInputLinesAsync();
AdventOfCode.FirstSolution(SolvePuzzleOne(inputs));
AdventOfCode.SecondSolution(SolvePuzzleTwo(inputs));