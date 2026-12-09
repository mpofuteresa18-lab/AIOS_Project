namespace AIOS_Project.Forms
{
    public partial class AdminDashboard : Form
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
            lblTitle = new Label();
            lblPending = new Label();
            dgvPendingProviders = new DataGridView();
            btnApproveProvider = new Button();
            lblFeedback = new Label();
            dgvFeedback = new DataGridView();
            btnBlacklistProvider = new Button();
            btnRefresh = new Button();
            lblTransactions = new Label();
            dgvTransactions = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPendingProviders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvFeedback).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = SystemColors.HotTrack;
            lblTitle.Font = new Font("Microsoft New Tai Lue", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(12, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(255, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Admin Dashboard";
            // 
            // lblPending
            // 
            lblPending.AutoSize = true;
            lblPending.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPending.Location = new Point(12, 66);
            lblPending.Name = "lblPending";
            lblPending.Size = new Size(262, 28);
            lblPending.TabIndex = 1;
            lblPending.Text = "Pending Service Provider";
            // 
            // dgvPendingProviders
            // 
            dgvPendingProviders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPendingProviders.Location = new Point(295, 22);
            dgvPendingProviders.Name = "dgvPendingProviders";
            dgvPendingProviders.RowHeadersWidth = 62;
            dgvPendingProviders.Size = new Size(1101, 119);
            dgvPendingProviders.TabIndex = 2;
            // 
            // btnApproveProvider
            // 
            btnApproveProvider.BackColor = SystemColors.HotTrack;
            btnApproveProvider.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnApproveProvider.ForeColor = SystemColors.ButtonHighlight;
            btnApproveProvider.Location = new Point(12, 99);
            btnApproveProvider.Name = "btnApproveProvider";
            btnApproveProvider.Size = new Size(221, 53);
            btnApproveProvider.TabIndex = 3;
            btnApproveProvider.Text = "Approve Provider";
            btnApproveProvider.UseVisualStyleBackColor = false;
            btnApproveProvider.Click += btnApproveProvider_Click_1;
            // 
            // lblFeedback
            // 
            lblFeedback.AutoSize = true;
            lblFeedback.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFeedback.Location = new Point(12, 177);
            lblFeedback.Name = "lblFeedback";
            lblFeedback.Size = new Size(206, 28);
            lblFeedback.TabIndex = 4;
            lblFeedback.Text = "Customer Feedback";
            // 
            // dgvFeedback
            // 
            dgvFeedback.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFeedback.Location = new Point(295, 177);
            dgvFeedback.Name = "dgvFeedback";
            dgvFeedback.RowHeadersWidth = 62;
            dgvFeedback.Size = new Size(1101, 108);
            dgvFeedback.TabIndex = 5;
            // 
            // btnBlacklistProvider
            // 
            btnBlacklistProvider.BackColor = SystemColors.HotTrack;
            btnBlacklistProvider.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBlacklistProvider.ForeColor = SystemColors.ButtonHighlight;
            btnBlacklistProvider.Location = new Point(12, 229);
            btnBlacklistProvider.Name = "btnBlacklistProvider";
            btnBlacklistProvider.Size = new Size(221, 56);
            btnBlacklistProvider.TabIndex = 6;
            btnBlacklistProvider.Text = "Blacklist Provider";
            btnBlacklistProvider.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.HotTrack;
            btnRefresh.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = SystemColors.ButtonHighlight;
            btnRefresh.Location = new Point(12, 295);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(132, 47);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // lblTransactions
            // 
            lblTransactions.AutoSize = true;
            lblTransactions.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTransactions.Location = new Point(22, 367);
            lblTransactions.Name = "lblTransactions";
            lblTransactions.Size = new Size(208, 28);
            lblTransactions.TabIndex = 8;
            lblTransactions.Text = "Transaction History";
            // 
            // dgvTransactions
            // 
            dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransactions.Location = new Point(295, 329);
            dgvTransactions.Name = "dgvTransactions";
            dgvTransactions.RowHeadersWidth = 62;
            dgvTransactions.Size = new Size(1101, 112);
            dgvTransactions.TabIndex = 9;
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1427, 499);
            Controls.Add(dgvTransactions);
            Controls.Add(lblTransactions);
            Controls.Add(btnRefresh);
            Controls.Add(btnBlacklistProvider);
            Controls.Add(dgvFeedback);
            Controls.Add(lblFeedback);
            Controls.Add(btnApproveProvider);
            Controls.Add(dgvPendingProviders);
            Controls.Add(lblPending);
            Controls.Add(lblTitle);
            Name = "AdminDashboard";
            Text = "AdminDashboard";
            ((System.ComponentModel.ISupportInitialize)dgvPendingProviders).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvFeedback).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblPending;
        private DataGridView dgvPendingProviders;
        private Button btnApproveProvider;
        private Label lblFeedback;
        private DataGridView dgvFeedback;
        private Button btnBlacklistProvider;
        private Button btnRefresh;
        private Label lblTransactions;
        private DataGridView dgvTransactions;
    }
}