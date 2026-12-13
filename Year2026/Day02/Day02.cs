using AdventOfCode.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Year2026
{
    class Day02 : IDay
    {
        public enum Waypoints
        {
            Red,
            Orange,
            Yellow,
            Green,
            Blue,
            Violet
        }

        string input;

        public Day02(string inputFilePath)
        {
            ParseInput(inputFilePath);
        }

        private void ParseInput(string inputFilePath)
        {
            var lines = StaticHelpers.GetLines(inputFilePath);
            input = lines[0];
        }

        private Waypoints MapCharToWaypoint(char c)
        {
            return c switch
            {
                'r' => Waypoints.Red,
                'o' => Waypoints.Orange,
                'y' => Waypoints.Yellow,
                'g' => Waypoints.Green,
                'b' => Waypoints.Blue,
                'v' => Waypoints.Violet,
                _ => throw new ArgumentOutOfRangeException(nameof(c), c, "Unknown waypoint character")
            };
        }

        public void Task1()
        {
            var currentWaypoint = Waypoints.Red;
            var totalDistance = 0;
            for (int i = 0; i < input.Length; i++)
            {
                var nextWaypoint = MapCharToWaypoint(input[i]);
                // Process the transition from currentWaypoint to nextWaypoint
                var distance = (int)nextWaypoint - (int)currentWaypoint;
                if (distance <= 0) distance += 6;
                totalDistance += distance;
                currentWaypoint = nextWaypoint;
            }
            Console.WriteLine(totalDistance);
        }

        public void Task2()
        {
            var groupedInput = input.Select(c => MapCharToWaypoint(c)).GroupBy(x=>x).ToDictionary(g => g.Key, g => g.Count() - 1);
           
            var totalDistance = 0;
            var currentWaypoint = Waypoints.Red;
            for (int i = 6; i>0;i--)
            {
                var nextWaypoint = (Waypoints)(i%6);
                //Console.WriteLine($"Now processing waypoint: {nextWaypoint}");
                //Console.WriteLine($"Number of waypoints {nextWaypoint} in input: {(groupedInput.ContainsKey(nextWaypoint) ? groupedInput[nextWaypoint] : 0)}");
                if (groupedInput.ContainsKey(nextWaypoint))
                {

                    //Console.WriteLine($"Distance from {currentWaypoint} to {nextWaypoint} is {(int)nextWaypoint - (int)currentWaypoint}");
                    var distance = (int)nextWaypoint - (int)currentWaypoint;
                    if (distance <= 0) { distance += 6; }
                    totalDistance += distance;
                    currentWaypoint = nextWaypoint;
                    totalDistance += groupedInput.ContainsKey(currentWaypoint) ? groupedInput[currentWaypoint] * 6 : 0;
                }
                //Console.WriteLine($"Total distance so far: {totalDistance}");

            }
            Console.WriteLine(totalDistance);
        }
    }
}