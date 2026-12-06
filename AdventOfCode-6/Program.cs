using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using AdventOfCodeShared;

Graph ConstructGraph(string[] inputs)
{
	var nodes = new Dictionary<int, Node>();
	var edges = new List<Edge>();
	foreach (var input in inputs)
	{
		var nodeAndConnections = input.Split("-");
		var nodeID = int.Parse(nodeAndConnections[0], CultureInfo.InvariantCulture);
		var nodeConnections = nodeAndConnections[1].Split(",").Select(x => int.Parse(x, CultureInfo.InvariantCulture));
		if (!nodes.TryGetValue(nodeID, out var node))
		{
			node = new Node(nodeID);
			nodes[nodeID] = node;
		}
		foreach (var connection in nodeConnections)
		{
			if (!nodes.TryGetValue(connection, out var connectingNode))
			{
				connectingNode = new Node(connection);
				nodes[connection] = connectingNode;
			}

			var edge = new Edge(node, connectingNode);
			edges.Add(edge);
			node.Edges.Add(edge);
			connectingNode.Edges.Add(edge);
		}
	}
	return new Graph(nodes, edges);
}

int SolvePuzzleOne(string[] input)
{
	var graph = ConstructGraph(input);
	graph.CalculateEccentricities();
	return graph.Nodes.MinBy(x => x.Value.Eccentricity).Key;
}

Func<(float u, float v), (float x, float y)> CreateInterpolator((float U, float V, float coordU, float coordV) knownPointA, (float U, float V, float coordU, float coordV) knownPointB, (float U, float V, float coordU, float coordV) knownPointC)
{
	var deltaUB = knownPointB.U - knownPointA.U;
	var deltaVB = knownPointB.V - knownPointA.V;
	var deltaUC = knownPointC.U - knownPointA.U;
	var deltaVC = knownPointC.V - knownPointA.V;

	var determinant = deltaUB * deltaVC - deltaUC * deltaVB;
	if (determinant == 0) return coords => (float.NaN, float.NaN);

	return coords =>
	{
		var offsetU = coords.u - knownPointA.U;
		var offsetV = coords.v - knownPointA.V;
		var weightB = (offsetU * deltaVC - offsetV * deltaUC) / determinant;
		var weightC = (deltaUB * offsetV - deltaVB * offsetU) / determinant;

		return (knownPointA.coordU + weightB * (knownPointB.coordU - knownPointA.coordU) + weightC * (knownPointC.coordU - knownPointA.coordU),
			knownPointA.coordV + weightB * (knownPointB.coordV - knownPointA.coordV) + weightC * (knownPointC.coordV - knownPointA.coordV));
	};
}

string SolvePuzzleTwo(string[] input)
{
	var graph = ConstructGraph(input);
	graph.CalculateUVs();
	if(!(graph.TryGetByID(1, out var nodeOne) && graph.TryGetByID(2, out var nodeTwo) && graph.TryGetByID(3, out var nodeThree) && graph.TryGetByID(2026, out var nodeTwentyTwentySix))) return "??,??";
	var interpolator = CreateInterpolator((nodeOne.U, nodeOne.V, 47, 30), (nodeTwo.U, nodeTwo.V, 29, 59), (nodeThree.U, nodeThree.V, 56, 35));
	var result = interpolator((nodeTwentyTwentySix.U, nodeTwentyTwentySix.V));
	return $"{(int)result.x},{(int)result.y}";
}

var input = await AdventOfCode.GetInputLinesAsync();
AdventOfCode.FirstSolution(SolvePuzzleOne(input));
AdventOfCode.SecondSolution(SolvePuzzleTwo(input));

