using MathNet.Numerics.LinearAlgebra.Factorization;
using System.Collections.Concurrent;
using System.Collections.Immutable;

namespace AdventOfCode.AoC2025;

public class Day_11 : BaseDay
{
    public override object Solve1()
    {
        var elements = DataLines.Select(x => x.Split(':'))
            .Select(x => new { name = x[0], links = x[1] })
            .ToDictionary(x => x.name, x => x.links.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        var end = "out";

        var queue = new Queue<(string current, ImmutableQueue<string> path)>();
        queue.Enqueue(("you", ImmutableQueue.Create<string>()));

        var exitRoutes = new List<ImmutableQueue<string>>();

        while (queue.TryDequeue(out var result))
        {
            var current = result.current;
            var path = result.path.Enqueue(current);

            if (current == end)
            {
                exitRoutes.Add(path);
                continue;
            }

            foreach (var next in elements[current])
                queue.Enqueue((next, path));
        }

        

        return exitRoutes.Count;
    }

    public override object Solve2()
    {
        var elements = DataLines.Select(x => x.Split(':'))
            .Select(x => new { name = x[0], links = x[1] })
            .ToDictionary(x => x.name, x => x.links.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        var end = "out";

        





        var testSpots = new List<string> { "srv", "fft", "dac" };

        var stack = new ConcurrentStack<(string current, ImmutableStack<string> path)>();
        stack.Push(("svr", ImmutableStack.Create<string>()));

        var exitRoutes = new List<ImmutableStack<string>>();

        var failedRoutes = new HashSet<string>();

        var threads = Enumerable.Repeat("", 20).Select(x => new Thread(() => RunThread(stack, elements, exitRoutes))).ToList();
        threads.ForEach(x => x.Start());

        threads.ForEach(x => x.Join());


        //while (stack.TryPop(out var result))
        //{
        //    var current = result.current;
        //    var path = result.path.Push(current);

        //    if (current == end)
        //    {
        //        //var remPath = path;
        //        //// pop elements until we get to fft, dac, or svr. any element that we hit cannot be part of a successful path if fft or dac hasn't been visited already
        //        //while(!remPath.IsEmpty)
        //        //{
        //        //    remPath = remPath.Pop(out var t);
        //        //    if (!testSpots.Contains(t))
        //        //    {
        //        //        failedRoutes.Add(t);
        //        //    }
        //        //    else
        //        //    {
        //        //        break;
        //        //    }
        //        //}
                
        //        if (path.Contains("fft") && path.Contains("dac"))
        //            exitRoutes.Add(path);
        //        continue;
        //    }

        //    if (path.Pop().Contains(current))
        //    {
        //        // if we've already visited we're in a loop and there's an infinite number of paths out.
        //        // so ignore this route.
        //        continue;
        //    }
        //    //else if (!(path.Contains("fft") && path.Contains("dac")) && failedRoutes.Contains(current))
        //    //{
        //    //    // this node will never hit dac/fft
        //    //    continue;
        //    //}

        //    foreach (var next in elements[current])
        //        stack.Push((next, path));
        //}

        //var test = exitRoutes[0].ToHashSet();

        return exitRoutes.Select(x => x.ToHashSet()).Where(x => x.Contains("fft") && x.Contains("dac")).Count();
    }

    public void RunThread(
        ConcurrentStack<(string, ImmutableStack<string>)> stack,
        Dictionary<string, string[]> elements,
        List<ImmutableStack<string>> exitRoutes)
    {
        var maxMissedAttempts = 10;
        var missedAttempts = 0;
        var end = "out";

        while (true)
        {
            if (stack.TryPop(out var result))
            {
                missedAttempts = 0;
                var current = result.Item1;
                var path = result.Item2.Push(current);

                if (current == end)
                {
                    if (path.Contains("fft") && path.Contains("dac"))
                        exitRoutes.Add(path);
                    continue;
                }

                foreach (var next in elements[current])
                    stack.Push((next, path));
            }
            else
            {
                missedAttempts++;
                if (missedAttempts > maxMissedAttempts)
                {
                    return;
                }

                Thread.Sleep(100);
            }
        }
    }
}
