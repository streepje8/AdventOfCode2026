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
	var xSolver = new LinearSolver();
	var ySolver = new LinearSolver();
	foreach (var line in input)
	{
		var parts = line.Split(" ");
		var identifier = parts[0];
		var op = parts[2];
		switch (op.ToLowerInvariant())
		{
			case "at":
			{
				var position = Coordinate.Parse(parts[3]);
				xSolver.GetVariable(identifier).Resolve(position.X);
				ySolver.GetVariable(identifier).Resolve(position.Y);
				continue;
			}
			case "between":
			{
				xSolver.AddExpression(new Expression(0,
					new Term(xSolver.GetVariable(identifier), 1),
					new Term(xSolver.GetVariable(parts[3]), -0.5f),
					new Term(xSolver.GetVariable(parts[5]), -0.5f)
				));
				ySolver.AddExpression(new Expression(0,
					new Term(ySolver.GetVariable(identifier), 1),
					new Term(ySolver.GetVariable(parts[3]), -0.5f),
					new Term(ySolver.GetVariable(parts[5]), -0.5f)
				));
				continue;
			}
			default:
			{
				var coords = parts[2].Split(",");
				xSolver.AddExpression(new Expression(int.Parse(coords[0]),
					new Term(xSolver.GetVariable(identifier), 1),
					new Term(xSolver.GetVariable(parts[4]), -1)));
				ySolver.AddExpression(new Expression(int.Parse(coords[1]),
					new Term(ySolver.GetVariable(identifier), 1),
					new Term(ySolver.GetVariable(parts[4]), -1)));
				continue;
			}
		}
	}
	xSolver.Solve();
	ySolver.Solve();
	return $"{xSolver.GetVariable("X").Value},{ySolver.GetVariable("X").Value}";
}

var inputs = await AdventOfCode.GetInputLinesAsync();
AdventOfCode.FirstSolution(SolvePuzzleOne(inputs));
AdventOfCode.SecondSolution(SolvePuzzleTwo(inputs));