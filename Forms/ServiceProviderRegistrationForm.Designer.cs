namespace AIOS_Project.Forms
{
    partial class ServiceProviderRegistrationForm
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
            lblFullname = new Label();
            txtFullname = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblContact = new Label();
            lblServiceType = new Label();
            lblAddress = new Label();
            lblRegion = new Label();
            lblBusinessRegistration = new Label();
            lblPassword = new Label();
            txtPassword = new TextBox();
            txtServiceType = new TextBox();
            txtAddress = new TextBox();
            txtRegion = new TextBox();
            txtBusinessRegistration = new TextBox();
            btnRegister = new Button();
            txtContact = new TextBox();
            chkShowPassword = new CheckBox();
            lblTitle = new Label();
            lblSubtitle = new Label();
            SuspendLayout();
            // 
            // lblFullname
            // 
            lblFullname.AutoSize = true;
            lblFullname.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullname.Location = new Point(12, 135);
            lblFullname.Name = "lblFullname";
            lblFullname.Size = new Size(102, 28);
            lblFullname.TabIndex = 0;
            lblFullname.Text = "Fullname";
            // 
            // txtFullname
            // 
            txtFullname.Location = new Point(12, 163);
            txtFullname.Name = "txtFullname";
            txtFullname.Size = new Size(300, 31);
            txtFullname.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(376, 57);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(111, 28);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(376, 95);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(150, 31);
            txtUsername.TabIndex = 3;
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContact.Location = new Point(376, 140);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(88, 28);
            lblContact.TabIndex = 4;
            lblContact.Text = "Contact";
            // 
            // lblServiceType
            // 
            lblServiceType.AutoSize = true;
            lblServiceType.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblServiceType.Location = new Point(12, 300);
            lblServiceType.Name = "lblServiceType";
            lblServiceType.Size = new Size(130, 28);
            lblServiceType.TabIndex = 6;
            lblServiceType.Text = "ServiceType";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddress.Location = new Point(376, 225);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(93, 28);
            lblAddress.TabIndex = 7;
            lblAddress.Text = "Address";
            // 
            // lblRegion
            // 
            lblRegion.AutoSize = true;
            lblRegion.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRegion.Location = new Point(20, 370);
            lblRegion.Name = "lblRegion";
            lblRegion.Size = new Size(82, 28);
            lblRegion.TabIndex = 8;
            lblRegion.Text = "Region";
            // 
            // lblBusinessRegistration
            // 
            lblBusinessRegistration.AutoSize = true;
            lblBusinessRegistration.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessRegistration.Location = new Point(376, 309);
            lblBusinessRegistration.Name = "lblBusinessRegistration";
            lblBusinessRegistration.Size = new Size(221, 28);
            lblBusinessRegistration.TabIndex = 9;
            lblBusinessRegistration.Text = "BusinessRegistration";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(12, 197);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(108, 28);
            lblPassword.TabIndex = 10;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(12, 225);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(150, 31);
            txtPassword.TabIndex = 11;
            // 
            // txtServiceType
            // 
            txtServiceType.Location = new Point(12, 337);
            txtServiceType.Name = "txtServiceType";
            txtServiceType.Size = new Size(300, 31);
            txtServiceType.TabIndex = 12;
            txtServiceType.TextChanged += txtServiceType_TextChanged;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(376, 262);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(391, 31);
            txtAddress.TabIndex = 13;
            // 
            // txtRegion
            // 
            txtRegion.Location = new Point(12, 407);
            txtRegion.Name = "txtRegion";
            txtRegion.Size = new Size(300, 31);
            txtRegion.TabIndex = 14;
            // 
            // txtBusinessRegistration
            // 
            txtBusinessRegistration.Location = new Point(376, 337);
            txtBusinessRegistration.Name = "txtBusinessRegistration";
            txtBusinessRegistration.Size = new Size(391, 31);
            txtBusinessRegistration.TabIndex = 15;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.Navy;
            btnRegister.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = SystemColors.ButtonHighlight;
            btnRegister.Location = new Point(427, 392);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(264, 46);
            btnRegister.TabIndex = 16;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtContact
            // 
            txtContact.Location = new Point(376, 179);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(391, 31);
            txtContact.TabIndex = 17;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(12, 264);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(162, 29);
            chkShowPassword.TabIndex = 18;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Navy;
            lblTitle.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ButtonHighlight;
            lblTitle.Location = new Point(20, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(225, 30);
            lblTitle.TabIndex = 19;
            lblTitle.Text = "Welcome Dear User";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(12, 57);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(345, 25);
            lblSubtitle.TabIndex = 20;
            lblSubtitle.Text = "Create your  Service Provider account";
            // 
            // ServiceProviderRegistrationForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(chkShowPassword);
            Controls.Add(txtContact);
            Controls.Add(btnRegister);
            Controls.Add(txtBusinessRegistration);
            Controls.Add(txtRegion);
            Controls.Add(txtAddress);
            Controls.Add(txtServiceType);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(lblBusinessRegistration);
            Controls.Add(lblRegion);
            Controls.Add(lblAddress);
            Controls.Add(lblServiceType);
            Controls.Add(lblContact);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(txtFullname);
            Controls.Add(lblFullname);
            Name = "ServiceProviderRegistrationForm";
            Text = "ServiceProviderRegistrationForm";
            Load += ServiceProviderRegistrationForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFullname;
        private TextBox txtFullname;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblContact;
        private Label lblServiceType;
        private Label lblAddress;
        private Label lblRegion;
        private Label lblBusinessRegistration;
        private Label lblPassword;
        private TextBox txtPassword;
        private TextBox txtServiceType;
        private TextBox txtAddress;
        private TextBox txtRegion;
        private TextBox txtBusinessRegistration;
        private Button btnRegister;
        private TextBox txtContact;
        private CheckBox chkShowPassword;
        private Label lblTitle;
        private Label lblSubtitle;
    }
}