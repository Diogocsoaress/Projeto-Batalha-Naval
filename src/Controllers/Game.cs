using System.Collections.Generic;
using System.Text;
using BatalhaNaval.Interfaces;

namespace BatalhaNaval
{
    public class Game : IGame
    {
        private Dictionary<string, Player> players = new();
        private GameSession? currentSession = null;

        public string RegisterPlayer(string name)
        {
            if (players.ContainsKey(name))
                return "Jogador existente.";

            players[name] = new Player(name);
            return "Jogador registado com sucesso.";
        }

        public string RemovePlayer(string name)
        {
            if (!players.ContainsKey(name))
                return "Jogador não existente.";

            if (IsPlayerInCurrentGame(name))
                return "Jogador participa no jogo em curso.";

            players.Remove(name);
            return "Jogador removido com sucesso.";
        }

        public string ListPlayers()
        {
            if (players.Count == 0)
                return "Não existem jogadores registados.";

            var sortedList = new List<Player>(players.Values);
            sortedList.Sort((a, b) => a.Name.CompareTo(b.Name));

            var sb = new StringBuilder();
            foreach (var player in sortedList)
            {
                sb.AppendLine($"{player.Name} {player.Games} {player.Victories}");
            }

            return sb.ToString().TrimEnd();
        }

        public string StartGame(string name1, string name2)
        {
            if (!players.ContainsKey(name1) || !players.ContainsKey(name2))
                return "Jogador não registado.";

            if (currentSession != null)
                return "Existe um jogo em curso.";

            Player player1 = players[name1];
            Player player2 = players[name2];

            player1.Board.Clear();
            player2.Board.Clear();

            foreach (ShipType type in System.Enum.GetValues(typeof(ShipType)))
            {
                player1.ShipsPlaced[type] = 0;
                player2.ShipsPlaced[type] = 0;
            }

            string nameA = string.Compare(player1.Name, player2.Name) <= 0 ? player1.Name : player2.Name;
            string nameB = string.Compare(player1.Name, player2.Name) > 0 ? player2.Name : player1.Name;

            currentSession = new GameSession(player1, player2);

            string board1 = player1.Board.PrintPlacementBoard();
            string board2 = player2.Board.PrintPlacementBoard();

            return $"Jogo iniciado entre {nameA} e {nameB}.\n\n" +
                   $"{player1.Name}:\n{board1}\n" +
                   $"{player2.Name}:\n{board2}";
        }

        public string StartCombat()
        {
            if (currentSession == null)
                return "Não existe jogo em curso.";

            if (!currentSession.AllShipsPlaced(out string report))
            {
                string board1 = currentSession.Player1.Board.PrintPlacementBoard();
                string board2 = currentSession.Player2.Board.PrintPlacementBoard();

                return $"Navios não colocados.\n{report}\n\n" +
                       $"{currentSession.Player1.Name}:\n{board1}\n" +
                       $"{currentSession.Player2.Name}:\n{board2}";
            }

            currentSession.CombatStarted = true;
            return "Combate iniciado.";
        }

        public string Forfeit(string[] names)
        {
            if (currentSession == null)
                return "Não existe jogo em curso.";

            string resultado = currentSession.Forfeit(names);

            if (resultado.Contains("Jogo terminado."))
            {
                currentSession.Player1.Board.Clear();
                currentSession.Player2.Board.Clear();

                foreach (ShipType type in System.Enum.GetValues(typeof(ShipType)))
                {
                    currentSession.Player1.ShipsPlaced[type] = 0;
                    currentSession.Player2.ShipsPlaced[type] = 0;
                }

                currentSession = null;
            }

            return resultado;
        }

        public string PlaceShip(string name, string type, int row, char column, string? orientation)
        {
            if (currentSession == null)
                return "Não existe jogo em curso.";

            return currentSession.PlaceShip(name, type, row, column, orientation);
        }

        public string RemoveShip(string name, int row, char column)
        {
            if (currentSession == null)
                return "Não existe jogo em curso.";

            return currentSession.RemoveShip(name, row, column);
        }

        public string FireShot(string name, int row, char column)
        {
            if (currentSession == null)
                return "Não existe jogo em curso.";

            if (!currentSession.CombatStarted)
                return "Jogo em curso sem combate iniciado.";

            string resultado = currentSession.Shoot(name, row, column);

            if (resultado.Contains("Jogo terminado."))
            {
                currentSession.Player1.Board.Clear();
                currentSession.Player2.Board.Clear();

                foreach (ShipType type in System.Enum.GetValues(typeof(ShipType)))
                {
                    currentSession.Player1.ShipsPlaced[type] = 0;
                    currentSession.Player2.ShipsPlaced[type] = 0;
                }

                currentSession = null;
            }

            return resultado;
        }

        public string Visualize()
        {
            if (currentSession == null)
                return "Não existe jogo em curso.";

            if (!currentSession.CombatStarted)
                return "Jogo em curso sem combate iniciado.";

            return currentSession.GenerateVisualization();
        }

        private bool IsPlayerInCurrentGame(string name)
        {
            return currentSession != null &&
                   (currentSession.Player1.Name.Equals(name, System.StringComparison.OrdinalIgnoreCase) ||
                    currentSession.Player2.Name.Equals(name, System.StringComparison.OrdinalIgnoreCase));
        }
    }
}
