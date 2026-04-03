using System;
using System.Collections.Generic;
using System.Text;

namespace BatalhaNaval
{
    public class GameSession
    {
        public Player Player1 { get; }
        public Player Player2 { get; }
        public bool CombatStarted { get; set; } = false;

        private string? lastShooter = null;

        private Dictionary<Player, int> totalShots = new();
        private Dictionary<Player, int> hits = new();
        private Dictionary<Player, int> shipsSunk = new();

        public GameSession(Player p1, Player p2)
        {
            Player1 = p1;
            Player2 = p2;

            totalShots[p1] = 0;
            totalShots[p2] = 0;
            hits[p1] = 0;
            hits[p2] = 0;
            shipsSunk[p1] = 0;
            shipsSunk[p2] = 0;
        }

        public bool AllShipsPlaced(out string missingReport)
        {
            List<string> messages = new();

            if (!PlayerHasFullFleet(Player1, out string p1Missing))
                messages.Add($"{Player1.Name}: {p1Missing}");

            if (!PlayerHasFullFleet(Player2, out string p2Missing))
                messages.Add($"{Player2.Name}: {p2Missing}");

            if (messages.Count > 0)
            {
                missingReport = string.Join("\n", messages);
                return false;
            }

            missingReport = "";
            return true;
        }

        private bool PlayerHasFullFleet(Player player, out string report)
        {
            List<string> missing = new();

            foreach (ShipType type in Enum.GetValues(typeof(ShipType)))
            {
                int placed = player.ShipsPlaced[type];
                int required = type.GetMaxCount();
                int missingCount = required - placed;

                if (missingCount > 0)
                {
                    string name = GetShipName(type);
                    string plural = missingCount > 1 ? "s" : "";
                    missing.Add($"{missingCount} {name}{plural}");
                }
            }

            report = string.Join(", ", missing);
            return missing.Count == 0;
        }

        private string GetShipName(ShipType type)
        {
            return type switch
            {
                ShipType.L => "Lancha",
                ShipType.S => "Submarino",
                ShipType.F => "Fragata",
                ShipType.C => "Cruzador",
                ShipType.P => "Porta-Aviões",
                _ => "Desconhecido"
            };
        }

        public string PlaceShip(string name, string typeStr, int row, char columnChar, string? orientation)
        {
            Player? player = GetPlayerByName(name);
            if (player == null)
                return "Jogador não participa no jogo em curso.";

            if (CombatStarted)
                return "Combate iniciado.";

            if (!Enum.TryParse<ShipType>(typeStr, out ShipType type))
                return "Instrução inválida.";

            int size = type.GetSize();
            int col = columnChar - 'A';
            int r = row - 1;

            if (size > 1 && string.IsNullOrEmpty(orientation))
                return "Instrução inválida.";

            if (!player.CanPlaceMore(type))
                return "Não tem mais navios dessa tipologia disponíveis.";

            if (player.TotalShipsPlaced() >= 11)
                return "Não é possível colocar navios.";

            List<(int, int)> positions = new();
            int dx = 0, dy = 0;

            switch (orientation)
            {
                case "N": dx = -1; break;
                case "S": dx = 1; break;
                case "E": dy = 1; break;
                case "O": dy = -1; break;
                case null:
                    if (size > 1) return "Instrução inválida.";
                    break;
                default:
                    return "Instrução inválida.";
            }

            for (int i = 0; i < size; i++)
            {
                int newRow = r + dx * i;
                int newCol = col + dy * i;

                if (!player.Board.IsInsideBoard(newRow, newCol))
                    return "Posição irregular.";

                if (player.Board.IsOccupied(newRow, newCol) || player.Board.HasAdjacentShip(newRow, newCol))
                    return "Posição irregular.";

                positions.Add((newRow, newCol));
            }

            Ship newShip = new(type, positions);
            player.Board.PlaceShip(newShip);
            player.RegisterShip(type);

            return "Navio colocado com sucesso.\n" + player.Board.PrintPlacementBoard();
        }

