using System;

namespace BatalhaNaval
{
    public enum ShipType
    {
        L, // Lancha (1)
        S, // Submarino (2)
        F, // Fragata (3)
        C, // Cruzador (4)
        P  // Porta-Aviões (5)
    }

    public static class ShipTypeExtensions
    {
        public static int GetSize(this ShipType type)
        {
            return type switch
            {
                ShipType.L => 1,
                ShipType.S => 2,
                ShipType.F => 3,
                ShipType.C => 4,
                ShipType.P => 5,
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        public static int GetMaxCount(this ShipType type)
        {
            return type switch
            {
                ShipType.L => 4,
                ShipType.S => 3,
                ShipType.F => 2,
                ShipType.C => 1,
                ShipType.P => 1,
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }
}
