namespace CricketTournamentManagementSystem
{
    partial class UserDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblWelcome = new System.Windows.Forms.Label();
            panelTop = new System.Windows.Forms.Panel();
            panelStats = new System.Windows.Forms.Panel();
            cardTeams = new System.Windows.Forms.Panel();
            cardPlayers = new System.Windows.Forms.Panel();
            lblTeamCount = new System.Windows.Forms.Label();
            lblPlayerCount = new System.Windows.Forms.Label();
            tabMain = new System.Windows.Forms.TabControl();
            tabTeams = new System.Windows.Forms.TabPage();
            tabPlayers = new System.Windows.Forms.TabPage();
            gridTeams = new System.Windows.Forms.DataGridView();
            gridPlayers = new System.Windows.Forms.DataGridView();
            btnLogout = new System.Windows.Forms.Button();

            panelTop.SuspendLayout();
            panelStats.SuspendLayout();
            tabMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridTeams).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridPlayers).BeginInit();
            SuspendLayout();

            // panelTop
            panelTop.BackColor = System.Drawing.Color.FromArgb(10, 50, 30);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Height = 55;
            panelTop.Controls.Add(lblWelcome);
            panelTop.Controls.Add(btnLogout);

            // lblWelcome
            lblWelcome.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblWelcome.ForeColor = System.Drawing.Color.White;
            lblWelcome.Location = new System.Drawing.Point(20, 15);
            lblWelcome.Size = new System.Drawing.Size(700, 28);
            lblWelcome.Text = "Welcome";

            // btnLogout
            btnLogout.Text = "Logout";
            btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnLogout.BackColor = System.Drawing.Color.FromArgb(180, 30, 30);
            btnLogout.ForeColor = System.Drawing.Color.White;
            btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Size = new System.Drawing.Size(80, 30);
            btnLogout.Location = new System.Drawing.Point(980, 13);
            btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLogout.Click += btnLogout_Click;

            // stat card helper
            System.Windows.Forms.Panel MakeCard(string labelText, System.Windows.Forms.Label countLbl, int x)
            {
                var card = new System.Windows.Forms.Panel
                {
                    BackColor = System.Drawing.Color.White,
                    Location = new System.Drawing.Point(x, 10),
                    Size = new System.Drawing.Size(180, 80)
                };
                var lbl = new System.Windows.Forms.Label
                {
                    Text = labelText,
                    Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.Gray,
                    Location = new System.Drawing.Point(12, 10),
                    AutoSize = true
                };
                countLbl.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
                countLbl.ForeColor = System.Drawing.Color.FromArgb(10, 50, 30);
                countLbl.Location = new System.Drawing.Point(12, 32);
                countLbl.AutoSize = true;
                countLbl.Text = "0";
                card.Controls.Add(lbl);
                card.Controls.Add(countLbl);
                return card;
            }

            // panelStats
            panelStats.BackColor = System.Drawing.Color.FromArgb(235, 245, 238);
            panelStats.Dock = System.Windows.Forms.DockStyle.Top;
            panelStats.Height = 100;
            panelStats.Controls.Add(MakeCard("TOTAL TEAMS", lblTeamCount, 20));
            panelStats.Controls.Add(MakeCard("TOTAL PLAYERS", lblPlayerCount, 220));

            // grid style helper
            void StyleGrid(System.Windows.Forms.DataGridView g)
            {
                g.ReadOnly = true;
                g.AllowUserToAddRows = false;
                g.RowHeadersVisible = false;
                g.BackgroundColor = System.Drawing.Color.White;
                g.BorderStyle = System.Windows.Forms.BorderStyle.None;
                g.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
                g.Font = new System.Drawing.Font("Segoe UI", 10F);
                g.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(10, 50, 30);
                g.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                g.ColumnHeadersDefaultCellStyle.Font =
                    new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                g.AlternatingRowsDefaultCellStyle.BackColor =
                    System.Drawing.Color.FromArgb(240, 248, 243);
                g.Dock = System.Windows.Forms.DockStyle.Fill;
            }

            StyleGrid(gridTeams);
            StyleGrid(gridPlayers);

            // tabs
            tabTeams.Text = "🏏  Teams";
            tabTeams.Controls.Add(gridTeams);
            tabPlayers.Text = "👤  Players";
            tabPlayers.Controls.Add(gridPlayers);

            tabMain.Controls.Add(tabTeams);
            tabMain.Controls.Add(tabPlayers);
            tabMain.Font = new System.Drawing.Font("Segoe UI", 10F);
            tabMain.Location = new System.Drawing.Point(10, 165);
            tabMain.Size = new System.Drawing.Size(1060, 420);
            tabMain.Anchor = System.Windows.Forms.AnchorStyles.Top |
                               System.Windows.Forms.AnchorStyles.Left |
                               System.Windows.Forms.AnchorStyles.Right |
                               System.Windows.Forms.AnchorStyles.Bottom;

            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 250, 247);
            ClientSize = new System.Drawing.Size(1100, 620);
            Controls.Add(tabMain);
            Controls.Add(panelStats);
            Controls.Add(panelTop);
            Name = "UserDashboardForm";
            Text = "Cricket Tournament Manager - User View";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Load += UserDashboardForm_Load;

            panelTop.ResumeLayout(false);
            panelStats.ResumeLayout(false);
            tabMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridTeams).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridPlayers).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Panel cardTeams;
        private System.Windows.Forms.Panel cardPlayers;
        private System.Windows.Forms.Label lblTeamCount;
        private System.Windows.Forms.Label lblPlayerCount;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabTeams;
        private System.Windows.Forms.TabPage tabPlayers;
        private System.Windows.Forms.DataGridView gridTeams;
        private System.Windows.Forms.DataGridView gridPlayers;
        private System.Windows.Forms.Button btnLogout;
    }
}