using System.Collections.Immutable;
using System.Globalization;

public abstract class Node
{
	public string Identifier { get; }
	public bool Bound { get; private set; } = false;
	public List<Node> Parents { get; } = new List<Node>();
	
	public Node(string identifier)
	{
		Identifier = identifier;
	}
	
	public abstract IEnumerable<Node> Children();

	public Node Bind(NodeDatabase nodes)
	{
		if (Bound) return this;
		var bound = BindNode(nodes);
		Bound = true;
		return bound;
	}

	public abstract Node BindNode(NodeDatabase nodes);
	
	public abstract Coordinate Evaluate(NodeDatabase nodes);

	public static Node Parse(string line)
	{
		var parts = line.Split(" ");
		var identifier = parts[0];
		var op = parts[2];
		switch (op.ToLowerInvariant())
		{
			case "at":
			{
				var position = Coordinate.Parse(parts[3]);
				return new DefinedNode(identifier, position);
			}
			case "between":
			{
				var a = new UnboundNode(parts[3]);
				var b = new UnboundNode(parts[5]);
				return new InbetweenNode(identifier, a, b);
			}
			default:
			{
				var coords = parts[2].Split(",");
				var xOffset = int.Parse(coords[0]);
				var yOffset = int.Parse(coords[1]);
				var to = new UnboundNode(parts[4]);
				return new RelativeNode(identifier, xOffset, yOffset, to);
			}
		}
	}

	public void AddParent(Node node) => Parents.Add(node);
}

public class UnboundNode : Node
{
	public UnboundNode(string identifier) : base(identifier) { }
	public override IEnumerable<Node> Children() { yield break; }

	public override Node BindNode(NodeDatabase nodes) => nodes.Resolve(this).Bind(nodes);
	public override Coordinate Evaluate(NodeDatabase nodes) => throw new Exception($"Cannot evalute node {Identifier}, note is still unbound");
}

public class DefinedNode : Node
{
	public Coordinate Position { get; }
	
	public DefinedNode(string identifier, Coordinate position) : base(identifier)
	{
		Position = position;
	}

	public override IEnumerable<Node> Children() { yield break; }

	public override Node BindNode(NodeDatabase nodes) => this;
	public override Coordinate Evaluate(NodeDatabase nodes) => Position;
}

public class RelativeNode : Node
{
	public int XOffset { get; }
	public int YOffset { get; }
	public Node RelativeTo { get; private set; }

	public RelativeNode(string identifier, int xOffset, int yOffset, Node relativeTo) : base(identifier)
	{
		XOffset = xOffset;
		YOffset = yOffset;
		RelativeTo = relativeTo;
	}

	public override IEnumerable<Node> Children()
	{
		yield return RelativeTo;
	}

	public override Node BindNode(NodeDatabase nodes)
	{
		RelativeTo = RelativeTo.Bind(nodes);
		RelativeTo.AddParent(this);
		return this;
	}

	public override Coordinate Evaluate(NodeDatabase nodes)
	{
		var basePos = RelativeTo.Evaluate(nodes);
		return basePos.Offset(XOffset, YOffset);
	}
}

public class InbetweenNode : Node
{
	public Node A { get; private set; }
	public Node B { get; private set; }
	
	public InbetweenNode(string identifier, Node a, Node b) : base(identifier)
	{
		A = a;
		B = b;
	}

	public override IEnumerable<Node> Children()
	{
		yield return A;
		yield return B;
	}

	public override Node BindNode(NodeDatabase nodes)
	{
		A = A.Bind(nodes);
		A.AddParent(this);
		B = B.Bind(nodes);
		B.AddParent(this);
		return this;
	}

	public override Coordinate Evaluate(NodeDatabase nodes)
	{
		var aPos = A.Evaluate(nodes);
		var bPos = B.Evaluate(nodes);
		return Coordinate.Inbetween(aPos, bPos);
	}
}

public class LeafNode : Node
{
	public LeafNode(string identifier) : base(identifier) {}
	public override IEnumerable<Node> Children() { yield break; }
	public override Node BindNode(NodeDatabase nodes) => this;

	public override Coordinate Evaluate(NodeDatabase nodes)
	{
		throw new NotImplementedException();
	}
}

public class NodeDatabase
{
	public Dictionary<string, Node> Nodes { get; } = new Dictionary<string, Node>();
	public void RegisterNode(string identifier, Node node)
	{
		Nodes[identifier] = node;
	}

	public Node Resolve(Node node)
	{
		if (node is not UnboundNode unbound) return node;
		if(Nodes.TryGetValue(unbound.Identifier, out var boundNode)) return boundNode;
		var leaf = new LeafNode(node.Identifier);
		RegisterNode(leaf.Identifier, leaf);
		return leaf;
	}

	public void BindAll()
	{
		var unboundTree = Nodes.Values.ToImmutableArray();
		foreach (var node in unboundTree) node.Bind(this);
	}

	public Node Bind(string identifier)
	{
		var unbound = new UnboundNode(identifier);
		return unbound.Bind(this);
	}
}

public struct Coordinate
{
	public int X { get; }
	public int Y { get; }
	public Coordinate(int x, int y)
	{
		X = x;
		Y = y;
	}

	public Coordinate Offset(int xOffset, int yOffset) => new Coordinate(X + xOffset, Y + yOffset);
	public static Coordinate Inbetween(Coordinate a, Coordinate b) => new Coordinate((a.X + b.X) / 2, (a.Y + b.Y) / 2);

	public static Coordinate Parse(string part)
	{
		var parts = part.Split(",");
		return new Coordinate(int.Parse(parts[0]), int.Parse(parts[1]));
	}

	public override string ToString()
	{
		return $"{X.ToString(CultureInfo.InvariantCulture)},{Y.ToString(CultureInfo.InvariantCulture)}";
	}
}