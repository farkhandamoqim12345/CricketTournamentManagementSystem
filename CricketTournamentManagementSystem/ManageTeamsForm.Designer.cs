namespace CricketTournamentManagementSystem
{
    partial class ManageTeamsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtTeamName = new System.Windows.Forms.TextBox();
            txtCoach = new System.Windows.Forms.TextBox();
            btnSaveTeam = new System.Windows.Forms.Button();
            btnRemoveTeam = new System.Windows.Forms.Button();
            dataGridTeams = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridTeams).BeginInit();
            SuspendLayout();

            // Team Name label
            var lblTeamName = new System.Windows.Forms.Label
            {
                Text = "Team Name :",
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(10, 50, 30),
                Location = new System.Drawing.Point(20, 24),
                AutoSize = true
            };
            Controls.Add(lblTeamName);

            // Coach label
            var lblCoach = new System.Windows.Forms.Label
            {
                Text = "Coach :",
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(10, 50, 30),
                Location = new System.Drawing.Point(20, 68),
                AutoSize = true
            };
            Controls.Add(lblCoach);

            // txtTeamName
            txtTeamName.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtTeamName.Location = new System.Drawing.Point(140, 20);
            txtTeamName.Size = new System.Drawing.Size(220, 28);
            txtTeamName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtTeamName.PlaceholderText = "Team ka naam likhein";
            Controls.Add(txtTeamName);

            // txtCoach
            txtCoach.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtCoach.Location = new System.Drawing.Point(140, 64);
            txtCoach.Size = new System.Drawing.Size(220, 28);
            txtCoach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtCoach.PlaceholderText = "Coach ka naam likhein";
            txtCoach.TextChanged += txtCoach_TextChanged;
            Controls.Add(txtCoach);

            // btnSaveTeam
            btnSaveTeam.Text = "💾  Save Team";
            btnSaveTeam.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnSaveTeam.BackColor = System.Drawing.Color.FromArgb(10, 50, 30);
            btnSaveTeam.ForeColor = System.Drawing.Color.White;
            btnSaveTeam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSaveTeam.FlatAppearance.BorderSize = 0;
            btnSaveTeam.Location = new System.Drawing.Point(140, 108);
            btnSaveTeam.Size = new System.Drawing.Size(140, 38);
            btnSaveTeam.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSaveTeam.Click += btnSaveTeam_Click;
            Controls.Add(btnSaveTeam);

            // btnRemoveTeam
            btnRemoveTeam.Text = "🗑  Remove Team";
            btnRemoveTeam.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnRemoveTeam.BackColor = System.Drawing.Color.FromArgb(180, 30, 30);
            btnRemoveTeam.ForeColor = System.Drawing.Color.White;
            btnRemoveTeam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRemoveTeam.FlatAppearance.BorderSize = 0;
            btnRemoveTeam.Location = new System.Drawing.Point(295, 108);
            btnRemoveTeam.Size = new System.Drawing.Size(155, 38);
            btnRemoveTeam.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRemoveTeam.Click += btnRemoveTeam_Click;
            Controls.Add(btnRemoveTeam);

            // Grid heading label
            var lblGrid = new System.Windows.Forms.Label
            {
                Text = "📋  Registered Teams",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(10, 50, 30),
                Location = new System.Drawing.Point(20, 162),
                AutoSize = true
            };
            Controls.Add(lblGrid);

            // dataGridTeams
            dataGridTeams.Location = new System.Drawing.Point(20, 190);
            dataGridTeams.Size = new System.Drawing.Size(740, 220);
            dataGridTeams.ReadOnly = true;
            dataGridTeams.AllowUserToAddRows = false;
            dataGridTeams.RowHeadersVisible = false;
            dataGridTeams.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dataGridTeams.BackgroundColor = System.Drawing.Color.White;
            dataGridTeams.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dataGridTeams.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridTeams.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridTeams.ColumnHeadersDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(10, 50, 30);
            dataGridTeams.ColumnHeadersDefaultCellStyle.ForeColor =
                System.Drawing.Color.White;
            dataGridTeams.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridTeams.AlternatingRowsDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(240, 248, 243);
            Controls.Add(dataGridTeams);

            // Form settings
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 250, 247);
            ClientSize = new System.Drawing.Size(780, 430);
            Name = "ManageTeamsForm";
            Text = "Manage Teams";
            Load += ManageTeamsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridTeams).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtTeamName;
        private System.Windows.Forms.TextBox txtCoach;
        private System.Windows.Forms.Button btnSaveTeam;
        private System.Windows.Forms.Button btnRemoveTeam;
        private System.Windows.Forms.DataGridView dataGridTeams;
    }
}