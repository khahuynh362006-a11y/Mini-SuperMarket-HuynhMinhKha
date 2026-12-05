namespace MiniSupermarket.WinForms
{
    internal static class SessionManager
    {
        public static string JwtToken { get; private set; } = string.Empty;
        public static string CurrentRole { get; private set; } = string.Empty;
        public static string CurrentUsername { get; private set; } = string.Empty;

        public static void Start(string token, string role, string username)
        {
            JwtToken = token;
            CurrentRole = role;
            CurrentUsername = username;
        }

        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
            CurrentUsername = string.Empty;
        }
    }
}
