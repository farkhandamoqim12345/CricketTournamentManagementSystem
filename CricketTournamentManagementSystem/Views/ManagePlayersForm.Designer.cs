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
            chkCaptain = new System.Windows.Forms.CheckBox();
            chkWicketKeeper = new System.Windows.Forms.CheckBox();
            btnSavePlayer = new System.Windows.Forms.Button();
            btnRemovePlayer = new System.Windows.Forms.Button();
            btnStats = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            dataGridPlayers = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridPlayers).BeginInit();
            SuspendLayout();

            System.Windows.Forms.Label MakeLbl(string text, int x, int y) =>
                new System.Windows.Forms.Label
                {
                    Text = text,
                    Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(10, 50, 30),
                    Location = new System.Drawing.Point(x, y),
                    AutoSize = true
                };

            Controls.Add(MakeLbl("Player Name :", 20, 24));
            Controls.Add(MakeLbl("Team :", 500, 24));
            Controls.Add(MakeLbl("Role :", 20, 68));
            Controls.Add(MakeLbl("Batting :", 500, 68));
            Controls.Add(MakeLbl("Bowling :", 20, 112));

            // txtPlayerName
            txtPlayerName.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtPlayerName.Location = new System.Drawing.Point(140, 20);
            txtPlayerName.Size = new System.Drawing.Size(220, 28);
            txtPlayerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPlayerName.PlaceholderText = "Player ka naam";
            Controls.Add(txtPlayerName);

            // cmbTeam
            cmbTeam.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbTeam.Location = new System.Drawing.Point(570, 20);
            cmbTeam.Size = new System.Drawing.Size(200, 28);
            cmbTeam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            Controls.Add(cmbTeam);

            // cmbRole
            cmbRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbRole.Location = new System.Drawing.Point(140, 64);
            cmbRole.Size = new System.Drawing.Size(220, 28);
            cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new object[] {
                "Batsman", "Bowler", "All-Rounder", "Wicket-Keeper" });
            Controls.Add(cmbRole);

            // cmbBatting
            cmbBatting.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbBatting.Location = new System.Drawing.Point(570, 64);
            cmbBatting.Size = new System.Drawing.Size(200, 28);
            cmbBatting.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbBatting.Items.AddRange(new object[] { "Right Hand", "Left Hand" });
            Controls.Add(cmbBatting);

            // cmbBowling
            cmbBowling.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbBowling.Location = new System.Drawing.Point(140, 108);
            cmbBowling.Size = new System.Drawing.Size(220, 28);
            cmbBowling.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbBowling.Items.AddRange(new object[] {
                "Right Arm Fast", "Left Arm Fast",
                "Right Arm Spin", "Left Arm Spin", "N/A" });
            Controls.Add(cmbBowling);

            // chkCaptain
            chkCaptain.Text = "👑  Captain";
            chkCaptain.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            chkCaptain.ForeColor = System.Drawing.Color.FromArgb(10, 50, 30);
            chkCaptain.Location = new System.Drawing.Point(400, 110);
            chkCaptain.AutoSize = true;
            Controls.Add(chkCaptain);

            // chkWicketKeeper
            chkWicketKeeper.Text = "🧤  Wicket Keeper";
            chkWicketKeeper.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            chkWicketKeeper.ForeColor = System.Drawing.Color.FromArgb(10, 50, 30);
            chkWicketKeeper.Location = new System.Drawing.Point(530, 110);
            chkWicketKeeper.AutoSize = true;
            Controls.Add(chkWicketKeeper);

            // btnSavePlayer
            btnSavePlayer.Text = "💾  Save Player";
            btnSavePlayer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnSavePlayer.BackColor = System.Drawing.Color.FromArgb(10, 50, 30);
            btnSavePlayer.ForeColor = System.Drawing.Color.White;
            btnSavePlayer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSavePlayer.FlatAppearance.BorderSize = 0;
            btnSavePlayer.Location = new System.Drawing.Point(20, 155);
            btnSavePlayer.Size = new System.Drawing.Size(145, 38);
            btnSavePlayer.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSavePlayer.Click += btnSavePlayer_Click;
            Controls.Add(btnSavePlayer);

            // btnRemovePlayer
            btnRemovePlayer.Text = "🗑  Remove";
            btnRemovePlayer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnRemovePlayer.BackColor = System.Drawing.Color.FromArgb(180, 30, 30);
            btnRemovePlayer.ForeColor = System.Drawing.Color.White;
            btnRemovePlayer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRemovePlayer.FlatAppearance.BorderSize = 0;
            btnRemovePlayer.Location = new System.Drawing.Point(178, 155);
            btnRemovePlayer.Size = new System.Drawing.Size(120, 38);
            btnRemovePlayer.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRemovePlayer.Click += btnRemovePlayer_Click;
            Controls.Add(btnRemovePlayer);

            // btnStats
            btnStats.Text = "📊  Player Stats";
            btnStats.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnStats.BackColor = System.Drawing.Color.FromArgb(0, 100, 160);
            btnStats.ForeColor = System.Drawing.Color.White;
            btnStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnStats.FlatAppearance.BorderSize = 0;
            btnStats.Location = new System.Drawing.Point(310, 155);
            btnStats.Size = new System.Drawing.Size(145, 38);
            btnStats.Cursor = System.Windows.Forms.Cursors.Hand;
            btnStats.Click += btnStats_Click;
            Controls.Add(btnStats);

            // btnClear
            btnClear.Text = "✖  Clear";
            btnClear.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnClear.BackColor = System.Drawing.Color.FromArgb(100, 100, 100);
            btnClear.ForeColor = System.Drawing.Color.White;
            btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Location = new System.Drawing.Point(468, 155);
            btnClear.Size = new System.Drawing.Size(100, 38);
            btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            btnClear.Click += btnClear_Click;
            Controls.Add(btnClear);

            // Grid heading
            Controls.Add(new System.Windows.Forms.Label
            {
                Text = "📋  Registered Players",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(10, 50, 30),
                Location = new System.Drawing.Point(20, 208),
                AutoSize = true
            });

            // dataGridPlayers
            dataGridPlayers.Location = new System.Drawing.Point(20, 235);
            dataGridPlayers.Size = new System.Drawing.Size(940, 230);
            dataGridPlayers.ReadOnly = true;
            dataGridPlayers.AllowUserToAddRows = false;
            dataGridPlayers.RowHeadersVisible = false;
            dataGridPlayers.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dataGridPlayers.BackgroundColor = System.Drawing.Color.White;
            dataGridPlayers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dataGridPlayers.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridPlayers.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridPlayers.ColumnHeadersDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(10, 50, 30);
            dataGridPlayers.ColumnHeadersDefaultCellStyle.ForeColor =
                System.Drawing.Color.White;
            dataGridPlayers.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridPlayers.AlternatingRowsDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(240, 248, 243);
            Controls.Add(dataGridPlayers);

            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 250, 247);
            ClientSize = new System.Drawing.Size(980, 490);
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
        private System.Windows.Forms.CheckBox chkCaptain;
        private System.Windows.Forms.CheckBox chkWicketKeeper;
        private System.Windows.Forms.Button btnSavePlayer;
        private System.Windows.Forms.Button btnRemovePlayer;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dataGridPlayers;
    }
}