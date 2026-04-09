namespace CricketTournamentManagementSystem
{
    // Ye class poori app mein logged-in user ka data rakhti hai
    public static class SessionManager
    {
        public static int UserId { get; set; }
        public static string Username { get; set; } = "";
        public static string FullName { get; set; } = "";
        public static string Role { get; set; } = ""; // "admin" ya "user"

        public static bool IsAdmin => Role == "admin";

        public static void Clear()
        {
            UserId = 0;
            Username = "";
            FullName = "";
            Role = "";
        }
    }
}