namespace AdventOfCode.AoC2025;

public class Day_09 : BaseDay
{
    public override object Solve1()
    {
        var points = DataLines.Select(x => x.Split(',')).Select(x => (X: long.Parse(x[0]), Y: long.Parse(x[1]))).ToHashSet();

        var corners = from p1 in points
                      from p2 in points
                      where p1 != p2
                      select (P1: p1, P2: p2);
        
        return corners.Max(c => (Math.Abs(c.P1.X - c.P2.X) + 1) * (Math.Abs(c.P1.Y - c.P2.Y) + 1));
    }

    public double GetDistance(Position3d p1, Position3d p2)
    {
        return Math.Sqrt(p1.Zip(p2).Select(p => Math.Pow(p.First - p.Second, 2)).Sum());
    }

    public IEnumerable<(T First, T Second)> NonRepeatingPairwiseJoin<T>(List<T> values)
    {
        for (int i = 0; i < values.Count; i++)
        {
            for (int j = i; j < values.Count; j++)
            {
                if (i == j) continue;

                yield return (First: values[i], Second: values[j]);
            }
        }
    }

    public class Graph
    {
        public HashSet<Position3d> Positions = new HashSet<Position3d>();
        public HashSet<(Position3d, Position3d)> Edges = new HashSet<(Position3d, Position3d)>();

        public override string ToString()
        {
            return $"Positions: {Positions.Count}, Edges: {Edges.Count}";
        }
    }


    public override object Solve2()
    {
        return "";
    }


    string testData = "162,817,812\n57,618,57\n906,360,560\n592,479,940\n352,342,300\n466,668,158\n542,29,236\n431,825,988\n739,650,466\n52,470,668\n216,146,977\n819,987,18\n117,168,530\n805,96,715\n346,949,466\n970,615,88\n941,993,340\n862,61,35\n984,92,344\n425,690,689";

    // 20667549 is too low.
    // 681641155 is too low
}
