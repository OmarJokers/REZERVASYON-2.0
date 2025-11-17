namespace REZERVASYON_2._0
{
    partial class FrmGetQuote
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
            lblRoomType = new Label();
            lblIn = new Label();
            lblOut = new Label();
            lblAdultCount = new Label();
            lblTotal = new Label();
            cboRoomType = new ComboBox();
            dtpIn = new DateTimePicker();
            dtpOut = new DateTimePicker();
            numAdults = new NumericUpDown();
            txtTotal = new TextBox();
            btnCalculate = new Button();
            ((System.ComponentModel.ISupportInitialize)numAdults).BeginInit();
            SuspendLayout();
            // 
            // lblRoomType
            // 
            lblRoomType.AutoSize = true;
            lblRoomType.Location = new Point(12, 9);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(52, 15);
            lblRoomType.TabIndex = 0;
            lblRoomType.Text = "Oda Tipi";
            // 
            // lblIn
            // 
            lblIn.AutoSize = true;
            lblIn.Location = new Point(12, 41);
            lblIn.Name = "lblIn";
            lblIn.Size = new Size(30, 15);
            lblIn.TabIndex = 1;
            lblIn.Text = "Giriş";
            // 
            // lblOut
            // 
            lblOut.AutoSize = true;
            lblOut.Location = new Point(12, 70);
            lblOut.Name = "lblOut";
            lblOut.Size = new Size(32, 15);
            lblOut.TabIndex = 2;
            lblOut.Text = "Çıkış";
            // 
            // lblAdultCount
            // 
            lblAdultCount.AutoSize = true;
            lblAdultCount.Location = new Point(12, 95);
            lblAdultCount.Name = "lblAdultCount";
            lblAdultCount.Size = new Size(79, 15);
            lblAdultCount.TabIndex = 3;
            lblAdultCount.Text = "Yetişkin Sayısı";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(12, 125);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(32, 15);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "Fiyat";
            // 
            // cboRoomType
            // 
            cboRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoomType.FormattingEnabled = true;
            cboRoomType.Location = new Point(126, 6);
            cboRoomType.Name = "cboRoomType";
            cboRoomType.Size = new Size(200, 23);
            cboRoomType.TabIndex = 5;
            // 
            // dtpIn
            // 
            dtpIn.Location = new Point(126, 35);
            dtpIn.Name = "dtpIn";
            dtpIn.Size = new Size(200, 23);
            dtpIn.TabIndex = 6;
            // 
            // dtpOut
            // 
            dtpOut.Location = new Point(126, 64);
            dtpOut.Name = "dtpOut";
            dtpOut.Size = new Size(200, 23);
            dtpOut.TabIndex = 7;
            // 
            // numAdults
            // 
            numAdults.Location = new Point(127, 93);
            numAdults.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numAdults.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAdults.Name = "numAdults";
            numAdults.Size = new Size(199, 23);
            numAdults.TabIndex = 8;
            numAdults.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(127, 122);
            txtTotal.Multiline = true;
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(199, 23);
            txtTotal.TabIndex = 9;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(127, 159);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(199, 23);
            btnCalculate.TabIndex = 10;
            btnCalculate.Text = "İlgili Fiyat Listesini Kopyala";
            btnCalculate.UseVisualStyleBackColor = true;
            // 
            // FrmGetQuote
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(379, 194);
            Controls.Add(btnCalculate);
            Controls.Add(txtTotal);
            Controls.Add(numAdults);
            Controls.Add(dtpOut);
            Controls.Add(dtpIn);
            Controls.Add(cboRoomType);
            Controls.Add(lblTotal);
            Controls.Add(lblAdultCount);
            Controls.Add(lblOut);
            Controls.Add(lblIn);
            Controls.Add(lblRoomType);
            Name = "FrmGetQuote";
            Text = "FrmGetQuote";
            ((System.ComponentModel.ISupportInitialize)numAdults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRoomType;
        private Label lblIn;
        private Label lblOut;
        private Label lblAdultCount;
        private Label lblTotal;
        private ComboBox cboRoomType;
        private DateTimePicker dtpIn;
        private DateTimePicker dtpOut;
        private NumericUpDown numAdults;
        private TextBox txtTotal;
        private Button btnCalculate;
    }
}