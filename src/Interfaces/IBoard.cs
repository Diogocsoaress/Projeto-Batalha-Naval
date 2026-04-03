using System.Collections.Generic;

namespace BatalhaNaval.Interfaces
{
    public interface IBoard
    {
        List<Ship> Ships { get; }
        bool IsInsideBoard(int row, int col);
        bool IsOccupied(int row, int col);
        bool HasAdjacentShip(int row, int col);
        void PlaceShip(Ship ship);
        Ship? GetShipAt(int row, int col);
        void RemoveShip(Ship ship);
        void MarkWater(int row, int col);
        void MarkHit(int row, int col);
        bool WasShot(int row, int col);
        bool IsShipAt(int row, int col);
        bool IsShipSunk(Ship ship);
        bool AllShipsSunk();
        string PrintPlacementBoard();
        void Clear();
    }
}
