namespace REZERVASYON_2._0
{
    partial class FrmAccounts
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
            lblOwner = new Label();
            lblIBAN = new Label();
            label5 = new Label();
            lblPaymentMethods = new Label();
            lblModifiedAt = new Label();
            txtCreatedAt = new TextBox();
            txtTitle = new TextBox();
            txtOwner = new TextBox();
            txtIBAN = new TextBox();
            txtPaymentMethods = new TextBox();
            txtModifiedAt = new TextBox();
            btnSave = new Button();
            lstAccounts = new ListBox();
            SuspendLayout();
            // 
            // lblCreatedAt
            // 
            lblCreatedAt.AutoSize = true;
            lblCreatedAt.Location = new Point(12, 13);
            lblCreatedAt.Name = "lblCreatedAt";
            lblCreatedAt.Size = new Size(105, 15);
            lblCreatedAt.TabIndex = 0;
            lblCreatedAt.Text = "Oluşturulma Tarihi";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(12, 42);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(37, 15);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Başlık";
            // 
            // lblOwner
            // 
            lblOwner.AutoSize = true;
            lblOwner.Location = new Point(12, 71);
            lblOwner.Name = "lblOwner";
            lblOwner.Size = new Size(75, 15);
            lblOwner.TabIndex = 2;
            lblOwner.Text = "Hesap Sahibi";
            // 
            // lblIBAN
            // 
            lblIBAN.AutoSize = true;
            lblIBAN.Location = new Point(12, 100);
            lblIBAN.Name = "lblIBAN";
            lblIBAN.Size = new Size(94, 15);
            lblIBAN.TabIndex = 3;
            lblIBAN.Text = "Hesap Numarası";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(191, 226);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
            label5.TabIndex = 4;
            label5.Text = "label5";
            // 
            // lblPaymentMethods
            // 
            lblPaymentMethods.AutoSize = true;
            lblPaymentMethods.Location = new Point(11, 129);
            lblPaymentMethods.Name = "lblPaymentMethods";
            lblPaymentMethods.Size = new Size(106, 15);
            lblPaymentMethods.TabIndex = 5;
            lblPaymentMethods.Text = "Ödeme Yöntemleri";
            // 
            // lblModifiedAt
            // 
            lblModifiedAt.AutoSize = true;
            lblModifiedAt.Location = new Point(12, 158);
            lblModifiedAt.Name = "lblModifiedAt";
            lblModifiedAt.Size = new Size(101, 15);
            lblModifiedAt.TabIndex = 6;
            lblModifiedAt.Text = "Kaydedilme Tarihi";
            // 
            // txtCreatedAt
            // 
            txtCreatedAt.Location = new Point(180, 10);
            txtCreatedAt.Name = "txtCreatedAt";
            txtCreatedAt.Size = new Size(158, 23);
            txtCreatedAt.TabIndex = 7;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(180, 39);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(158, 23);
            txtTitle.TabIndex = 8;
            // 
            // txtOwner
            // 
            txtOwner.Location = new Point(180, 68);
            txtOwner.Name = "txtOwner";
            txtOwner.Size = new Size(158, 23);
            txtOwner.TabIndex = 9;
            // 
            // txtIBAN
            // 
            txtIBAN.Location = new Point(180, 97);
            txtIBAN.Name = "txtIBAN";
            txtIBAN.Size = new Size(158, 23);
            txtIBAN.TabIndex = 10;
            // 
            // txtPaymentMethods
            // 
            txtPaymentMethods.Location = new Point(180, 126);
            txtPaymentMethods.Name = "txtPaymentMethods";
            txtPaymentMethods.Size = new Size(158, 23);
            txtPaymentMethods.TabIndex = 11;
            // 
            // txtModifiedAt
            // 
            txtModifiedAt.Location = new Point(180, 155);
            txtModifiedAt.Name = "txtModifiedAt";
            txtModifiedAt.Size = new Size(158, 23);
            txtModifiedAt.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(180, 188);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 14;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // lstAccounts
            // 
            lstAccounts.FormattingEnabled = true;
            lstAccounts.ItemHeight = 15;
            lstAccounts.Location = new Point(344, -3);
            lstAccounts.Name = "lstAccounts";
            lstAccounts.Size = new Size(207, 229);
            lstAccounts.TabIndex = 15;
            // 
            // FrmAccounts
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(548, 226);
            Controls.Add(lstAccounts);
            Controls.Add(btnSave);
            Controls.Add(txtModifiedAt);
            Controls.Add(txtPaymentMethods);
            Controls.Add(txtIBAN);
            Controls.Add(txtOwner);
            Controls.Add(txtTitle);
            Controls.Add(txtCreatedAt);
            Controls.Add(lblModifiedAt);
            Controls.Add(lblPaymentMethods);
            Controls.Add(label5);
            Controls.Add(lblIBAN);
            Controls.Add(lblOwner);
            Controls.Add(lblTitle);
            Controls.Add(lblCreatedAt);
            Name = "FrmAccounts";
            Text = "Hesapları Yönet";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCreatedAt;
        private Label lblTitle;
        private Label lblOwner;
        private Label lblIBAN;
        private Label label5;
        private Label lblPaymentMethods;
        private Label lblModifiedAt;
        private TextBox txtCreatedAt;
        private TextBox txtTitle;
        private TextBox txtOwner;
        private TextBox txtIBAN;
        private TextBox txtPaymentMethods;
        private TextBox txtModifiedAt;
        private Button btnSave;
        private ListBox lstAccounts;
    }
}