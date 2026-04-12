namespace CricketTournamentManagementSystem
{
    partial class WelcomeForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelCard = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            lblChoose = new System.Windows.Forms.Label();
            btnAdmin = new System.Windows.Forms.Button();
            btnUser = new System.Windows.Forms.Button();
            lblAdminDesc = new System.Windows.Forms.Label();
            lblUserDesc = new System.Windows.Forms.Label();

            panelCard.SuspendLayout();
            SuspendLayout();

            // panelCard - center card
            panelCard.BackColor = System.Drawing.Color.FromArgb(210, 10, 20, 15);
            panelCard.Size = new System.Drawing.Size(500, 480);
            panelCard.Location = new System.Drawing.Point(150, 75);

            // Ball icon
            var lblBall = new System.Windows.Forms.Label
            {
                Text = "🏏",
                Font = new System.Drawing.Font("Segoe UI", 36F),
                Location = new System.Drawing.Point(0, 18),
                Size = new System.Drawing.Size(500, 60),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            // lblTitle
            lblTitle.Text = "Cricket Tournament";
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(0, 82);
            lblTitle.Size = new System.Drawing.Size(500, 48);
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblSubtitle
            lblSubtitle.Text = "Management System";
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 220, 140);
            lblSubtitle.Location = new System.Drawing.Point(0, 130);
            lblSubtitle.Size = new System.Drawing.Size(500, 28);
            lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // divider
            var div = new System.Windows.Forms.Label
            {
                BackColor = System.Drawing.Color.FromArgb(80, 255, 255, 255),
                Size = new System.Drawing.Size(420, 1),
                Location = new System.Drawing.Point(40, 168)
            };

            // lblChoose
            lblChoose.Text = "Please select your login type";
            lblChoose.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblChoose.ForeColor = System.Drawing.Color.FromArgb(180, 200, 180);
            lblChoose.Location = new System.Drawing.Point(0, 178);
            lblChoose.Size = new System.Drawing.Size(500, 22);
            lblChoose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnAdmin
            btnAdmin.Text = "🔑   Login as Admin";
            btnAdmin.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            btnAdmin.BackColor = System.Drawing.Color.FromArgb(20, 140, 80);
            btnAdmin.ForeColor = System.Drawing.Color.White;
            btnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAdmin.FlatAppearance.BorderSize = 0;
            btnAdmin.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(30, 170, 100);
            btnAdmin.Location = new System.Drawing.Point(40, 212);
            btnAdmin.Size = new System.Drawing.Size(420, 80);
            btnAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            btnAdmin.Click += btnAdmin_Click;

            // lblAdminDesc
            lblAdminDesc.Text = "Manage Teams, Players, Matches, Schedule & Standings";
            lblAdminDesc.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblAdminDesc.ForeColor = System.Drawing.Color.FromArgb(160, 220, 180);
            lblAdminDesc.Location = new System.Drawing.Point(40, 295);
            lblAdminDesc.Size = new System.Drawing.Size(420, 18);
            lblAdminDesc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnUser
            btnUser.Text = "👤   View as Guest";
            btnUser.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            btnUser.BackColor = System.Drawing.Color.FromArgb(25, 40, 30);
            btnUser.ForeColor = System.Drawing.Color.White;
            btnUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUser.FlatAppearance.BorderColor =
                System.Drawing.Color.FromArgb(80, 160, 100);
            btnUser.FlatAppearance.BorderSize = 1;
            btnUser.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(40, 70, 50);
            btnUser.Location = new System.Drawing.Point(40, 325);
            btnUser.Size = new System.Drawing.Size(420, 80);
            btnUser.Cursor = System.Windows.Forms.Cursors.Hand;
            btnUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            btnUser.Click += btnUser_Click;

            // lblUserDesc
            lblUserDesc.Text = "View Teams, Players, Schedule, Stats & Standings";
            lblUserDesc.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblUserDesc.ForeColor = System.Drawing.Color.FromArgb(140, 180, 150);
            lblUserDesc.Location = new System.Drawing.Point(40, 408);
            lblUserDesc.Size = new System.Drawing.Size(420, 18);
            lblUserDesc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Footer
            var lblFooter = new System.Windows.Forms.Label
            {
                Text = "© 2025 Cricket Tournament Manager  |  All Rights Reserved",
                Font = new System.Drawing.Font("Segoe UI", 7F),
                ForeColor = System.Drawing.Color.FromArgb(100, 150, 110),
                Location = new System.Drawing.Point(0, 448),
                Size = new System.Drawing.Size(500, 18),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            panelCard.Controls.Add(lblBall);
            panelCard.Controls.Add(lblTitle);
            panelCard.Controls.Add(lblSubtitle);
            panelCard.Controls.Add(div);
            panelCard.Controls.Add(lblChoose);
            panelCard.Controls.Add(btnAdmin);
            panelCard.Controls.Add(lblAdminDesc);
            panelCard.Controls.Add(btnUser);
            panelCard.Controls.Add(lblUserDesc);
            panelCard.Controls.Add(lblFooter);

            // Form settings
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 630);
            Controls.Add(panelCard);  // panelOverlay nahi — seedha panelCard
            Name = "WelcomeForm";
            Text = "Cricket Tournament Manager";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Load += WelcomeForm_Load;

            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblChoose;
        private System.Windows.Forms.Button btnAdmin;
        private System.Windows.Forms.Button btnUser;
        private System.Windows.Forms.Label lblAdminDesc;
        private System.Windows.Forms.Label lblUserDesc;
    }
}