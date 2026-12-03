using AdventOfCode;
using System.Runtime.InteropServices;

namespace AoC2026
{
    internal class Day_02 : BaseDayWithData
    {
        public const string Input = "roygbvroygbv";

        public Day_02()
        {
            var data = Data;
        }

        public async override ValueTask<string> Solve_1()
        {
            var program = Data;

            char nextInstruction = 'r';
            var distance = 0;
            var prevInstruction = nextInstruction;

            for (int i = 0; i < program.Length; i++)
            {
                nextInstruction = program[i];
                distance += GetDistance(prevInstruction, nextInstruction);
                prevInstruction = nextInstruction;
            }

            return distance.ToString();
        }

        public async override ValueTask<string> Solve_2()
        {
            var instructionCounts = Data.GroupBy(x => x).ToDictionary(x => x.Key, y => y.Count());

            var distance = 0;
            var currentInstruction = 'r';
            var prevInstruction = currentInstruction;

            while (instructionCounts.Any())
            {
                (currentInstruction, var count) = instructionCounts.OrderByDescending(x => GetDistance(prevInstruction, x.Key)).First();
                distance += GetDistance(prevInstruction, currentInstruction) + GetDistance(currentInstruction, currentInstruction) * (count - 1);
                instructionCounts.Remove(currentInstruction);
                prevInstruction = currentInstruction;
            }

            return distance.ToString();
        }

        public int GetDistance(char from, char to)
        {
            var start = Input.IndexOf(from);
            var end = Input.IndexOf(to, start + 1);
            return end - start;
        }
    }
}