        public string RemoveShip(string name, int row, char columnChar)
        {
            Player? player = GetPlayerByName(name);
            if (player == null)
                return "Jogador não participa no jogo em curso.";

            if (CombatStarted)
                return "Combate iniciado.";

            int r = row - 1;
            int c = columnChar - 'A';

            if (!player.Board.IsInsideBoard(r, c))
                return "Posição irregular.";

            Ship? ship = player.Board.GetShipAt(r, c);
            if (ship == null)
                return "Não existe navio na posição.";

            player.Board.RemoveShip(ship);
            player.UnregisterShip(ship.Type);

            return "Navio removido com sucesso.";
        }

        public string Shoot(string name, int row, char columnChar)
        {
            Player? shooter = null;
            Player? target = null;

            if (Player1.Name == name)
            {
                shooter = Player1;
                target = Player2;
            }
            else if (Player2.Name == name)
            {
                shooter = Player2;
                target = Player1;
            }
            else
                return "Jogador não participa no jogo em curso.";

            int r = row - 1;
            int c = columnChar - 'A';

            if (!target.Board.IsInsideBoard(r, c))
                return "Posição irregular.";

            if (lastShooter == name)
            {
                string nextPlayer = Player1.Name == name ? Player2.Name : Player1.Name;
                return $"É a vez de {nextPlayer} disparar.";
            }

            lastShooter = name;
            totalShots[shooter]++;
            var ship = target.Board.GetShipAt(r, c);

            if (ship == null)
            {
                target.Board.MarkWater(r, c);
                return "Tiro na água.";
            }

            target.Board.MarkHit(r, c);
            hits[shooter]++;

            if (target.Board.IsShipSunk(ship))
            {
                shipsSunk[shooter]++;

                if (target.Board.AllShipsSunk())
                {
                    shooter.Games++;
                    shooter.Victories++;
                    target.Games++;
                    return $"Navio {ship.Type} afundado. Jogo terminado.";
                }

                return $"Navio {ship.Type} afundado.";
            }

            return $"Tiro em navio {ship.Type}.";
        }


        public string Forfeit(string[] quittingPlayers)
        {
            bool player1Quits = Array.Exists(quittingPlayers, name => name == Player1.Name);
            bool player2Quits = Array.Exists(quittingPlayers, name => name == Player2.Name);

            if (!player1Quits && !player2Quits)
                return "Jogador não participa no jogo em curso.";

            Player1.Games++;
            Player2.Games++;

            if (player1Quits && player2Quits)
            {
                CombatStarted = false;
                return "Desistência com sucesso. Jogo terminado.";
            }

            if (player1Quits)
                Player2.Victories++;
            else if (player2Quits)
                Player1.Victories++;

            CombatStarted = false;
            return "Desistência com sucesso. Jogo terminado.";
        }

        public string GenerateVisualization()
        {
            var sb = new StringBuilder();

            List<Player> players = new() { Player1, Player2 };
            players.Sort((a, b) => a.Name.CompareTo(b.Name));

            foreach (var player in players)
            {
                sb.AppendLine($"{player.Name} {totalShots[player]} {hits[player]} {shipsSunk[player]}");
                sb.AppendLine("  A B C D E F G H I J");

                for (int i = 0; i < 10; i++)
                {
                    sb.Append((i + 1).ToString().PadLeft(2));
                    for (int j = 0; j < 10; j++)
                    {
                        char symbol = '.';
                        if (player.Board.WasShot(i, j))
                        {
                            symbol = player.Board.IsShipAt(i, j) ? 'X' : '*';
                        }
                        sb.Append(" " + symbol);
                    }
                    sb.AppendLine();
                }

                sb.AppendLine();
            }

            return sb.ToString().TrimEnd();
        }

        private Player? GetPlayerByName(string name)
        {
            if (Player1.Name == name)
                return Player1;
            if (Player2.Name == name)
                return Player2;
            return null;
        }
    }
}
