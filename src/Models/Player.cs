using System.Collections.Generic;
using BatalhaNaval.Interfaces;

namespace BatalhaNaval
{
    public class Player : IPlayer
    {
        public string Name { get; }
        public int Games { get; set; }
        public int Victories { get; set; }
        public IBoard Board { get; }
        public Dictionary<ShipType, int> ShipsPlaced { get; }

        public Player(string name)
        {
            Name = name;
            Games = 0;
            Victories = 0;
            Board = new Board();

            ShipsPlaced = new Dictionary<ShipType, int>();
            foreach (ShipType type in System.Enum.GetValues(typeof(ShipType)))
                ShipsPlaced[type] = 0;
        }

        public bool CanPlaceMore(ShipType type)
        {
            return ShipsPlaced[type] < type.GetMaxCount();
        }

        public void RegisterShip(ShipType type)
        {
            ShipsPlaced[type]++;
        }

        public void UnregisterShip(ShipType type)
        {
            ShipsPlaced[type]--;
        }

        public int TotalShipsPlaced()
        {
            int total = 0;
            foreach (var pair in ShipsPlaced)
                total += pair.Value;
            return total;
        }
    }
}
