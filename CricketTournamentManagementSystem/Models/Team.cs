namespace CricketTournamentManagementSystem.Models
{
    public class Team
    {
        public int TeamID { get; set; }

        // ? lagane se error khatam ho jaye ga
        public string? TeamName { get; set; }
        public string? Coach { get; set; }
    }
}