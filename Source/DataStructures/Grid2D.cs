using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Common.Geometry;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace AdventOfCode.Common.DataStructures;

/// <summary>
/// Represents a 2D grid with bounds checking and common operations
/// </summary>
public sealed class Grid2D<T>
{
    private readonly T[,] _grid;

    public int Height { get; }
    public int Width { get; }
    public Rectangle<int> Bounds { get; }

    public Grid2D(int height, int width)
    {
        Height = height;
        Width = width;
        _grid = new T[height, width];
        Bounds = new(0, height - 1, 0, width - 1);
    }

    public Grid2D(T[,] grid)
    {
        _grid = grid;
        Height = grid.GetLength(0);
        Width = grid.GetLength(1);
        Bounds = new(0, Height - 1, 0, Width - 1);
    }

    public T this[int row, int col]
    {
        get => _grid[row, col];
        set => _grid[row, col] = value;
    }

    public T this[Point2D<int> point]
    {
        get => _grid[point.X, point.Y];
        set => _grid[point.X, point.Y] = value;
    }

    public bool IsInBounds(Point2D<int> point) => Bounds.Contains(point);

    public bool IsInBounds(int row, int col) =>
        row >= 0 && row < Height && col >= 0 && col < Width;

    /// <summary>
    /// Enumerates all points in the grid
    /// </summary>
    public IEnumerable<Point2D<int>> EnumeratePoints() => Bounds.Points;

    /// <summary>
    /// Enumerates all cells with their values
    /// </summary>
    public IEnumerable<(Point2D<int> Position, T Value)> EnumerateCells()
    {
        foreach (var point in Bounds.Points)
        {
            yield return (point, _grid[point.X, point.Y]);
        }
    }

    /// <summary>
    /// Finds first point where predicate is true
    /// </summary>
    public Point2D<int>? Find(Func<T, bool> predicate)
    {
        foreach (var point in Bounds.Points)
        {
            if (predicate(_grid[point.X, point.Y]))
                return point;
        }
        return null;
    }

    /// <summary>
    /// Finds all points where predicate is true
    /// </summary>
    public IEnumerable<Point2D<int>> FindAll(Func<T, bool> predicate)
    {
        foreach (var point in Bounds.Points)
        {
            if (predicate(_grid[point.X, point.Y]))
                yield return point;
        }
    }

    /// <summary>
    /// Creates a grid from input lines
    /// </summary>
    public static Grid2D<char> ParseCharGrid(IEnumerable<string> lines)
    {
        string[] lineArray = lines.ToArray();
        if (lineArray.Length == 0)
            throw new InputException("Input is empty");

        int height = lineArray.Length;
        int width = lineArray[0].Length;

        if (lineArray.Any(line => line.Length != width))
            throw new InputException("All lines must have the same length");

        char[,] grid = new char[height, width];
        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                grid[row, col] = lineArray[row][col];
            }
        }

        return new Grid2D<char>(grid);
    }

    /// <summary>
    /// Creates a typed grid by transforming each character
    /// </summary>
    public static Grid2D<T> ParseGrid(IEnumerable<string> lines, Func<char, T> transform)
    {
        var charGrid = ParseCharGrid(lines);
        var grid = new Grid2D<T>(charGrid.Height, charGrid.Width);

        foreach (var point in grid.Bounds.Points)
        {
            grid[point] = transform(charGrid[point]);
        }

        return grid;
    }
}
