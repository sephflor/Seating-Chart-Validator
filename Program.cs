using System;
using System.Collections.Generic;

namespace Lab_18
{
    class SeatingPlan
    {
        private readonly int rows, cols;
        private readonly string[,] grid;
        private readonly List<string> names;
        private readonly List<(string, string)> mustSitWith;
        private readonly List<(string, string)> mustSeparate;

        public SeatingPlan(int rows, int cols, List<string> names, List<(string, string)> mustSitWith, List<(string, string)> mustSeparate)
        {
            this.rows = rows;
            this.cols = cols;
            this.grid = new string[rows, cols];
            this.names = names;
            this.mustSitWith = mustSitWith;
            this.mustSeparate = mustSeparate;
        }

        public bool Arrange()
        {
            return Backtrack(0, new HashSet<string>());
        }

        private bool Backtrack(int idx, HashSet<string> placed)
        {
            if (idx == names.Count)
                return Validate();

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (grid[r, c] == null)
                    {
                        grid[r, c] = names[idx];
                        placed.Add(names[idx]);
                        if (Backtrack(idx + 1, placed))
                            return true;
                        grid[r, c] = null;
                        placed.Remove(names[idx]);
                    }
                }
            }
            return false;
        }

        private bool Validate()
        {
            var pos = new Dictionary<string, (int, int)>();
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    if (grid[r, c] != null)
                        pos[grid[r, c]] = (r, c);

            foreach (var (a, b) in mustSitWith)
            {
                if (!pos.ContainsKey(a) || !pos.ContainsKey(b))
                    return false;
                if (!AreAdjacent(pos[a], pos[b]))
                    return false;
            }
            foreach (var (a, b) in mustSeparate)
            {
                if (!pos.ContainsKey(a) || !pos.ContainsKey(b))
                    continue;
                if (AreAdjacent(pos[a], pos[b]))
                    return false;
            }
            return true;
        }

        private bool AreAdjacent((int r, int c) p1, (int r, int c) p2)
        {
            int dr = Math.Abs(p1.r - p2.r);
            int dc = Math.Abs(p1.c - p2.c);
            return (dr + dc == 1);
        }

        public void Print()
        {
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Console.Write(grid[r, c]?.PadRight(10) ?? "Empty     ");
                }
                Console.WriteLine();
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var names = new List<string> { "Alice", "Bob", "Carol", "Dave" };
            var mustSitWith = new List<(string, string)> { ("Alice", "Bob") };
            var mustSeparate = new List<(string, string)> { ("Carol", "Dave") };

            var plan = new SeatingPlan(2, 2, names, mustSitWith, mustSeparate);

            if (plan.Arrange())
            {
                Console.WriteLine("Valid seating plan:");
                plan.Print();
            }
            else
            {
                Console.WriteLine("Impossible");
            }
        }
    }
}