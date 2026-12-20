public static class PlayerSession
{
    public static int CurrentPlayerId { get; private set; } = -1;
    public static string Username { get; private set; } = string.Empty;
    public static bool IsLoggedIn => CurrentPlayerId > 0;

    public static void SetPlayer(int id, string username)
    {
        CurrentPlayerId = id;
        Username = username;
    }

    public static void Logout()
    {
        CurrentPlayerId = -1;
        Username = string.Empty;
    }
}