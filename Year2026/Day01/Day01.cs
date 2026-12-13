using AdventOfCode.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Year2026
{
    class Day01 : IDay
    {
        public Day01(string inputFilePath)
        {
            ParseInput(inputFilePath);
        }

        List<int> _containers = new List<int>();

        private void ParseInput(string inputFilePath)
        {
            var lines = StaticHelpers.GetLines(inputFilePath);
            foreach(var line in lines)
            {
                _containers.Add(int.Parse(line));
            }
        }

        public void Task1()
        {
            var grouped = _containers.GroupBy(x => x).OrderByDescending(x => x.Count()).ToList();
            Console.WriteLine((long)grouped[0].Key * grouped[1].Key * grouped[2].Key);
        }

        public void Task2()
        {
            var grouped = _containers.GroupBy(x => x).OrderBy(x => x.Count()).ToList();
            Console.WriteLine((long)grouped[0].Key * grouped[1].Key * grouped[2].Key);
        }
    }
}