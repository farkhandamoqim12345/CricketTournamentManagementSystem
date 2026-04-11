using System;
using System.Windows.Forms;
using CricketTournamentManagementSystem.Database;

namespace CricketTournamentManagementSystem
{
    public partial class StandingsForm : Form
    {
        public StandingsForm()
        {
            InitializeComponent();
        }

        private void StandingsForm_Load(object sender, EventArgs e)
        {
            this.Text = "Points Table / Standings";
            LoadStandings();
        }

        private void LoadStandings()
        {
            try
            {
                DbHelper db = new DbHelper();
                var dt = db.GetData(@"
                    SELECT t.TeamName AS Team,
                           s.Played, s.Won, s.Lost,
                           s.Points AS Pts
                    FROM Standings s
                    JOIN Teams t ON s.TeamId = t.TeamId
                    ORDER BY s.Points DESC, s.Won DESC");
                gridStandings.DataSource = dt;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}