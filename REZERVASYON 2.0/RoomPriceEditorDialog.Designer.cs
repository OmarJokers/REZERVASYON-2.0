namespace REZERVASYON_2._0
{
    partial class RoomPriceEditorDialog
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
            lblRoomType = new Label();
            lblPrice = new Label();
            txtTitle = new TextBox();
            txtPrice = new TextBox();
            cmbRoomType = new ComboBox();
            chkWeekend = new CheckBox();
            btnSave = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(37, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Başlık";
            // 
            // lblRoomType
            // 
            lblRoomType.AutoSize = true;
            lblRoomType.Location = new Point(12, 38);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(52, 15);
            lblRoomType.TabIndex = 1;
            lblRoomType.Text = "Oda Tipi";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(11, 67);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(35, 15);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "Fiyatı";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(72, 6);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(189, 23);
            txtTitle.TabIndex = 4;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(72, 64);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(189, 23);
            txtPrice.TabIndex = 6;
            // 
            // cmbRoomType
            // 
            cmbRoomType.FormattingEnabled = true;
            cmbRoomType.Location = new Point(72, 35);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(189, 23);
            cmbRoomType.TabIndex = 7;
            // 
            // chkWeekend
            // 
            chkWeekend.AutoSize = true;
            chkWeekend.Location = new Point(72, 93);
            chkWeekend.Name = "chkWeekend";
            chkWeekend.Size = new Size(132, 19);
            chkWeekend.TabIndex = 8;
            chkWeekend.Text = "Haftasonu fiyatı mı?";
            chkWeekend.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(186, 118);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 9;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // RoomPriceEditorDialog
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(277, 153);
            Controls.Add(btnSave);
            Controls.Add(chkWeekend);
            Controls.Add(cmbRoomType);
            Controls.Add(txtPrice);
            Controls.Add(txtTitle);
            Controls.Add(lblPrice);
            Controls.Add(lblRoomType);
            Controls.Add(lblTitle);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RoomPriceEditorDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Oda Fiyatı Düzenle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblRoomType;
        private Label lblPrice;
        private TextBox txtTitle;
        private TextBox txtPrice;
        private ComboBox cmbRoomType;
        private CheckBox chkWeekend;
        private Button btnSave;
    }
}