namespace REZERVASYON_2._0
{
    partial class FrmPrices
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
            lblCreatedAt = new Label();
            lblTitle = new Label();
            lblIn = new Label();
            lblOut = new Label();
            txtCreatedAt = new TextBox();
            txtTitle = new TextBox();
            dtpCheckIn = new DateTimePicker();
            dtpCheckOut = new DateTimePicker();
            btnSave = new Button();
            treePrices = new TreeView();
            SuspendLayout();
            // 
            // lblCreatedAt
            // 
            lblCreatedAt.AutoSize = true;
            lblCreatedAt.Location = new Point(12, 20);
            lblCreatedAt.Name = "lblCreatedAt";
            lblCreatedAt.Size = new Size(105, 15);
            lblCreatedAt.TabIndex = 0;
            lblCreatedAt.Text = "Oluşturulma Tarihi";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(12, 49);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(37, 15);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Başlık";
            // 
            // lblIn
            // 
            lblIn.AutoSize = true;
            lblIn.Location = new Point(12, 81);
            lblIn.Name = "lblIn";
            lblIn.Size = new Size(55, 15);
            lblIn.TabIndex = 2;
            lblIn.Text = "Check-in";
            // 
            // lblOut
            // 
            lblOut.AutoSize = true;
            lblOut.Location = new Point(12, 110);
            lblOut.Name = "lblOut";
            lblOut.Size = new Size(63, 15);
            lblOut.TabIndex = 3;
            lblOut.Text = "Check-out";
            // 
            // txtCreatedAt
            // 
            txtCreatedAt.Location = new Point(136, 17);
            txtCreatedAt.Name = "txtCreatedAt";
            txtCreatedAt.Size = new Size(165, 23);
            txtCreatedAt.TabIndex = 4;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(136, 46);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(165, 23);
            txtTitle.TabIndex = 5;
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.Location = new Point(136, 75);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(165, 23);
            dtpCheckIn.TabIndex = 6;
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.Location = new Point(136, 104);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(165, 23);
            dtpCheckOut.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(226, 173);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 8;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // treePrices
            // 
            treePrices.HideSelection = false;
            treePrices.Location = new Point(324, 12);
            treePrices.Name = "treePrices";
            treePrices.Size = new Size(210, 202);
            treePrices.TabIndex = 9;
            // 
            // FrmPrices
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(546, 226);
            Controls.Add(treePrices);
            Controls.Add(btnSave);
            Controls.Add(dtpCheckOut);
            Controls.Add(dtpCheckIn);
            Controls.Add(txtTitle);
            Controls.Add(txtCreatedAt);
            Controls.Add(lblOut);
            Controls.Add(lblIn);
            Controls.Add(lblTitle);
            Controls.Add(lblCreatedAt);
            Name = "FrmPrices";
            Text = "Fiyatları Yönet";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCreatedAt;
        private Label lblTitle;
        private Label lblIn;
        private Label lblOut;
        private TextBox txtCreatedAt;
        private TextBox txtTitle;
        private DateTimePicker dtpCheckIn;
        private DateTimePicker dtpCheckOut;
        private Button btnSave;
        private TreeView treePrices;
    }
}