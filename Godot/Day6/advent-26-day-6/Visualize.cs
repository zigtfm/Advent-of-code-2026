using Godot;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;

public partial class Visualize : Node2D
{

    List<int> grid;
    int gridSize;

    public override void _Ready()
    {
        base._Ready();

        var graph = ReadInput("input.txt");

        //
        var nodeCount  = graph.Keys.Count;
        var sideLength = (int)Math.Sqrt(nodeCount);

        //  Key  = connection count
        // Value = list of nodes with that connection
        Dictionary<int, List<int>> counts = new() {
            {2, []},
            {3, []},
            {4, []},
        };

        foreach (var kvp in graph)
        {
            counts[kvp.Value.Count].Add(kvp.Key);
        }

        // Visualizer

        // Get size
        gridSize = sideLength;
        grid = new List<int>(nodeCount);
        // Fill with empty
        for (int i = 0; i < nodeCount; i++) grid.Add(0);

        // Resolve ambiguity
        grid[0] = counts[2][0]; // First element is a corner
        grid[1] = graph[grid[0]][0]; // Corner is always connected to a side

        // Add all sides
        for (int i = 2; i < sideLength - 1; i++)
        {
            var prev = grid[i - 1];
            var side = graph[prev];
            side.Remove(grid[i - 2]);

            for (int j = 0; j <= 1; j++)
                // Add a side
                if (graph[side[j]].Count == 3)
                    grid[i] = side[j];
        }

        // Add the last edge
        var _i = sideLength - 1;
        var _prev = grid[_i - 1];
        var _side = graph[_prev];
        for (int j = 0; j <= 2; j++)
        {
            int _el = _side[j];

            // Add a side
            if (graph[_el].Count == 2
            &&  grid[0] != _el) // Second check only needs for test inputs beacuse of side size 3 and its connected to both edges................
            {
                grid[_i] = _el;
            }
        }

        // Fill the rest
        for (int i = sideLength; i < nodeCount; i++)
        {
            var above = grid[i - sideLength];
            var node = graph[above];

            foreach (var item in node)
            {
                // Find unconnected node
                if (!grid.Contains(item))
                {
                    grid[i] = item;
                }
            }
        }

        // Debugger.Break();
        QueueRedraw();
    }

    public override void _Draw()
    {
        base._Draw();

        Vector2[] ids = [
            new Vector2(47, 30),
            new Vector2(29, 59),
            new Vector2(56, 35),
        ];

        foreach (var item in ids)
        {
            DrawCircle(new Vector2(item.X * 48f + 6f, item.Y * 48f - 6f), 16f, new Godot.Color(0f, 0f, 1f), true);
        }


        Font font = ThemeDB.FallbackFont;

        var i = 0;
        Vector2 diff = new();
        for (int y = 0; y < gridSize; y++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                if (grid[i] <= 3)
                {
                    diff = ids[grid[i] - 1] - new Vector2(x, y);
                    Console.WriteLine($"{grid[i]} is at {x}, {x} | id is at {ids[grid[i] - 1].X}, {ids[grid[i] - 1].Y} | diff is {diff.X}, {diff.Y}");
                    DrawCircle(new Vector2(x * 48f + 6f, y * 48f - 6f), 16f, new Godot.Color(0f, 1f, 0f), true);
                }
                if (grid[i] == 2026)
                {
                    Console.WriteLine($"{new Vector2(x, y)}, {new Vector2(x, y) + diff} +");
                    DrawCircle(new Vector2(x * 48f + 6f, y * 48f - 6f), 16f, new Godot.Color(0f, 1f, 0f), true);
                }
                var text = grid[i].ToString();
                DrawCircle(new Vector2(x * 48f + 6f, y * 48f - 6f), 16f, new Godot.Color(1f, 0f, 0f), false);
                DrawString(font,
                           new Vector2(x * 48f, y * 48f), text);
                i++;
            }
        }
        // Debugger.Break();
        /*

1 is at 27, 27 | id is at 47, 30 | diff is 20, 26
2 is at 9, 9   | id is at 29, 59 | diff is 20, 26
3 is at 36, 36 | id is at 56, 35 | diff is 20, 26

2026 is at (22, 29) | (22, 29) + (20, 26) = (42, 55)

         */
    }

    Dictionary<int, List<int>> ReadInput(string path)
    {
        Dictionary<int, List<int>> output = new();

        string[] input = File
            .ReadAllText(path)
            .TrimEnd()
            .Split("\r\n");

        foreach (var s in input)
        {
            int key = s.Substr(0, s.Find("-"))
                .ToInt();

            if (s.Length == -1)
            {
                Debugger.Break();
            }

            int[] values = s.Substr(s.Find("-") + 1, s.Length)
                .Split(',')
                .Select(int.Parse)
                .ToArray();


            if (!output.ContainsKey(key)) output.Add(key, []);

            foreach (var value in values)
            {
                if (!output.ContainsKey(value)) output.Add(value, []);

                output[ key ].Add(value);
                output[value].Add( key );
            }
        }

        return output;
    }
}
