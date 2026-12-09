namespace AIOS_Project.Forms
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblUsername = new Label();
            lblPassword = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnRegister = new Button();
            chkShowPassword = new CheckBox();
            lblWelcome = new Label();
            lblSystem = new Label();
            lblSign = new Label();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.BackColor = SystemColors.ButtonFace;
            lblUsername.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(55, 155);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(121, 30);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(55, 222);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(118, 30);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Password";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(51, 188);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(388, 31);
            txtUsername.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(51, 255);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(384, 31);
            txtPassword.TabIndex = 3;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.HotTrack;
            btnLogin.Font = new Font("Microsoft New Tai Lue", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = SystemColors.ButtonHighlight;
            btnLogin.Location = new Point(51, 345);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(408, 47);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.Font = new Font("Microsoft New Tai Lue", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.FromArgb(0, 0, 192);
            btnRegister.Location = new Point(51, 410);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(408, 41);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "Create Account";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(55, 292);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(162, 29);
            chkShowPassword.TabIndex = 6;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Microsoft YaHei", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(153, 9);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(282, 58);
            lblWelcome.TabIndex = 7;
            lblWelcome.Text = "ALL IN ONE";
            // 
            // lblSystem
            // 
            lblSystem.AutoSize = true;
            lblSystem.BackColor = SystemColors.HotTrack;
            lblSystem.BorderStyle = BorderStyle.FixedSingle;
            lblSystem.Font = new Font("Microsoft New Tai Lue", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSystem.ForeColor = SystemColors.ButtonHighlight;
            lblSystem.Location = new Point(152, 67);
            lblSystem.Name = "lblSystem";
            lblSystem.Size = new Size(307, 50);
            lblSystem.TabIndex = 8;
            lblSystem.Text = "SYSTEM SERVICE";
            // 
            // lblSign
            // 
            lblSign.AutoSize = true;
            lblSign.Location = new Point(243, 128);
            lblSign.Name = "lblSign";
            lblSign.Size = new Size(196, 25);
            lblSign.TabIndex = 9;
            lblSign.Text = "Sign in to your account";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(664, 517);
            Controls.Add(lblSign);
            Controls.Add(lblSystem);
            Controls.Add(lblWelcome);
            Controls.Add(chkShowPassword);
            Controls.Add(btnRegister);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Name = "LoginForm";
            Text = "LoginForm";
            Load += LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private CheckBox chkShowPassword;
        private Label lblWelcome;
        private Label lblSystem;
        private Label lblSign;
    }
}