using System.Windows.Forms;

namespace REZERVASYON_2._0
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            cboEmployee = new ComboBox();
            cboRoomType = new ComboBox();
            dtpCheckIn = new DateTimePicker();
            dtpCheckOut = new DateTimePicker();
            numAdult = new NumericUpDown();
            numChild = new NumericUpDown();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtPhone = new TextBox();
            cboAccount = new ComboBox();
            txtTotal = new TextBox();
            txtDeposit = new TextBox();
            txtDue = new TextBox();
            btnCreate = new Button();
            btnCopyCustomer = new Button();
            btnCopyFrontdesk = new Button();
            menuMain = new MenuStrip();
            fileMenu = new ToolStripMenuItem();
            mnuManageAccounts = new ToolStripMenuItem();
            mnuManagePrices = new ToolStripMenuItem();
            mnuGetQuote = new ToolStripMenuItem();
            errorProvider1 = new ErrorProvider(components);
            lblEmployee = new Label();
            lblRoomType = new Label();
            lblCheckIn = new Label();
            lblCheckOut = new Label();
            lblPersonCount = new Label();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblPhone = new Label();
            lblAccount = new Label();
            lblTotal = new Label();
            lblDeposit = new Label();
            lblDue = new Label();
            ((System.ComponentModel.ISupportInitialize)numAdult).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numChild).BeginInit();
            menuMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // cboEmployee
            // 
            cboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmployee.Location = new Point(180, 58);
            cboEmployee.Name = "cboEmployee";
            cboEmployee.Size = new Size(180, 23);
            cboEmployee.TabIndex = 12;
            // 
            // cboRoomType
            // 
            cboRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoomType.Location = new Point(180, 88);
            cboRoomType.Name = "cboRoomType";
            cboRoomType.Size = new Size(180, 23);
            cboRoomType.TabIndex = 13;
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.CustomFormat = "dd.MM.yyyy";
            dtpCheckIn.Format = DateTimePickerFormat.Custom;
            dtpCheckIn.Location = new Point(180, 118);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(150, 23);
            dtpCheckIn.TabIndex = 14;
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.CustomFormat = "dd.MM.yyyy";
            dtpCheckOut.Format = DateTimePickerFormat.Custom;
            dtpCheckOut.Location = new Point(180, 148);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(150, 23);
            dtpCheckOut.TabIndex = 15;
            // 
            // numAdult
            // 
            numAdult.Location = new Point(180, 178);
            numAdult.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numAdult.Name = "numAdult";
            numAdult.Size = new Size(60, 23);
            numAdult.TabIndex = 16;
            numAdult.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // numChild
            // 
            numChild.Location = new Point(250, 178);
            numChild.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numChild.Name = "numChild";
            numChild.Size = new Size(60, 23);
            numChild.TabIndex = 17;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(180, 208);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(180, 23);
            txtFirstName.TabIndex = 18;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(180, 238);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(180, 23);
            txtLastName.TabIndex = 19;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(180, 268);
            txtPhone.MaxLength = 11;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(180, 23);
            txtPhone.TabIndex = 20;
            // 
            // cboAccount
            // 
            cboAccount.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAccount.Location = new Point(180, 298);
            cboAccount.Name = "cboAccount";
            cboAccount.Size = new Size(180, 23);
            cboAccount.TabIndex = 21;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(180, 328);
            txtTotal.Name = "txtTotal";
            txtTotal.PlaceholderText = "Tutar Girin";
            txtTotal.Size = new Size(180, 23);
            txtTotal.TabIndex = 22;
            // 
            // txtDeposit
            // 
            txtDeposit.Location = new Point(180, 358);
            txtDeposit.Name = "txtDeposit";
            txtDeposit.PlaceholderText = "Tutar Girin";
            txtDeposit.Size = new Size(180, 23);
            txtDeposit.TabIndex = 23;
            // 
            // txtDue
            // 
            txtDue.BackColor = Color.Gainsboro;
            txtDue.Location = new Point(180, 388);
            txtDue.Name = "txtDue";
            txtDue.ReadOnly = true;
            txtDue.Size = new Size(180, 23);
            txtDue.TabIndex = 24;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.LightSteelBlue;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Location = new Point(65, 430);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(120, 40);
            btnCreate.TabIndex = 26;
            btnCreate.Text = "Rezervasyon Yap";
            btnCreate.UseVisualStyleBackColor = false;
            // 
            // btnCopyCustomer
            // 
            btnCopyCustomer.BackColor = Color.DarkTurquoise;
            btnCopyCustomer.FlatStyle = FlatStyle.Flat;
            btnCopyCustomer.Location = new Point(210, 430);
            btnCopyCustomer.Name = "btnCopyCustomer";
            btnCopyCustomer.Size = new Size(120, 40);
            btnCopyCustomer.TabIndex = 27;
            btnCopyCustomer.Text = "Müşteri İçin Kopyala";
            btnCopyCustomer.UseVisualStyleBackColor = false;
            // 
            // btnCopyFrontdesk
            // 
            btnCopyFrontdesk.BackColor = Color.YellowGreen;
            btnCopyFrontdesk.FlatStyle = FlatStyle.Flat;
            btnCopyFrontdesk.Location = new Point(355, 430);
            btnCopyFrontdesk.Name = "btnCopyFrontdesk";
            btnCopyFrontdesk.Size = new Size(120, 40);
            btnCopyFrontdesk.TabIndex = 28;
            btnCopyFrontdesk.Text = "Resepsiyon İçin Kopyala";
            btnCopyFrontdesk.UseVisualStyleBackColor = false;
            // 
            // menuMain
            // 
            menuMain.Items.AddRange(new ToolStripItem[] { fileMenu });
            menuMain.Location = new Point(0, 0);
            menuMain.Name = "menuMain";
            menuMain.Size = new Size(563, 24);
            menuMain.TabIndex = 100;
            menuMain.Text = "menuMain";
            // 
            // fileMenu
            // 
            fileMenu.DropDownItems.AddRange(new ToolStripItem[] { mnuManageAccounts, mnuManagePrices, mnuGetQuote });
            fileMenu.Name = "fileMenu";
            fileMenu.Size = new Size(51, 20);
            fileMenu.Text = "Dosya";
            // 
            // mnuManageAccounts
            // 
            mnuManageAccounts.Name = "mnuManageAccounts";
            mnuManageAccounts.Size = new Size(180, 22);
            mnuManageAccounts.Text = "Hesapları Yönet";
            // 
            // mnuManagePrices
            // 
            mnuManagePrices.Name = "mnuManagePrices";
            mnuManagePrices.Size = new Size(180, 22);
            mnuManagePrices.Text = "Fiyatları Yönet";
            // 
            // mnuGetQuote
            // 
            mnuGetQuote.Name = "mnuGetQuote";
            mnuGetQuote.Size = new Size(180, 22);
            mnuGetQuote.Text = "Fiyat Al";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // lblEmployee
            // 
            lblEmployee.AutoSize = true;
            lblEmployee.Location = new Point(30, 60);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(132, 15);
            lblEmployee.TabIndex = 0;
            lblEmployee.Text = "Rezervasyon Sorumlusu";
            // 
            // lblRoomType
            // 
            lblRoomType.AutoSize = true;
            lblRoomType.Location = new Point(30, 90);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(52, 15);
            lblRoomType.TabIndex = 1;
            lblRoomType.Text = "Oda Tipi";
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Location = new Point(30, 120);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(62, 15);
            lblCheckIn.TabIndex = 2;
            lblCheckIn.Text = "Giriş Tarihi";
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Location = new Point(30, 150);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(64, 15);
            lblCheckOut.TabIndex = 3;
            lblCheckOut.Text = "Çıkış Tarihi";
            // 
            // lblPersonCount
            // 
            lblPersonCount.AutoSize = true;
            lblPersonCount.Location = new Point(30, 180);
            lblPersonCount.Name = "lblPersonCount";
            lblPersonCount.Size = new Size(92, 15);
            lblPersonCount.TabIndex = 4;
            lblPersonCount.Text = "Yetişkin / Çocuk";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(30, 210);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(68, 15);
            lblFirstName.TabIndex = 5;
            lblFirstName.Text = "Misafir İsim";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(30, 240);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(87, 15);
            lblLastName.TabIndex = 6;
            lblLastName.Text = "Misafir Soyisim";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(30, 270);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(139, 15);
            lblPhone.TabIndex = 7;
            lblPhone.Text = "Misafir Telefon Numarası";
            // 
            // lblAccount
            // 
            lblAccount.AutoSize = true;
            lblAccount.Location = new Point(30, 300);
            lblAccount.Name = "lblAccount";
            lblAccount.Size = new Size(40, 15);
            lblAccount.TabIndex = 8;
            lblAccount.Text = "Hesap";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(30, 330);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(89, 15);
            lblTotal.TabIndex = 9;
            lblTotal.Text = "Toplam Ödeme";
            // 
            // lblDeposit
            // 
            lblDeposit.AutoSize = true;
            lblDeposit.Location = new Point(30, 360);
            lblDeposit.Name = "lblDeposit";
            lblDeposit.Size = new Size(81, 15);
            lblDeposit.TabIndex = 10;
            lblDeposit.Text = "Alınan Kapora";
            // 
            // lblDue
            // 
            lblDue.AutoSize = true;
            lblDue.Location = new Point(30, 390);
            lblDue.Name = "lblDue";
            lblDue.Size = new Size(83, 15);
            lblDue.TabIndex = 11;
            lblDue.Text = "Alınacak Ücret";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(563, 496);
            Controls.Add(lblEmployee);
            Controls.Add(lblRoomType);
            Controls.Add(lblCheckIn);
            Controls.Add(lblCheckOut);
            Controls.Add(lblPersonCount);
            Controls.Add(lblFirstName);
            Controls.Add(lblLastName);
            Controls.Add(lblPhone);
            Controls.Add(lblAccount);
            Controls.Add(lblTotal);
            Controls.Add(lblDeposit);
            Controls.Add(lblDue);
            Controls.Add(cboEmployee);
            Controls.Add(cboRoomType);
            Controls.Add(dtpCheckIn);
            Controls.Add(dtpCheckOut);
            Controls.Add(numAdult);
            Controls.Add(numChild);
            Controls.Add(txtFirstName);
            Controls.Add(txtLastName);
            Controls.Add(txtPhone);
            Controls.Add(cboAccount);
            Controls.Add(txtTotal);
            Controls.Add(txtDeposit);
            Controls.Add(txtDue);
            Controls.Add(btnCreate);
            Controls.Add(btnCopyCustomer);
            Controls.Add(btnCopyFrontdesk);
            Controls.Add(menuMain);
            MainMenuStrip = menuMain;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pyramid Rezervasyon Yardımcısı";
            ((System.ComponentModel.ISupportInitialize)numAdult).EndInit();
            ((System.ComponentModel.ISupportInitialize)numChild).EndInit();
            menuMain.ResumeLayout(false);
            menuMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        // Fields
        private System.Windows.Forms.ComboBox cboEmployee;
        private System.Windows.Forms.ComboBox cboRoomType;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.NumericUpDown numAdult;
        private System.Windows.Forms.NumericUpDown numChild;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.ComboBox cboAccount;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.TextBox txtDeposit;
        private System.Windows.Forms.TextBox txtDue;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnCopyCustomer;
        private System.Windows.Forms.Button btnCopyFrontdesk;

        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem fileMenu;
        private System.Windows.Forms.ToolStripMenuItem mnuManageAccounts;
        private System.Windows.Forms.ToolStripMenuItem mnuManagePrices;
        private System.Windows.Forms.ToolStripMenuItem mnuGetQuote;

        private System.Windows.Forms.ErrorProvider errorProvider1;

        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.Label lblRoomType;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.Label lblPersonCount;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblAccount;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblDeposit;
        private System.Windows.Forms.Label lblDue;
    }
}
