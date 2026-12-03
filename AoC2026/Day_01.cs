using AdventOfCode;

namespace AoC2026
{
    public class Day_01 : BaseDayWithData
    {
        public override ValueTask<string> Solve_1()
        {
            return ValueTask.FromResult(DataLines.Select(int.Parse)
                .GroupBy(x => x)
                .Select(x => new { value = x.Key, count = x.Count() })
                .OrderByDescending(x => x.count)
                .Take(3)
                .Aggregate(1, (acc, x) => acc * x.value).ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            return ValueTask.FromResult(DataLines.Select(int.Parse)
                .GroupBy(x => x)
                .Select(x => new { value = x.Key, count = x.Count() })
                .OrderBy(x => x.count)
                .Take(3)
                .Aggregate(1, (acc, x) => acc * x.value).ToString());
        }
    }
}
