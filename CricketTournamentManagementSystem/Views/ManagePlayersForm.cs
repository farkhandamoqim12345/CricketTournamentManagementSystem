using System;
using System.Data;
using System.Windows.Forms;
using CricketTournamentManagementSystem.Database;

namespace CricketTournamentManagementSystem.Views
{
    public partial class ManagePlayersForm : Form
    {
        public ManagePlayersForm()
        {
            InitializeComponent();
        }

        private void ManagePlayersForm_Load(object sender, EventArgs e)
        {
            this.Text = "Manage Players";
            LoadTeamsDropdown();
            LoadPlayers();
        }

        // Teams ko dropdown mein load karo
        private void LoadTeamsDropdown()
        {
            try
            {
                DbHelper db = new DbHelper();
                DataTable dt = db.GetData("SELECT TeamId, TeamName FROM Teams");
                cmbTeam.DataSource = dt;
                cmbTeam.DisplayMember = "TeamName";
                cmbTeam.ValueMember = "TeamId";
                cmbTeam.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Dropdown error: " + ex.Message);
            }
        }

        // Players list load karo
        private void LoadPlayers()
        {
            try
            {
                DbHelper db = new DbHelper();
                string query = @"SELECT p.PlayerId, p.PlayerName, p.Role, p.BattingStyle, 
                                        p.BowlingStyle, t.TeamName 
                                 FROM Players p 
                                 LEFT JOIN Teams t ON p.TeamId = t.TeamId 
                                 ORDER BY p.PlayerId DESC";
                DataTable dt = db.GetData(query);
                dataGridPlayers.DataSource = dt;

                if (dataGridPlayers.Columns.Count > 0)
                {
                    dataGridPlayers.Columns["PlayerId"].HeaderText = "ID";
                    dataGridPlayers.Columns["PlayerName"].HeaderText = "Player Name";
                    dataGridPlayers.Columns["Role"].HeaderText = "Role";
                    dataGridPlayers.Columns["BattingStyle"].HeaderText = "Batting";
                    dataGridPlayers.Columns["BowlingStyle"].HeaderText = "Bowling";
                    dataGridPlayers.Columns["TeamName"].HeaderText = "Team";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Load error: " + ex.Message);
            }
        }

        private void btnSavePlayer_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtPlayerName.Text.Trim();
                string role = cmbRole.Text.Trim();
                string batting = cmbBatting.Text.Trim();
                string bowling = cmbBowling.Text.Trim();

                if (string.IsNullOrEmpty(name) || cmbTeam.SelectedIndex == -1)
                {
                    MessageBox.Show("Player Name aur Team select karna zaroori hai!", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int teamId = (int)cmbTeam.SelectedValue;
                string query = $@"INSERT INTO Players (PlayerName, Role, BattingStyle, BowlingStyle, TeamId) 
                                  VALUES ('{name}', '{role}', '{batting}', '{bowling}', {teamId})";

                DbHelper db = new DbHelper();
                db.ExecuteQuery(query);

                MessageBox.Show($"✅ {name} save ho gaye!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtPlayerName.Clear();
                cmbTeam.SelectedIndex = -1;
                cmbRole.SelectedIndex = -1;
                cmbBatting.SelectedIndex = -1;
                cmbBowling.SelectedIndex = -1;
                LoadPlayers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPlayerName.Clear();
            cmbTeam.SelectedIndex = -1;
            cmbRole.SelectedIndex = -1;
            cmbBatting.SelectedIndex = -1;
            cmbBowling.SelectedIndex = -1;
            txtPlayerName.Focus();
        }
    }
}