namespace AIOS_Project.Forms
{
    partial class ServiceProviderDashboardForm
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
            lblWelcome = new Label();
            dgvRequests = new DataGridView();
            btnAcceptRequest = new Button();
            btnRejectRequest = new Button();
            btnCompleteService = new Button();
            lblInvoiceAmount = new Label();
            txtInvoiceAmount = new TextBox();
            lblInvoiceDescription = new Label();
            txtInvoiceDescription = new TextBox();
            btnGenerateInvoice = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.DarkBlue;
            lblWelcome.BorderStyle = BorderStyle.FixedSingle;
            lblWelcome.Font = new Font("Microsoft New Tai Lue", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(12, 35);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(549, 50);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome Dear Service Provider";
            // 
            // dgvRequests
            // 
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.Location = new Point(12, 107);
            dgvRequests.Name = "dgvRequests";
            dgvRequests.RowHeadersWidth = 62;
            dgvRequests.Size = new Size(776, 164);
            dgvRequests.TabIndex = 1;
            // 
            // btnAcceptRequest
            // 
            btnAcceptRequest.BackColor = SystemColors.HotTrack;
            btnAcceptRequest.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAcceptRequest.ForeColor = SystemColors.ButtonHighlight;
            btnAcceptRequest.Location = new Point(4, 288);
            btnAcceptRequest.Name = "btnAcceptRequest";
            btnAcceptRequest.Size = new Size(187, 63);
            btnAcceptRequest.TabIndex = 2;
            btnAcceptRequest.Text = "Accept Request";
            btnAcceptRequest.UseVisualStyleBackColor = false;
            // 
            // btnRejectRequest
            // 
            btnRejectRequest.BackColor = SystemColors.HotTrack;
            btnRejectRequest.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRejectRequest.ForeColor = SystemColors.ButtonHighlight;
            btnRejectRequest.Location = new Point(250, 288);
            btnRejectRequest.Name = "btnRejectRequest";
            btnRejectRequest.Size = new Size(194, 57);
            btnRejectRequest.TabIndex = 3;
            btnRejectRequest.Text = "Reject Request";
            btnRejectRequest.UseVisualStyleBackColor = false;
            // 
            // btnCompleteService
            // 
            btnCompleteService.BackColor = SystemColors.HotTrack;
            btnCompleteService.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCompleteService.ForeColor = SystemColors.ButtonHighlight;
            btnCompleteService.Location = new Point(489, 288);
            btnCompleteService.Name = "btnCompleteService";
            btnCompleteService.Size = new Size(299, 57);
            btnCompleteService.TabIndex = 4;
            btnCompleteService.Text = "Mark Service Completed";
            btnCompleteService.UseVisualStyleBackColor = false;
            // 
            // lblInvoiceAmount
            // 
            lblInvoiceAmount.AutoSize = true;
            lblInvoiceAmount.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInvoiceAmount.Location = new Point(25, 367);
            lblInvoiceAmount.Name = "lblInvoiceAmount";
            lblInvoiceAmount.Size = new Size(200, 28);
            lblInvoiceAmount.TabIndex = 5;
            lblInvoiceAmount.Text = "Invoice Amount(P)";
            // 
            // txtInvoiceAmount
            // 
            txtInvoiceAmount.Location = new Point(29, 401);
            txtInvoiceAmount.Name = "txtInvoiceAmount";
            txtInvoiceAmount.Size = new Size(391, 31);
            txtInvoiceAmount.TabIndex = 6;
            // 
            // lblInvoiceDescription
            // 
            lblInvoiceDescription.AutoSize = true;
            lblInvoiceDescription.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInvoiceDescription.Location = new Point(29, 448);
            lblInvoiceDescription.Name = "lblInvoiceDescription";
            lblInvoiceDescription.Size = new Size(202, 28);
            lblInvoiceDescription.TabIndex = 7;
            lblInvoiceDescription.Text = "Service Description";
            // 
            // txtInvoiceDescription
            // 
            txtInvoiceDescription.Location = new Point(29, 476);
            txtInvoiceDescription.Multiline = true;
            txtInvoiceDescription.Name = "txtInvoiceDescription";
            txtInvoiceDescription.Size = new Size(759, 46);
            txtInvoiceDescription.TabIndex = 8;
            // 
            // btnGenerateInvoice
            // 
            btnGenerateInvoice.Location = new Point(154, 538);
            btnGenerateInvoice.Name = "btnGenerateInvoice";
            btnGenerateInvoice.Size = new Size(159, 45);
            btnGenerateInvoice.TabIndex = 9;
            btnGenerateInvoice.Text = "Generate Invoice";
            btnGenerateInvoice.UseVisualStyleBackColor = true;
            // 
            // ServiceProviderDashboardForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(836, 614);
            Controls.Add(btnGenerateInvoice);
            Controls.Add(txtInvoiceDescription);
            Controls.Add(lblInvoiceDescription);
            Controls.Add(txtInvoiceAmount);
            Controls.Add(lblInvoiceAmount);
            Controls.Add(btnCompleteService);
            Controls.Add(btnRejectRequest);
            Controls.Add(btnAcceptRequest);
            Controls.Add(dgvRequests);
            Controls.Add(lblWelcome);
            Name = "ServiceProviderDashboardForm";
            Text = "ServiceProviderDashboardForms";
            Load += ServiceProviderDashboardForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private DataGridView dgvRequests;
        private Button btnAcceptRequest;
        private Button btnRejectRequest;
        private Button btnCompleteService;
        private Label lblInvoiceAmount;
        private TextBox txtInvoiceAmount;
        private Label lblInvoiceDescription;
        private TextBox txtInvoiceDescription;
        private Button btnGenerateInvoice;
    }
}