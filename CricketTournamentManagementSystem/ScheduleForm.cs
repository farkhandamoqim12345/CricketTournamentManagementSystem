using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using CricketTournamentManagementSystem.Database;

namespace CricketTournamentManagementSystem
{
    public partial class ScheduleForm : Form
    {
        public ScheduleForm()
        {
            InitializeComponent();
        }

        private void ScheduleForm_Load(object sender, EventArgs e)
        {
            this.Text = "Match Schedule";
            LoadSchedule();
        }

        private void LoadSchedule()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData(@"
                    SELECT 
                        CONVERT(NVARCHAR, m.MatchDate, 106) AS [Date],
                        DATENAME(WEEKDAY, m.MatchDate)       AS [Day],
                        t1.TeamName                          AS [Team 1],
                        'VS'                                 AS [vs],
                        t2.TeamName                          AS [Team 2],
                        m.Venue,
                        m.Status,
                        ISNULL(m.Team1Score, '—')            AS [Score 1],
                        ISNULL(m.Team2Score, '—')            AS [Score 2]
                    FROM Matches m
                    JOIN Teams t1 ON m.Team1Id = t1.TeamId
                    JOIN Teams t2 ON m.Team2Id = t2.TeamId
                    ORDER BY m.MatchDate ASC");

                gridSchedule.DataSource = dt;

                // Color rows by status
                foreach (DataGridViewRow row in gridSchedule.Rows)
                {
                    string status = row.Cells["Status"].Value?.ToString() ?? "";
                    if (status == "Completed")
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(10, 80, 10);
                    }
                    else if (status == "Live")
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 200);
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(150, 80, 0);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSchedule();
        }
    }
}