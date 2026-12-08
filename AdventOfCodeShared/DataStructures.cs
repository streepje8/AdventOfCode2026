public class Result<T1, T2>
{
	private bool IsA { get; }
	private T1 ValueA { get; }
	private T2 ValueB { get; }

	private Result(T1 value)
	{
		ValueA = value;
		IsA = true;
	}
	
	private Result(T2 value)
	{
		ValueB = value;
		IsA = false;
	}
	
	public static Result<T1, T2> Create(T1 value) => new(value);
	public static Result<T1, T2> Create(T2 value) => new(value);
	public void Match(Action<T1> A, Action<T2> B)
	{
		if (IsA) A(ValueA);
		else B(ValueB);
	}

	public bool Is<T>() => IsA ? typeof(T) == typeof(T1) : typeof(T) == typeof(T2);
}

public class Option<T>
{
	public bool IsSome { get; }
	private T Value { get; }
	private Option(T value)
	{
		IsSome = true;
		Value = value;
	}
	
	private Option()
	{
		IsSome = false;
	}

	public static Option<T> Some<T>(T value) => new Option<T>(value);
	public static Option<T> None<T>() => new Option<T>();
	public void Match(Action<T> some, Action none)
	{
		if (IsSome) some(Value);
		else none();
	}
}