using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;

[DebuggerDisplay("Variable(Identifier = {Identifier}, Resolved = {Resolved}, Value = {Value})")]
public class Variable : IEquatable<Variable>
{
	public string Identifier { get; }
	public bool Resolved { get; private set; } = false;
	public float Value { get; private set; } = 0;
	
	public Variable(string identifier)
	{
		Identifier = identifier;
	}
	
	public void Resolve(float value)
	{
		Value = value;
		Resolved = true;
	}

	public bool Equals(Variable? other)
	{
		if (other is null) return false;
		if (ReferenceEquals(this, other)) return true;
		return Identifier == other.Identifier;
	}

	public override bool Equals(object? obj)
	{
		if (obj is null) return false;
		if (ReferenceEquals(this, obj)) return true;
		if (obj.GetType() != GetType()) return false;
		return Equals((Variable)obj);
	}

	public override int GetHashCode()
	{
		return Identifier.GetHashCode();
	}

	public static bool operator ==(Variable? left, Variable? right)
	{
		return Equals(left, right);
	}

	public static bool operator !=(Variable? left, Variable? right)
	{
		return !Equals(left, right);
	}
}

[DebuggerDisplay("Term(Variable = {Variable.Identifier}, Factor = {Factor})")]
public class Term
{
	public Variable Variable { get; }
	public float Factor { get; }
	public Term(Variable variable, float factor)
	{
		Variable = variable;
		Factor = factor;
	}
}

[DebuggerDisplay("Expression(Terms = {Terms.Count}, Constant = {Constant})")]
public class Expression
{
	private const float Epsilon = 1e-5f;

	//term1 + term2 + term3 etc = constant
	public List<Term> Terms { get; } = new List<Term>();
	public float Constant { get; private set; }

	public Expression(float constant, params Term[] terms)
	{
		Constant = constant;
		foreach (var term in terms) AddTerm(term.Variable, term.Factor);
	}

	public bool TrySolve()
	{
		for (var i = Terms.Count - 1; i >= 0; i--)
		{
			var term = Terms[i];
			if (!term.Variable.Resolved) continue;
			Constant -= term.Factor * term.Variable.Value;
			Terms.RemoveAt(i);
		}

		if (Terms.Count == 0) return true;
		if (Terms.Count > 1) return false;

		Terms[0].Variable.Resolve(Constant / Terms[0].Factor);
		Terms.Clear();
		return true;
	}

	public bool TryGetFactor(Variable variable, out float factor)
	{
		foreach (var term in Terms)
		{
			if (term.Variable != variable) continue;
			factor = term.Factor;
			return true;
		}
		factor = 0;
		return false;
	}

	public Expression Substitute(Expression pivot, Variable variable)
	{
		TryGetFactor(variable, out var factor);
		pivot.TryGetFactor(variable, out var pivotFactor);
		var scale = -factor / pivotFactor;

		var result = new Expression(Constant + scale * pivot.Constant);
		foreach (var term in Terms)
		{
			if (term.Variable != variable) result.AddTerm(term.Variable, term.Factor);
		}
		foreach (var term in pivot.Terms)
		{
			if (term.Variable != variable) result.AddTerm(term.Variable, scale * term.Factor);
		}
		return result;
	}

	private void AddTerm(Variable variable, float factor)
	{
		for (var i = 0; i < Terms.Count; i++)
		{
			if (Terms[i].Variable != variable) continue;
			factor += Terms[i].Factor;
			Terms.RemoveAt(i);
			break;
		}
		if (Math.Abs(factor) > Epsilon) Terms.Add(new Term(variable, factor));
	}
}

public class LinearSolver
{
	public Dictionary<string, Variable> Variables { get; } = new Dictionary<string, Variable>();
	public List<Expression> Expressions { get; } = new List<Expression>();
	public List<Expression> Eliminated { get; } = new List<Expression>();

	public void AddExpression(Expression expression) => Expressions.Add(expression);
	public Variable GetVariable(string identifier)
	{
		if (Variables.TryGetValue(identifier, out var variable)) return variable;
		variable = new Variable(identifier);
		Variables.Add(identifier, variable);
		return variable;
	}

	public void Solve()
	{
		var startExpressions = Expressions.Count;
		while (Expressions.Count + Eliminated.Count > 0)
		{
			var expressionsProgress = SolvePass(Expressions);
			var eliminatedProgress = SolvePass(Eliminated);
			if (expressionsProgress || eliminatedProgress) continue;
			if (!TryEliminate()) break;
		}
	}

	private static bool SolvePass(List<Expression> expressions)
	{
		var remainingExpressions = expressions.Count;
		for (var i = expressions.Count - 1; i >= 0; i--)
		{
			if (expressions[i].TrySolve()) expressions.RemoveAt(i);
		}
		return expressions.Count != remainingExpressions;
	}

	private bool TryEliminate()
	{
		if (Expressions.Count == 0) return false;

		var pivot = Expressions[0];
		foreach (var expression in Expressions)
		{
			if (expression.Terms.Count < pivot.Terms.Count) pivot = expression;
		}
		var variable = pivot.Terms[0].Variable;

		Expressions.Remove(pivot);
		Eliminated.Add(pivot);

		for (var i = Expressions.Count - 1; i >= 0; i--)
		{
			if (!Expressions[i].TryGetFactor(variable, out _)) continue;
			var substituted = Expressions[i].Substitute(pivot, variable);
			Expressions.RemoveAt(i);
			Expressions.Add(substituted);
		}
		return true;
	}
}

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