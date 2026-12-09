namespace AIOS_Project.Forms
{
    partial class CustomerRegistrationForm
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
            label3 = new Label();
            txtFullName = new TextBox();
            btnRegister = new Button();
            lblFullName = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            lblContact = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtContact = new TextBox();
            lblMembershipID = new Label();
            txtMembership = new TextBox();
            chkShowPassword = new CheckBox();
            lblTitle = new Label();
            lblSubtitle = new Label();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(379, 221);
            label3.Name = "label3";
            label3.Size = new Size(0, 25);
            label3.TabIndex = 2;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(52, 140);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(528, 31);
            txtFullName.TabIndex = 5;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = SystemColors.HotTrack;
            btnRegister.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = SystemColors.ButtonHighlight;
            btnRegister.Location = new Point(368, 461);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(223, 52);
            btnRegister.TabIndex = 10;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.DarkBlue;
            lblFullName.Location = new Point(52, 112);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(111, 28);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "Full Name";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = Color.Navy;
            lblUsername.Location = new Point(48, 174);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(111, 28);
            lblUsername.TabIndex = 11;
            lblUsername.Text = "Username";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.Navy;
            lblPassword.Location = new Point(52, 234);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(108, 28);
            lblPassword.TabIndex = 12;
            lblPassword.Text = "Password";
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContact.ForeColor = Color.Navy;
            lblContact.Location = new Point(52, 421);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(88, 28);
            lblContact.TabIndex = 13;
            lblContact.Text = "Contact";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(52, 200);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(528, 31);
            txtUsername.TabIndex = 14;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(48, 262);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(532, 31);
            txtPassword.TabIndex = 15;
            // 
            // txtContact
            // 
            txtContact.Location = new Point(52, 452);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(247, 31);
            txtContact.TabIndex = 16;
            // 
            // lblMembershipID
            // 
            lblMembershipID.AutoSize = true;
            lblMembershipID.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMembershipID.ForeColor = Color.Navy;
            lblMembershipID.Location = new Point(52, 348);
            lblMembershipID.Name = "lblMembershipID";
            lblMembershipID.Size = new Size(164, 28);
            lblMembershipID.TabIndex = 17;
            lblMembershipID.Text = "Membership ID";
            lblMembershipID.Click += lblMembershipID_Click;
            // 
            // txtMembership
            // 
            txtMembership.Location = new Point(52, 376);
            txtMembership.Name = "txtMembership";
            txtMembership.PasswordChar = '*';
            txtMembership.ReadOnly = true;
            txtMembership.Size = new Size(528, 31);
            txtMembership.TabIndex = 18;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(52, 316);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(162, 29);
            chkShowPassword.TabIndex = 19;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = SystemColors.HotTrack;
            lblTitle.Font = new Font("Microsoft New Tai Lue", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ActiveCaptionText;
            lblTitle.Location = new Point(211, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(398, 48);
            lblTitle.TabIndex = 20;
            lblTitle.Text = "Customer Registration";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Microsoft New Tai Lue", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(259, 67);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(300, 27);
            lblSubtitle.TabIndex = 21;
            lblSubtitle.Text = "Create your customer Account";
            // 
            // CustomerRegistrationForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 516);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(chkShowPassword);
            Controls.Add(txtMembership);
            Controls.Add(lblMembershipID);
            Controls.Add(txtContact);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblContact);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Controls.Add(btnRegister);
            Controls.Add(txtFullName);
            Controls.Add(label3);
            Controls.Add(lblFullName);
            Name = "CustomerRegistrationForm";
            Text = "CustomerRegistrationForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label3;
        private TextBox txtFullName;
        private Button btnRegister;
        private Label lblFullName;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblContact;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtContact;
        private Label lblMembershipID;
        private TextBox txtMembership;
        private CheckBox chkShowPassword;
        private Label lblTitle;
        private Label lblSubtitle;
    }
}