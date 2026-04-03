using System;
using BatalhaNaval.Interfaces;

namespace BatalhaNaval
{
    public class CommandHandler : ICommandHandler
    {
        private Game game = new Game();

        public string Process(string input)
        {
            string[] tokens = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (tokens.Length == 0)
                return "Instrução inválida.";

            string command = tokens[0];

            switch (command)
            {
                case "RJ":
                    return HandleRegisterPlayer(tokens);
                case "EJ":
                    return HandleRemovePlayer(tokens);
                case "LJ":
                    return HandleListPlayers(tokens);
                case "IJ":
                    return HandleStartGame(tokens);
                case "IC":
                    return HandleStartCombat(tokens);
                case "D":
                    return HandleForfeit(tokens);
                case "CN":
                    return HandlePlaceShip(tokens);
                case "RN":
                    return HandleRemoveShip(tokens);
                case "T":
                    return HandleFireShot(tokens);
                case "V":
                    return HandleVisualize(tokens);
                default:
                    return "Instrução inválida.";
            }
        }
        
        private string HandleRegisterPlayer(string[] tokens)
        {
            if (tokens.Length != 2)
                return "Instrução inválida.";

            string name = tokens[1];
            return game.RegisterPlayer(name);
        }

        private string HandleRemovePlayer(string[] tokens)
        {
            if (tokens.Length != 2)
                return "Instrução inválida.";

            string name = tokens[1];
            return game.RemovePlayer(name);
        }

        private string HandleListPlayers(string[] tokens)
        {
            if (tokens.Length != 1)
                return "Instrução inválida.";

            return game.ListPlayers();
        }

        private string HandleStartGame(string[] tokens)
        {
            if (tokens.Length != 3)
                return "Instrução inválida.";

            string name1 = tokens[1];
            string name2 = tokens[2];
            return game.StartGame(name1, name2);
        }

        private string HandleStartCombat(string[] tokens)
        {
            if (tokens.Length != 1)
                return "Instrução inválida.";

            return game.StartCombat();
        }

        private string HandleForfeit(string[] tokens)
        {
            if (tokens.Length < 2 || tokens.Length > 3)
                return "Instrução inválida.";

            string[] names = tokens[1..];
            return game.Forfeit(names);
        }

        private string HandlePlaceShip(string[] tokens)
        {
            if (tokens.Length != 5 && tokens.Length != 6)
                return "Instrução inválida.";

            string name = tokens[1];
            string type = tokens[2];
            if (!int.TryParse(tokens[3], out int row))
                return "Instrução inválida.";

            char column = tokens[4][0];
            string? orientation = tokens.Length == 6 ? tokens[5] : null;

            return game.PlaceShip(name, type, row, column, orientation);
        }

        private string HandleRemoveShip(string[] tokens)
        {
            if (tokens.Length != 4)
                return "Instrução inválida.";

            string name = tokens[1];
            if (!int.TryParse(tokens[2], out int row))
                return "Instrução inválida.";

            char column = tokens[3][0];

            return game.RemoveShip(name, row, column);
        }

        private string HandleFireShot(string[] tokens)
        {
            if (tokens.Length != 4)
                return "Instrução inválida.";

            string name = tokens[1];
            if (!int.TryParse(tokens[2], out int row))
                return "Instrução inválida.";

            char column = tokens[3][0];

            return game.FireShot(name, row, column);
        }

        private string HandleVisualize(string[] tokens)
        {
            if (tokens.Length != 1)
                return "Instrução inválida.";

            return game.Visualize();
        }
    }
}
