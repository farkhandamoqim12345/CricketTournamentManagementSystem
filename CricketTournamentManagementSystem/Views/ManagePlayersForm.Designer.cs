namespace CricketTournamentManagementSystem.Views
{
    partial class ManagePlayersForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtPlayerName = new System.Windows.Forms.TextBox();
            cmbTeam = new System.Windows.Forms.ComboBox();
            cmbRole = new System.Windows.Forms.ComboBox();
            cmbBatting = new System.Windows.Forms.ComboBox();
            cmbBowling = new System.Windows.Forms.ComboBox();
            btnSavePlayer = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            dataGridPlayers = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridPlayers).BeginInit();
            SuspendLayout();

            int col1 = 30, col2 = 200, col3 = 480, col4 = 650;
            int row1 = 25, row2 = 75, row3 = 125, row4 = 175;

            // ── Helper: make a bold green label ──────────────────────────
            System.Windows.Forms.Label MakeLabel(string text, int x, int y)
            {
                return new System.Windows.Forms.Label
                {
                    Text = text,
                    Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(15, 68, 40),
                    Location = new System.Drawing.Point(x, y + 4),
                    AutoSize = true
                };
            }

            Controls.Add(MakeLabel("Player Name :", col1, row1));
            Controls.Add(MakeLabel("Team :", col3, row1));
            Controls.Add(MakeLabel("Role :", col1, row2));
            Controls.Add(MakeLabel("Batting :", col3, row2));
            Controls.Add(MakeLabel("Bowling :", col1, row3));

            // txtPlayerName
            txtPlayerName.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtPlayerName.Location = new System.Drawing.Point(col2, row1);
            txtPlayerName.Size = new System.Drawing.Size(220, 28);
            txtPlayerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            Controls.Add(txtPlayerName);

            // cmbTeam
            cmbTeam.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbTeam.Location = new System.Drawing.Point(col4, row1);
            cmbTeam.Size = new System.Drawing.Size(220, 28);
            cmbTeam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            Controls.Add(cmbTeam);

            // cmbRole
            cmbRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbRole.Location = new System.Drawing.Point(col2, row2);
            cmbRole.Size = new System.Drawing.Size(220, 28);
            cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new object[] {
                "Batsman", "Bowler", "All-Rounder", "Wicket-Keeper" });
            Controls.Add(cmbRole);

            // cmbBatting
            cmbBatting.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbBatting.Location = new System.Drawing.Point(col4, row2);
            cmbBatting.Size = new System.Drawing.Size(220, 28);
            cmbBatting.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbBatting.Items.AddRange(new object[] { "Right Hand", "Left Hand" });
            Controls.Add(cmbBatting);

            // cmbBowling
            cmbBowling.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbBowling.Location = new System.Drawing.Point(col2, row3);
            cmbBowling.Size = new System.Drawing.Size(220, 28);
            cmbBowling.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbBowling.Items.AddRange(new object[] {
                "Right Arm Fast", "Left Arm Fast", "Right Arm Spin",
                "Left Arm Spin", "N/A" });
            Controls.Add(cmbBowling);

            // btnSavePlayer
            btnSavePlayer.Text = "💾  Save Player";
            btnSavePlayer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnSavePlayer.BackColor = System.Drawing.Color.FromArgb(15, 68, 40);
            btnSavePlayer.ForeColor = System.Drawing.Color.White;
            btnSavePlayer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSavePlayer.FlatAppearance.BorderSize = 0;
            btnSavePlayer.Location = new System.Drawing.Point(col2, row4);
            btnSavePlayer.Size = new System.Drawing.Size(160, 38);
            btnSavePlayer.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSavePlayer.Click += btnSavePlayer_Click;
            Controls.Add(btnSavePlayer);

            // btnClear
            btnClear.Text = "🗑  Clear";
            btnClear.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnClear.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnClear.ForeColor = System.Drawing.Color.White;
            btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Location = new System.Drawing.Point(col2 + 175, row4);
            btnClear.Size = new System.Drawing.Size(120, 38);
            btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            btnClear.Click += btnClear_Click;
            Controls.Add(btnClear);

            // Players list heading label
            var lblList = new System.Windows.Forms.Label
            {
                Text = "📋  Registered Players",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(15, 68, 40),
                Location = new System.Drawing.Point(col1, 235),
                AutoSize = true
            };
            Controls.Add(lblList);

            // dataGridPlayers
            dataGridPlayers.Location = new System.Drawing.Point(col1, 262);
            dataGridPlayers.Size = new System.Drawing.Size(910, 220);
            dataGridPlayers.ReadOnly = true;
            dataGridPlayers.AllowUserToAddRows = false;
            dataGridPlayers.RowHeadersVisible = false;
            dataGridPlayers.BackgroundColor = System.Drawing.Color.White;
            dataGridPlayers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dataGridPlayers.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridPlayers.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridPlayers.ColumnHeadersDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(15, 68, 40);
            dataGridPlayers.ColumnHeadersDefaultCellStyle.ForeColor =
                System.Drawing.Color.White;
            dataGridPlayers.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridPlayers.AlternatingRowsDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(240, 248, 243);
            Controls.Add(dataGridPlayers);

            // Form settings
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 250, 247);
            ClientSize = new System.Drawing.Size(972, 500);
            Name = "ManagePlayersForm";
            Text = "Manage Players";
            Load += ManagePlayersForm_Load;

            ((System.ComponentModel.ISupportInitialize)dataGridPlayers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtPlayerName;
        private System.Windows.Forms.ComboBox cmbTeam;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.ComboBox cmbBatting;
        private System.Windows.Forms.ComboBox cmbBowling;
        private System.Windows.Forms.Button btnSavePlayer;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dataGridPlayers;
    }
}