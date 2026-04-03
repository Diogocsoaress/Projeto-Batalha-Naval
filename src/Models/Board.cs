using System;
using System.Collections.Generic;
using System.Text;
using BatalhaNaval.Interfaces;

namespace BatalhaNaval
{
    public class Board : IBoard
    {
        private const int Size = 10;
        private char[,] grid = new char[Size, Size];
        private bool[,] receivedShots = new bool[Size, Size];
        public List<Ship> Ships { get; } = new();

        public Board()
        {
            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                    grid[i, j] = '.';
        }

        public bool IsInsideBoard(int row, int col)
        {
            return row >= 0 && row < Size && col >= 0 && col < Size;
        }

        public bool IsOccupied(int row, int col)
        {
            return grid[row, col] != '.';
        }

        public bool HasAdjacentShip(int row, int col)
        {
            for (int dr = -1; dr <= 1; dr++)
            {
                for (int dc = -1; dc <= 1; dc++)
                {
                    int r = row + dr;
                    int c = col + dc;

                    if (IsInsideBoard(r, c) && IsOccupied(r, c))
                        return true;
                }
            }
            return false;
        }

        public void PlaceShip(Ship ship)
        {
            foreach (var (row, col) in ship.Positions)
                grid[row, col] = 'O';

            Ships.Add(ship);
        }

        public Ship? GetShipAt(int row, int col)
        {
            foreach (var ship in Ships)
                foreach (var (r, c) in ship.Positions)
                    if (r == row && c == col)
                        return ship;

            return null;
        }

        public void RemoveShip(Ship ship)
        {
            foreach (var (r, c) in ship.Positions)
                grid[r, c] = '.';

            Ships.Remove(ship);
        }

        public void MarkWater(int row, int col)
        {
            receivedShots[row, col] = true;
        }

        public void MarkHit(int row, int col)
        {
            receivedShots[row, col] = true;
        }

        public bool WasShot(int row, int col)
        {
            return receivedShots[row, col];
        }

        public bool IsShipAt(int row, int col)
        {
            foreach (var ship in Ships)
                foreach (var (r, c) in ship.Positions)
                    if (r == row && c == col)
                        return true;

            return false;
        }

        public bool IsShipSunk(Ship ship)
        {
            foreach (var (r, c) in ship.Positions)
            {
                if (!receivedShots[r, c])
                    return false;
            }
            return true;
        }

        public bool AllShipsSunk()
        {
            foreach (var ship in Ships)
                if (!IsShipSunk(ship))
                    return false;

            return true;
        }

        public string PrintPlacementBoard()
        {
            var sb = new StringBuilder();
            sb.Append("  A B C D E F G H I J\n");

            for (int i = 0; i < Size; i++)
            {
                sb.Append((i + 1).ToString().PadLeft(2));
                for (int j = 0; j < Size; j++)
                {
                    char cell = grid[i, j];
                    sb.Append(" " + (cell == 'O' ? 'O' : '.'));
                }
                sb.Append('\n');
            }

            return sb.ToString();
        }

        public void Clear()
        {
            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                {
                    grid[i, j] = '.';
                    receivedShots[i, j] = false;
                }

            Ships.Clear();
        }
    }
}
