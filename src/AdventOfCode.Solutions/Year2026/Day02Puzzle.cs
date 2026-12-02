using AdventOfCode.Core.Puzzles;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Solutions.Year2026;

public sealed class Day02Puzzle : IAdventPuzzle
{
    public int Year => 2026;
    public int Day => 2;
    private List<char> waypointsRoad = new() { 'r', 'o', 'y', 'g', 'b', 'v' };

    public string SolvePart1(string input)
    {
        var waypointsDestination = input.ToList();
        var totalDistance = 0;
        var actualWaypoint = 'r';
        
        foreach (var waypointToDestination in waypointsDestination)
        {
            totalDistance += GetDistanceBetweenTwoWaypoints(actualWaypoint, waypointToDestination);
            actualWaypoint = waypointToDestination;
        }
        
        return totalDistance.ToString();
    }
    public string SolvePart2(string input)
    {
        var waypoints = input.ToList();
        var actualWaypoint = 'r';
        var totalDistance = 0;

        var weights = new Dictionary<char, int>
        {
            ['r'] = 6,
            ['v'] = 5,
            ['b'] = 4,
            ['g'] = 3,
            ['y'] = 2,
            ['o'] = 1
        };
        
        List<(char Waypoint, int Distance)> waypointsDistance = waypoints
            .Select(waypoint => (Waypoint: waypoint, Distance: weights[waypoint]))
            .ToList();
        
        var optimiseWaypoint = waypointsDistance
            .OrderByDescending(x=> x.Distance)
            .Select(x => x.Waypoint);
        
        foreach (var waypointToDestination in optimiseWaypoint)
        {
            totalDistance += GetDistanceBetweenTwoWaypoints(actualWaypoint, waypointToDestination);
            actualWaypoint = waypointToDestination;
        }
        
        return totalDistance.ToString();
    }

    public int GetDistanceBetweenTwoWaypoints(char start, char end)
    {
        if (start == end)
            return 6;

        var posRobot = waypointsRoad.IndexOf(start);
        var distance = 0;

        while (true)
        {
            posRobot++;
            distance++;

            if (posRobot == waypointsRoad.Count)
                posRobot = 0;
            
            if (end == waypointsRoad[posRobot])
                break;
        }
        
        return distance;
    }
}