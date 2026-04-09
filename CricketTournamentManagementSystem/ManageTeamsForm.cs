using System;
using System.Windows.Forms;
// Is line se DbHelper ka error khatam ho jata hai
using CricketTournamentManagementSystem.Database;

namespace CricketTournamentManagementSystem
{
    public partial class ManageTeamsForm : Form
    {
        public ManageTeamsForm()
        {
            InitializeComponent();
        }

        private void ManageTeamsForm_Load(object sender, EventArgs e)
        {
            // Form load hote waqt agar kuch default settings karni hon
        }

        private void btnSaveTeam_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. TextBoxes se data lena
                string teamName = txtTeamName.Text.Trim();
                string coachName = txtCoach.Text.Trim();

                // 2. Validation
                if (string.IsNullOrEmpty(teamName) || string.IsNullOrEmpty(coachName))
                {
                    MessageBox.Show("Meherbani karke Team Name aur Coach dono likhein!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. SQL Query
                string query = $"INSERT INTO Teams (TeamName, Coach) VALUES ('{teamName}', '{coachName}')";

                // 4. DbHelper ka istemal
                DbHelper db = new DbHelper();
                db.ExecuteQuery(query);

                // 5. Success Message
                MessageBox.Show($"{teamName} has been saved successfully! ✅", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 6. Boxes khali karna
                txtTeamName.Clear();
                txtCoach.Clear();
                txtTeamName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data save nahi ho saka: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ZAROORI: Ye function yahan hona chahiye takay 'CS0103' error na aaye
        private void txtCoach_TextChanged(object sender, EventArgs e)
        {
            // Isay khali rehne dein
        }
    }
}