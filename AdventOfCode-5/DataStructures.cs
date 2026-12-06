public struct SearchNode
{
	public int Parent { get; set; }
	public Instruction Instruction { get; set; }

	public SearchNode(int parent, Instruction instruction)
	{
		Parent = parent;
		Instruction = instruction;
	}
}

public struct TextSpan
{
	public int Start { get; }
	public int End { get; }
	public int Length => End - Start + 1;
	public ReadOnlySpan<char> Text(ReadOnlySpan<char> source) => source.Slice(Start, Length);

	public TextSpan(int start, int end)
	{
		Start = start;
		End = end;
	}
}

public class Instruction
{
	public Expression Expression { get; }
	public TextSpan Span { get; }

	public Instruction(Expression expression, TextSpan span)
	{
		Expression = expression;
		Span = span;
	}
}

public abstract class Expression { }
public class LiteralExpression : Expression
{
	public TextSpan Span { get; }

	public LiteralExpression(TextSpan span)
	{
		Span = span;
	}
}
public class OctExpression : Expression { }
public class BkspExpression : Expression { }

public class DivideExpression : Expression
{
	public LiteralExpression Literal { get; }

	public DivideExpression(LiteralExpression literal)
	{
		Literal = literal;
	}
}

public class MultiplyExpression : Expression
{
	public LiteralExpression Literal { get; }

	public MultiplyExpression(LiteralExpression literal)
	{
		Literal = literal;
	}
}

public class ReplaceExpression : Expression
{
	public LiteralExpression A { get; }
	public LiteralExpression B { get; }

	public ReplaceExpression(LiteralExpression a, LiteralExpression b)
	{
		A = a;
		B = b;
	}
}