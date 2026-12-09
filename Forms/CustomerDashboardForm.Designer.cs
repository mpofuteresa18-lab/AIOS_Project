namespace AIOS_Project.Forms
{
    partial class CustomerDashboardForm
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
            lblService = new Label();
            txtServiceType = new TextBox();
            lblRegion = new Label();
            cmbRegion = new ComboBox();
            btnSearch = new Button();
            dgvProviders = new DataGridView();
            btnRequestService = new Button();
            grpFeedback = new GroupBox();
            lblCompletedRequest = new Label();
            cmbCompletedRequests = new ComboBox();
            lblRating = new Label();
            nudRating = new NumericUpDown();
            lblFeedbackComments = new Label();
            txtFeedbackComments = new TextBox();
            btnSubmitFeedback = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProviders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRating).BeginInit();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = SystemColors.HotTrack;
            lblWelcome.Font = new Font("Microsoft New Tai Lue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(29, 19);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(470, 31);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome to AIOS Customer DashBoard!";
            // 
            // lblService
            // 
            lblService.AutoSize = true;
            lblService.BorderStyle = BorderStyle.FixedSingle;
            lblService.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblService.Location = new Point(29, 84);
            lblService.Name = "lblService";
            lblService.Size = new Size(147, 30);
            lblService.TabIndex = 1;
            lblService.Text = "Select Service";
            // 
            // txtServiceType
            // 
            txtServiceType.Location = new Point(22, 129);
            txtServiceType.Name = "txtServiceType";
            txtServiceType.Size = new Size(150, 31);
            txtServiceType.TabIndex = 2;
            // 
            // lblRegion
            // 
            lblRegion.AutoSize = true;
            lblRegion.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRegion.Location = new Point(22, 180);
            lblRegion.Name = "lblRegion";
            lblRegion.Size = new Size(141, 28);
            lblRegion.TabIndex = 3;
            lblRegion.Text = "Select Region";
            // 
            // cmbRegion
            // 
            cmbRegion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRegion.FormattingEnabled = true;
            cmbRegion.Items.AddRange(new object[] { "Gaborone", "Mogoditshane", "Tlokweng", "Phakalane", "Gabane", "Mmopane", "Metsimotlhabe" });
            cmbRegion.Location = new Point(22, 211);
            cmbRegion.Name = "cmbRegion";
            cmbRegion.Size = new Size(182, 33);
            cmbRegion.TabIndex = 4;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.HotTrack;
            btnSearch.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = SystemColors.ButtonHighlight;
            btnSearch.Location = new Point(29, 284);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(193, 72);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Search Providers";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvProviders
            // 
            dgvProviders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProviders.Location = new Point(228, 101);
            dgvProviders.Name = "dgvProviders";
            dgvProviders.RowHeadersWidth = 62;
            dgvProviders.Size = new Size(366, 245);
            dgvProviders.TabIndex = 6;
            // 
            // btnRequestService
            // 
            btnRequestService.BackColor = SystemColors.HotTrack;
            btnRequestService.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRequestService.ForeColor = SystemColors.ButtonHighlight;
            btnRequestService.Location = new Point(22, 362);
            btnRequestService.Name = "btnRequestService";
            btnRequestService.Size = new Size(182, 61);
            btnRequestService.TabIndex = 7;
            btnRequestService.Text = "Request Service";
            btnRequestService.UseVisualStyleBackColor = false;
            btnRequestService.Click += btnRequestService_Click;
            // 
            // grpFeedback
            // 
            grpFeedback.Location = new Point(615, 19);
            grpFeedback.Name = "grpFeedback";
            grpFeedback.Size = new Size(257, 39);
            grpFeedback.TabIndex = 8;
            grpFeedback.TabStop = false;
            grpFeedback.Text = "CustomerFeedback";
            // 
            // lblCompletedRequest
            // 
            lblCompletedRequest.AutoSize = true;
            lblCompletedRequest.BackColor = SystemColors.HotTrack;
            lblCompletedRequest.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompletedRequest.Location = new Point(615, 66);
            lblCompletedRequest.Name = "lblCompletedRequest";
            lblCompletedRequest.Size = new Size(258, 28);
            lblCompletedRequest.TabIndex = 9;
            lblCompletedRequest.Text = "Select Completed Service";
            // 
            // cmbCompletedRequests
            // 
            cmbCompletedRequests.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCompletedRequests.FormattingEnabled = true;
            cmbCompletedRequests.Location = new Point(617, 110);
            cmbCompletedRequests.Name = "cmbCompletedRequests";
            cmbCompletedRequests.Size = new Size(182, 33);
            cmbCompletedRequests.TabIndex = 10;
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.BackColor = SystemColors.HotTrack;
            lblRating.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRating.Location = new Point(617, 163);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(178, 28);
            lblRating.TabIndex = 11;
            lblRating.Text = "Rate Service(1-5)";
            // 
            // nudRating
            // 
            nudRating.Location = new Point(617, 213);
            nudRating.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            nudRating.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRating.Name = "nudRating";
            nudRating.Size = new Size(180, 31);
            nudRating.TabIndex = 12;
            nudRating.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblFeedbackComments
            // 
            lblFeedbackComments.AutoSize = true;
            lblFeedbackComments.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFeedbackComments.Location = new Point(617, 252);
            lblFeedbackComments.Name = "lblFeedbackComments";
            lblFeedbackComments.Size = new Size(118, 28);
            lblFeedbackComments.TabIndex = 13;
            lblFeedbackComments.Text = "Comments";
            // 
            // txtFeedbackComments
            // 
            txtFeedbackComments.Location = new Point(617, 300);
            txtFeedbackComments.Multiline = true;
            txtFeedbackComments.Name = "txtFeedbackComments";
            txtFeedbackComments.Size = new Size(150, 46);
            txtFeedbackComments.TabIndex = 14;
            // 
            // btnSubmitFeedback
            // 
            btnSubmitFeedback.BackColor = SystemColors.HotTrack;
            btnSubmitFeedback.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmitFeedback.Location = new Point(615, 362);
            btnSubmitFeedback.Name = "btnSubmitFeedback";
            btnSubmitFeedback.Size = new Size(206, 61);
            btnSubmitFeedback.TabIndex = 15;
            btnSubmitFeedback.Text = "Submit Feedback";
            btnSubmitFeedback.UseVisualStyleBackColor = false;
            // 
            // CustomerDashboardForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(971, 450);
            Controls.Add(btnSubmitFeedback);
            Controls.Add(txtFeedbackComments);
            Controls.Add(lblFeedbackComments);
            Controls.Add(nudRating);
            Controls.Add(lblRating);
            Controls.Add(cmbCompletedRequests);
            Controls.Add(lblCompletedRequest);
            Controls.Add(grpFeedback);
            Controls.Add(btnRequestService);
            Controls.Add(dgvProviders);
            Controls.Add(btnSearch);
            Controls.Add(cmbRegion);
            Controls.Add(lblRegion);
            Controls.Add(txtServiceType);
            Controls.Add(lblService);
            Controls.Add(lblWelcome);
            Name = "CustomerDashboardForm";
            Text = "CustomerDashboardForm";
            ((System.ComponentModel.ISupportInitialize)dgvProviders).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRating).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Label lblService;
        private TextBox txtServiceType;
        private Label lblRegion;
        private ComboBox cmbRegion;
        private Button btnSearch;
        private DataGridView dgvProviders;
        private Button btnRequestService;
        private GroupBox grpFeedback;
        private Label lblCompletedRequest;
        private ComboBox cmbCompletedRequests;
        private Label lblRating;
        private NumericUpDown nudRating;
        private Label lblFeedbackComments;
        private TextBox txtFeedbackComments;
        private Button btnSubmitFeedback;
    }
}