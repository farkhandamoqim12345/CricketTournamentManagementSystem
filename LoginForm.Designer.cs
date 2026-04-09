namespace CricketTournamentManagementSystem
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelBg = new System.Windows.Forms.Panel();
            panelCard = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            lblUserHint = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            lblPassHint = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            btnLogin = new System.Windows.Forms.Button();
            lblError = new System.Windows.Forms.Label();
            lblHint = new System.Windows.Forms.Label();

            panelBg.SuspendLayout();
            panelCard.SuspendLayout();
            SuspendLayout();

            // panelBg
            panelBg.BackColor = System.Drawing.Color.FromArgb(10, 50, 30);
            panelBg.Dock = System.Windows.Forms.DockStyle.Fill;
            panelBg.Controls.Add(panelCard);

            // panelCard
            panelCard.BackColor = System.Drawing.Color.White;
            panelCard.Size = new System.Drawing.Size(400, 440);
            panelCard.Location = new System.Drawing.Point(200, 95);

            // lblTitle
            lblTitle.Text = "🏏  Cricket Tournament";
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(10, 50, 30);
            lblTitle.Location = new System.Drawing.Point(0, 35);
            lblTitle.Size = new System.Drawing.Size(400, 38);
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblSubtitle
            lblSubtitle.Text = "Management System";
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            lblSubtitle.Location = new System.Drawing.Point(0, 75);
            lblSubtitle.Size = new System.Drawing.Size(400, 24);
            lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // divider
            var div = new System.Windows.Forms.Label();
            div.BackColor = System.Drawing.Color.FromArgb(220, 235, 225);
            div.Size = new System.Drawing.Size(340, 1);
            div.Location = new System.Drawing.Point(30, 110);

            // lblUserHint
            lblUserHint.Text = "Username";
            lblUserHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblUserHint.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            lblUserHint.Location = new System.Drawing.Point(30, 128);
            lblUserHint.AutoSize = true;

            // txtUsername
            txtUsername.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtUsername.Location = new System.Drawing.Point(30, 150);
            txtUsername.Size = new System.Drawing.Size(340, 30);
            txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtUsername.BackColor = System.Drawing.Color.FromArgb(245, 250, 247);

            // lblPassHint
            lblPassHint.Text = "Password";
            lblPassHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblPassHint.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            lblPassHint.Location = new System.Drawing.Point(30, 198);
            lblPassHint.AutoSize = true;

            // txtPassword
            txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtPassword.Location = new System.Drawing.Point(30, 220);
            txtPassword.Size = new System.Drawing.Size(340, 30);
            txtPassword.PasswordChar = '●';
            txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPassword.BackColor = System.Drawing.Color.FromArgb(245, 250, 247);
            txtPassword.KeyPress += txtPassword_KeyPress;

            // lblError
            lblError.Text = "";
            lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblError.ForeColor = System.Drawing.Color.FromArgb(180, 30, 30);
            lblError.Location = new System.Drawing.Point(30, 262);
            lblError.Size = new System.Drawing.Size(340, 20);
            lblError.Visible = false;

            // btnLogin
            btnLogin.Text = "Login  →";
            btnLogin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            btnLogin.BackColor = System.Drawing.Color.FromArgb(10, 50, 30);
            btnLogin.ForeColor = System.Drawing.Color.White;
            btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Location = new System.Drawing.Point(30, 292);
            btnLogin.Size = new System.Drawing.Size(340, 48);
            btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLogin.Click += btnLogin_Click;

            // lblHint
            lblHint.Text = "Admin: admin / admin123     User: user1 / user123";
            lblHint.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblHint.ForeColor = System.Drawing.Color.Silver;
            lblHint.Location = new System.Drawing.Point(30, 355);
            lblHint.Size = new System.Drawing.Size(340, 20);
            lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // panelCard mein controls add karo
            panelCard.Controls.Add(lblTitle);
            panelCard.Controls.Add(lblSubtitle);
            panelCard.Controls.Add(div);
            panelCard.Controls.Add(lblUserHint);
            panelCard.Controls.Add(txtUsername);
            panelCard.Controls.Add(lblPassHint);
            panelCard.Controls.Add(txtPassword);
            panelCard.Controls.Add(lblError);
            panelCard.Controls.Add(btnLogin);
            panelCard.Controls.Add(lblHint);

            // Form
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 630);
            Controls.Add(panelBg);
            Name = "LoginForm";
            Text = "Cricket Tournament Manager";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Load += LoginForm_Load;

            panelBg.ResumeLayout(false);
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelBg;
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUserHint;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassHint;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblHint;
    }
}