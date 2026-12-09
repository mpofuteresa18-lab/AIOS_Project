namespace AIOS_Project.Forms
{
    partial class RegistrationChoiceForm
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
            btnCustomer = new Button();
            btnServiceProvider = new Button();
            lblWelcomeRegister = new Label();
            lblSubtitle = new Label();
            lblSubtitle2 = new Label();
            lblTitle3 = new Label();
            lblBookService = new Label();
            lblOfferService = new Label();
            SuspendLayout();
            // 
            // btnCustomer
            // 
            btnCustomer.BackColor = SystemColors.HotTrack;
            btnCustomer.Cursor = Cursors.Hand;
            btnCustomer.FlatStyle = FlatStyle.Flat;
            btnCustomer.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCustomer.ForeColor = SystemColors.ButtonHighlight;
            btnCustomer.Location = new Point(64, 178);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(280, 110);
            btnCustomer.TabIndex = 0;
            btnCustomer.Text = "Customer         ";
            btnCustomer.UseVisualStyleBackColor = false;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // btnServiceProvider
            // 
            btnServiceProvider.BackColor = Color.Navy;
            btnServiceProvider.Cursor = Cursors.Hand;
            btnServiceProvider.FlatStyle = FlatStyle.Flat;
            btnServiceProvider.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnServiceProvider.ForeColor = SystemColors.ButtonHighlight;
            btnServiceProvider.Location = new Point(412, 175);
            btnServiceProvider.Name = "btnServiceProvider";
            btnServiceProvider.Size = new Size(280, 110);
            btnServiceProvider.TabIndex = 1;
            btnServiceProvider.Text = "ServiceProvider";
            btnServiceProvider.UseVisualStyleBackColor = false;
            btnServiceProvider.Click += btnServiceProvider_Click;
            // 
            // lblWelcomeRegister
            // 
            lblWelcomeRegister.AutoSize = true;
            lblWelcomeRegister.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcomeRegister.ForeColor = Color.Navy;
            lblWelcomeRegister.Location = new Point(188, 3);
            lblWelcomeRegister.Name = "lblWelcomeRegister";
            lblWelcomeRegister.Size = new Size(352, 54);
            lblWelcomeRegister.TabIndex = 2;
            lblWelcomeRegister.Text = "Welcome to AIOS";
            lblWelcomeRegister.Click += lblWelcomeRegister_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = SystemColors.ControlDarkDark;
            lblSubtitle.Location = new Point(210, 57);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(300, 30);
            lblSubtitle.TabIndex = 3;
            lblSubtitle.Text = "How do you want to register?";
            // 
            // lblSubtitle2
            // 
            lblSubtitle2.AutoSize = true;
            lblSubtitle2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle2.ForeColor = SystemColors.ControlDarkDark;
            lblSubtitle2.Location = new Point(262, 98);
            lblSubtitle2.Name = "lblSubtitle2";
            lblSubtitle2.Size = new Size(202, 25);
            lblSubtitle2.TabIndex = 4;
            lblSubtitle2.Text = "Choose one to continue";
            // 
            // lblTitle3
            // 
            lblTitle3.AutoSize = true;
            lblTitle3.ForeColor = Color.MidnightBlue;
            lblTitle3.Location = new Point(243, 334);
            lblTitle3.Name = "lblTitle3";
            lblTitle3.Size = new Size(267, 25);
            lblTitle3.TabIndex = 5;
            lblTitle3.Text = "Already have an account ? Login";
            // 
            // lblBookService
            // 
            lblBookService.AutoSize = true;
            lblBookService.BackColor = SystemColors.HotTrack;
            lblBookService.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBookService.ForeColor = SystemColors.ButtonHighlight;
            lblBookService.Location = new Point(117, 251);
            lblBookService.Name = "lblBookService";
            lblBookService.Size = new Size(99, 21);
            lblBookService.TabIndex = 6;
            lblBookService.Text = "Book Service";
            // 
            // lblOfferService
            // 
            lblOfferService.AutoSize = true;
            lblOfferService.BackColor = Color.Navy;
            lblOfferService.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOfferService.ForeColor = SystemColors.ButtonHighlight;
            lblOfferService.Location = new Point(473, 251);
            lblOfferService.Name = "lblOfferService";
            lblOfferService.Size = new Size(107, 21);
            lblOfferService.TabIndex = 7;
            lblOfferService.Text = "Offer Services";
            // 
            // RegistrationChoiceForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblOfferService);
            Controls.Add(lblBookService);
            Controls.Add(lblTitle3);
            Controls.Add(lblSubtitle2);
            Controls.Add(lblSubtitle);
            Controls.Add(lblWelcomeRegister);
            Controls.Add(btnServiceProvider);
            Controls.Add(btnCustomer);
            Name = "RegistrationChoiceForm";
            Text = "RegistrationChoiceForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCustomer;
        private Button btnServiceProvider;
        private Label lblWelcomeRegister;
        private Label lblSubtitle;
        private Label lblSubtitle2;
        private Label lblTitle3;
        private Label lblBookService;
        private Label lblOfferService;
    }
}