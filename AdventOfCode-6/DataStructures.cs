using System.Diagnostics;

[DebuggerDisplay("Node(ID={Value}, Eccentricity={Eccentricity}, U={U}, V={V})")]
public class Node : IEquatable<Node>
{
	public int Value { get; }
	public int Eccentricity { get; private set; } = -1;
	public float U { get; private set; }
	public float V { get; private set; }
	public List<Edge> Edges { get; } = new();
	public Node(int value)
	{
		Value = value;
	}

	public bool Equals(Node? other)
	{
		if (other is null) return false;
		if (ReferenceEquals(this, other)) return true;
		return Value == other.Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is null) return false;
		if (ReferenceEquals(this, obj)) return true;
		if (obj.GetType() != GetType()) return false;
		return Equals((Node)obj);
	}

	public override int GetHashCode()
	{
		return Value;
	}

	public static bool operator ==(Node? left, Node? right)
	{
		return Equals(left, right);
	}

	public static bool operator !=(Node? left, Node? right)
	{
		return !Equals(left, right);
	}

	public void CalculateEccentricity()
	{
		var eccentricity = 0;
		var visited = new HashSet<Node> { this };
		var queue = new Queue<(Node node, int distance)>();
		queue.Enqueue((this, 0));

		while (queue.Count > 0)
		{
			var (node, distance) = queue.Dequeue();
			eccentricity = Math.Max(eccentricity, distance);
			foreach (var edge in node.Edges)
			{
				var neighbour = edge.A == node ? edge.B : edge.A;
				if (visited.Add(neighbour)) queue.Enqueue((neighbour, distance + 1));
			}
		}

		Eccentricity = eccentricity;
	}

	public void CreateUVsFromNode(int gridSize)
	{
		var stepSize = 1f / gridSize;
		var visited = new HashSet<Node>();
		var rowStart = this;
		var v = 0f;
		var isFirstRow = true;

		while (rowStart != null)
		{
			var u = 0f;
			var node = rowStart;
			while (node != null)
			{
				node.U = u;
				node.V = v;
				u += stepSize;
				var next = GetNextUVNode(node, isFirstRow);
				visited.Add(node);
				node = next;
			}

			v += stepSize;
			isFirstRow = false;
			rowStart = GetNextUVNode(rowStart, false);
		}

		Node? GetNextUVNode(Node node, bool firstRow)
		{
			if (firstRow && node != this && node.Edges.Count == 2) return null;

			foreach (var edge in node.Edges)
			{
				var neighbor = edge.A == node ? edge.B : edge.A;
				if (visited.Contains(neighbor)) continue;
				if (firstRow ? neighbor.Edges.Count < 4 : GetVisitedNeighborCount(neighbor) == 1) return neighbor;
			}
			return null;
		}

		int GetVisitedNeighborCount(Node node)
		{
			var count = 0;
			foreach (var edge in node.Edges)
			{
				var neighbor = edge.A == node ? edge.B : edge.A;
				if (visited.Contains(neighbor)) count++;
			}
			return count;
		}
	}
}

[DebuggerDisplay("Edge({A.Value},{B.Value})")]
public class Edge : IEquatable<Edge>
{
	public Node A { get; }
	public Node B { get; }

	public Edge(Node a, Node b)
	{
		A = a;
		B = b;
	}

	public bool Equals(Edge? other)
	{
		if (other is null) return false;
		if (ReferenceEquals(this, other)) return true;
		return A.Equals(other.A) && B.Equals(other.B);
	}

	public override bool Equals(object? obj)
	{
		if (obj is null) return false;
		if (ReferenceEquals(this, obj)) return true;
		if (obj.GetType() != GetType()) return false;
		return Equals((Edge)obj);
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(A, B);
	}

	public static bool operator ==(Edge? left, Edge? right)
	{
		return Equals(left, right);
	}

	public static bool operator !=(Edge? left, Edge? right)
	{
		return !Equals(left, right);
	}
}

public class Graph
{
	public Dictionary<int, Node> Nodes { get; }
	public List<Edge> Edges { get; }

	public Graph(Dictionary<int, Node> nodes, List<Edge> edges)
	{
		Nodes = nodes;
		Edges = edges;
	}

	public void CalculateEccentricities()
	{
		foreach (var (_, node) in Nodes) node.CalculateEccentricity();
	}

	public void CalculateUVs()
	{
		var startCorner = Nodes.Values.FirstOrDefault(x => x.Edges.Count < 3);
		if(startCorner == null) return;
		startCorner.CreateUVsFromNode((int)Math.Floor(Math.Sqrt(Nodes.Count)));
	}

	public bool TryGetByID(int id, out Node? node) => Nodes.TryGetValue(id, out node);
}