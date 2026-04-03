using System.Collections.Generic;

namespace BatalhaNaval.Interfaces
{
    public interface IShip
    {
        ShipType Type { get; }
        List<(int Row, int Column)> Positions { get; }
    }
}
