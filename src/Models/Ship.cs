using System.Collections.Generic;
using BatalhaNaval.Interfaces;

namespace BatalhaNaval
{
    public class Ship : IShip
    {
        public ShipType Type { get; }
        public List<(int Row, int Column)> Positions { get; }

        public Ship(ShipType type, List<(int, int)> positions)
        {
            Type = type;
            Positions = positions;
        }
    }
}
