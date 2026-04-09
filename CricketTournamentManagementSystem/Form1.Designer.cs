namespace CricketTournamentManagementSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panel1 = new System.Windows.Forms.Panel();
            button1 = new System.Windows.Forms.Button();
            button2 = new System.Windows.Forms.Button();
            panel3 = new System.Windows.Forms.Panel();
            panel4 = new System.Windows.Forms.Panel();
            label1 = new System.Windows.Forms.Label();
            lblTotalTeams = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            lblTotalPlayers = new System.Windows.Forms.Label();
            lblWelcome = new System.Windows.Forms.Label();

            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();

            // ── panel1 (left sidebar) ────────────────────────────────────
            panel1.BackColor = System.Drawing.Color.FromArgb(15, 68, 40);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Dock = System.Windows.Forms.DockStyle.Left;
            panel1.Location = new System.Drawing.Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(220, 630);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;

            // ── button1 (Teams) ──────────────────────────────────────────
            button1.BackColor = System.Drawing.Color.FromArgb(15, 68, 40);
            button1.ForeColor = System.Drawing.Color.White;
            button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(30, 100, 60);
            button1.Dock = System.Windows.Forms.DockStyle.Top;
            button1.Font = new System.Drawing.Font("Segoe UI", 11F);
            button1.Location = new System.Drawing.Point(0, 0);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(220, 50);
            button1.TabIndex = 0;
            button1.Text = "🏏  Teams";
            button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            button1.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            button1.Cursor = System.Windows.Forms.Cursors.Hand;
            button1.Click += button1_Click;

            // ── button2 (Players) ────────────────────────────────────────
            button2.BackColor = System.Drawing.Color.FromArgb(15, 68, 40);
            button2.ForeColor = System.Drawing.Color.White;
            button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(30, 100, 60);
            button2.Dock = System.Windows.Forms.DockStyle.Top;
            button2.Font = new System.Drawing.Font("Segoe UI", 11F);
            button2.Location = new System.Drawing.Point(0, 50);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(220, 50);
            button2.TabIndex = 1;
            button2.Text = "👤  Players";
            button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            button2.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            button2.Cursor = System.Windows.Forms.Cursors.Hand;
            button2.Click += button2_Click;

            // ── lblWelcome (top heading) ─────────────────────────────────
            lblWelcome.Text = "🏆  Cricket Tournament Manager";
            lblWelcome.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblWelcome.ForeColor = System.Drawing.Color.FromArgb(15, 68, 40);
            lblWelcome.Location = new System.Drawing.Point(240, 25);
            lblWelcome.Size = new System.Drawing.Size(640, 40);
            lblWelcome.AutoSize = false;

            // ── panel3 (Teams stat card) ─────────────────────────────────
            panel3.BackColor = System.Drawing.Color.White;
            panel3.Location = new System.Drawing.Point(240, 90);
            panel3.Name = "panel3";
            panel3.Size = new System.Drawing.Size(200, 100);
            panel3.TabIndex = 1;

            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            label1.ForeColor = System.Drawing.Color.Gray;
            label1.Location = new System.Drawing.Point(15, 15);
            label1.Text = "TOTAL TEAMS";

            lblTotalTeams.AutoSize = true;
            lblTotalTeams.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            lblTotalTeams.ForeColor = System.Drawing.Color.FromArgb(15, 68, 40);
            lblTotalTeams.Location = new System.Drawing.Point(15, 40);
            lblTotalTeams.Text = "0";
            lblTotalTeams.Click += label2_Click;

            panel3.Controls.Add(label1);
            panel3.Controls.Add(lblTotalTeams);

            // ── panel4 (Players stat card) ───────────────────────────────
            panel4.BackColor = System.Drawing.Color.White;
            panel4.Location = new System.Drawing.Point(460, 90);
            panel4.Name = "panel4";
            panel4.Size = new System.Drawing.Size(200, 100);
            panel4.TabIndex = 2;

            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            label3.ForeColor = System.Drawing.Color.Gray;
            label3.Location = new System.Drawing.Point(15, 15);
            label3.Text = "TOTAL PLAYERS";

            lblTotalPlayers.AutoSize = true;
            lblTotalPlayers.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            lblTotalPlayers.ForeColor = System.Drawing.Color.FromArgb(15, 68, 40);
            lblTotalPlayers.Location = new System.Drawing.Point(15, 40);
            lblTotalPlayers.Text = "0";

            panel4.Controls.Add(label3);
            panel4.Controls.Add(lblTotalPlayers);

            // ── Form ─────────────────────────────────────────────────────
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 250, 247);
            ClientSize = new System.Drawing.Size(1100, 630);
            Controls.Add(lblWelcome);
            Controls.Add(panel3);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "Form1";
            Text = "Cricket Tournament Manager";
            Load += Form1_Load;

            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalTeams;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTotalPlayers;
        private System.Windows.Forms.Label lblWelcome;
    }
}