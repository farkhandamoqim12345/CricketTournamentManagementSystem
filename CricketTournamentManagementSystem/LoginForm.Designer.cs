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
            panelCard = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            lblUserHint = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            lblPassHint = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            btnLogin = new System.Windows.Forms.Button();
            btnBack = new System.Windows.Forms.Button();
            lblError = new System.Windows.Forms.Label();
            lblInfo = new System.Windows.Forms.Label();

            panelCard.SuspendLayout();
            SuspendLayout();

            // panelCard
            panelCard.BackColor = System.Drawing.Color.FromArgb(215, 10, 20, 15);
            panelCard.Size = new System.Drawing.Size(420, 470);
            panelCard.Location = new System.Drawing.Point(190, 80);

            // Lock icon
            var lblIcon = new System.Windows.Forms.Label
            {
                Text = "🔐",
                Font = new System.Drawing.Font("Segoe UI", 30F),
                Location = new System.Drawing.Point(0, 18),
                Size = new System.Drawing.Size(420, 52),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            // lblTitle
            lblTitle.Text = "Admin Login";
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(0, 72);
            lblTitle.Size = new System.Drawing.Size(420, 44);
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblSubtitle
            lblSubtitle.Text = "Cricket Tournament Manager";
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 220, 140);
            lblSubtitle.Location = new System.Drawing.Point(0, 116);
            lblSubtitle.Size = new System.Drawing.Size(420, 22);
            lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // divider
            var div = new System.Windows.Forms.Label
            {
                BackColor = System.Drawing.Color.FromArgb(60, 255, 255, 255),
                Size = new System.Drawing.Size(360, 1),
                Location = new System.Drawing.Point(30, 146)
            };

            // lblUserHint
            lblUserHint.Text = "Username";
            lblUserHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblUserHint.ForeColor = System.Drawing.Color.FromArgb(180, 220, 190);
            lblUserHint.Location = new System.Drawing.Point(30, 158);
            lblUserHint.AutoSize = true;

            // txtUsername
            txtUsername.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtUsername.Location = new System.Drawing.Point(30, 178);
            txtUsername.Size = new System.Drawing.Size(360, 30);
            txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtUsername.BackColor = System.Drawing.Color.FromArgb(30, 50, 35);
            txtUsername.ForeColor = System.Drawing.Color.White;
            txtUsername.PlaceholderText = "Enter username";

            // lblPassHint
            lblPassHint.Text = "Password";
            lblPassHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblPassHint.ForeColor = System.Drawing.Color.FromArgb(180, 220, 190);
            lblPassHint.Location = new System.Drawing.Point(30, 220);
            lblPassHint.AutoSize = true;

            // txtPassword
            txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtPassword.Location = new System.Drawing.Point(30, 240);
            txtPassword.Size = new System.Drawing.Size(360, 30);
            txtPassword.PasswordChar = '●';
            txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPassword.BackColor = System.Drawing.Color.FromArgb(30, 50, 35);
            txtPassword.ForeColor = System.Drawing.Color.White;
            txtPassword.PlaceholderText = "Enter password";
            txtPassword.KeyPress += txtPassword_KeyPress;

            // lblError
            lblError.Text = "";
            lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblError.ForeColor = System.Drawing.Color.FromArgb(255, 120, 120);
            lblError.Location = new System.Drawing.Point(30, 280);
            lblError.Size = new System.Drawing.Size(360, 20);
            lblError.Visible = false;

            // btnLogin
            btnLogin.Text = "Login  →";
            btnLogin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            btnLogin.BackColor = System.Drawing.Color.FromArgb(20, 140, 80);
            btnLogin.ForeColor = System.Drawing.Color.White;
            btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(30, 170, 100);
            btnLogin.Location = new System.Drawing.Point(30, 310);
            btnLogin.Size = new System.Drawing.Size(360, 48);
            btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLogin.Click += btnLogin_Click;

            // btnBack
            btnBack.Text = "← Back to Home";
            btnBack.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnBack.BackColor = System.Drawing.Color.Transparent;
            btnBack.ForeColor = System.Drawing.Color.FromArgb(140, 180, 150);
            btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Location = new System.Drawing.Point(30, 368);
            btnBack.Size = new System.Drawing.Size(360, 28);
            btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBack.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            btnBack.Click += btnBack_Click;

            // lblInfo
            lblInfo.Text = "Default credentials: admin / admin123";
            lblInfo.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblInfo.ForeColor = System.Drawing.Color.FromArgb(80, 120, 90);
            lblInfo.Location = new System.Drawing.Point(30, 408);
            lblInfo.Size = new System.Drawing.Size(360, 18);
            lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            panelCard.Controls.Add(lblIcon);
            panelCard.Controls.Add(lblTitle);
            panelCard.Controls.Add(lblSubtitle);
            panelCard.Controls.Add(div);
            panelCard.Controls.Add(lblUserHint);
            panelCard.Controls.Add(txtUsername);
            panelCard.Controls.Add(lblPassHint);
            panelCard.Controls.Add(txtPassword);
            panelCard.Controls.Add(lblError);
            panelCard.Controls.Add(btnLogin);
            panelCard.Controls.Add(btnBack);
            panelCard.Controls.Add(lblInfo);

            // Form - seedha panelCard add karo
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 630);
            Controls.Add(panelCard);
            Name = "LoginForm";
            Text = "Admin Login";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Load += LoginForm_Load;

            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUserHint;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassHint;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblInfo;
    }
}