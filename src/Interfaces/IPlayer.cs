using System.Collections.Generic;

namespace BatalhaNaval.Interfaces
{
    public interface IPlayer
    {
        string Name { get; }
        int Games { get; set; }
        int Victories { get; set; }
        IBoard Board { get; }
        Dictionary<ShipType, int> ShipsPlaced { get; }
        bool CanPlaceMore(ShipType type);
        void RegisterShip(ShipType type);
        void UnregisterShip(ShipType type);
        int TotalShipsPlaced();
    }
}
