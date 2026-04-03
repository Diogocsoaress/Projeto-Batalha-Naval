namespace BatalhaNaval.Interfaces
{
    public interface IGame
    {
        string RegisterPlayer(string name);
        string RemovePlayer(string name);
        string ListPlayers();
        string StartGame(string name1, string name2);
        string StartCombat();
        string PlaceShip(string name, string type, int row, char column, string? orientation);
        string RemoveShip(string name, int row, char column);
        string FireShot(string name, int row, char column);
        string Visualize();
    }
}
