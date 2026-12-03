using MathNet.Numerics.Optimization;
using SkiaSharp;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;
using System.Threading.Tasks.Sources;

namespace AdventOfCode.AoC2025;

public class Day_08 : BaseDay
{
    public override object Solve1()
    {
        var positions = DataLines.Select(x => new Position3d(x.Split(',').Select(int.Parse))).ToList();

        var pairedPositions = NonRepeatingPairwiseJoin(positions)
            //.Where(pp => pp.First != pp.Second)
            .Select(pp => new { pp.First, pp.Second, Distance = GetDistance(pp.First, pp.Second) })
            .OrderBy(pp => pp.Distance)
            .Take(1000)
            .ToList();

        var graphs = positions.Select(x => new HashSet<Position3d> { x }).ToList();

        foreach (var pair in pairedPositions)
        {
            var g1 = graphs.First(g => g.Contains(pair.First));
            var g2 = graphs.First(g => g.Contains(pair.Second));

            if (g1 == g2 )
            {
                // they're the same graph
                continue;
            }

            g1.UnionWith(g2);
            graphs.Remove(g2);
        }

        return graphs.Select(x => x.Count).OrderByDescending().Take(3).Aggregate(1, (t, g) => t * g);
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

    public override object Solve2()
    {
        var positions = DataLines.Select(x => new Position3d(x.Split(',').Select(int.Parse))).ToList();

        var pairedPositions = NonRepeatingPairwiseJoin(positions)
            .Select(pp => new { pp.First, pp.Second, Distance = GetDistance(pp.First, pp.Second) })
            .OrderBy(pp => pp.Distance)
            .ToList();

        var graphs = positions.Select(p => new HashSet<Position3d> { p }).ToList();

        foreach (var pair in pairedPositions)
        {
            var g1 = graphs.Single(g => g.Contains(pair.First));
            var g2 = graphs.Single(g => g.Contains(pair.Second));

            if (g1 == g2)
            {
                // they're the same graph
                continue;
            }

            // different graphs, need to combine them
            g1.UnionWith(g2);
            graphs.Remove(g2);

            if (graphs.Count == 1)
            {
                return (long)pair.First.X * pair.Second.X;
            }
        }

        throw new Exception();
    }

    string testData = "162,817,812\n57,618,57\n906,360,560\n592,479,940\n352,342,300\n466,668,158\n542,29,236\n431,825,988\n739,650,466\n52,470,668\n216,146,977\n819,987,18\n117,168,530\n805,96,715\n346,949,466\n970,615,88\n941,993,340\n862,61,35\n984,92,344\n425,690,689";

    // 20667549 is too low.
    // 681641155 is too low
}
