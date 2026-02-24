namespace CPV
{
	public partial class frmPaymentVoucher
	{
		/// <summary>/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		/// <summary>/// Clean up any resources being used.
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
		/// Required method for Designer support - do not modify/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPaymentVoucher));
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtNo = new System.Windows.Forms.TextBox();
            this.labNo = new System.Windows.Forms.Label();
            this.labVDate = new System.Windows.Forms.Label();
            this.labBeneficiary = new System.Windows.Forms.Label();
            this.labOnAccount = new System.Windows.Forms.Label();
            this.txtChequeDrawn = new System.Windows.Forms.TextBox();
            this.labChequeDrawn = new System.Windows.Forms.Label();
            this.txtChequeNo = new System.Windows.Forms.TextBox();
            this.labChequeNo = new System.Windows.Forms.Label();
            this.txtAccountNo = new System.Windows.Forms.TextBox();
            this.labAccountNo = new System.Windows.Forms.Label();
            this.txtAccountNo1 = new System.Windows.Forms.TextBox();
            this.txtAccountNo2 = new System.Windows.Forms.TextBox();
            this.txtAccountNo3 = new System.Windows.Forms.TextBox();
            this.txtAccountNo4 = new System.Windows.Forms.TextBox();
            this.txtAccountNo5 = new System.Windows.Forms.TextBox();
            this.txtAccountNo6 = new System.Windows.Forms.TextBox();
            this.txtAccountNo7 = new System.Windows.Forms.TextBox();
            this.txtAccountNo8 = new System.Windows.Forms.TextBox();
            this.txtAccountName = new System.Windows.Forms.TextBox();
            this.labAccountName = new System.Windows.Forms.Label();
            this.txtAccountName1 = new System.Windows.Forms.TextBox();
            this.txtAccountName2 = new System.Windows.Forms.TextBox();
            this.txtAccountName3 = new System.Windows.Forms.TextBox();
            this.txtAccountName4 = new System.Windows.Forms.TextBox();
            this.txtAccountName5 = new System.Windows.Forms.TextBox();
            this.txtAccountName6 = new System.Windows.Forms.TextBox();
            this.txtAccountName7 = new System.Windows.Forms.TextBox();
            this.txtAccountName8 = new System.Windows.Forms.TextBox();
            this.txtDetail = new System.Windows.Forms.TextBox();
            this.labDetail = new System.Windows.Forms.Label();
            this.txtDetail1 = new System.Windows.Forms.TextBox();
            this.txtDetail2 = new System.Windows.Forms.TextBox();
            this.txtDetail3 = new System.Windows.Forms.TextBox();
            this.txtDetail4 = new System.Windows.Forms.TextBox();
            this.txtDetail5 = new System.Windows.Forms.TextBox();
            this.txtDetail6 = new System.Windows.Forms.TextBox();
            this.txtDetail7 = new System.Windows.Forms.TextBox();
            this.txtDetail8 = new System.Windows.Forms.TextBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.labAmount = new System.Windows.Forms.Label();
            this.txtAmount1 = new System.Windows.Forms.TextBox();
            this.txtAmount2 = new System.Windows.Forms.TextBox();
            this.txtAmount3 = new System.Windows.Forms.TextBox();
            this.txtAmount4 = new System.Windows.Forms.TextBox();
            this.txtAmount5 = new System.Windows.Forms.TextBox();
            this.txtAmount6 = new System.Windows.Forms.TextBox();
            this.txtAmount7 = new System.Windows.Forms.TextBox();
            this.txtAmount8 = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.printToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.DG = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cmbBeneficiary = new System.Windows.Forms.ComboBox();
            this.dtVDate = new System.Windows.Forms.DateTimePicker();
            this.txtOnAccount1 = new System.Windows.Forms.TextBox();
            this.txtOnAccount = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAmountInWords = new System.Windows.Forms.TextBox();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(35, 136);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(87, 20);
            this.txtID.TabIndex = 1;
            this.txtID.Text = "ID(10)";
            this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtID.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtID_KeyUp);
            // 
            // txtNo
            // 
            this.txtNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNo.Location = new System.Drawing.Point(147, 13);
            this.txtNo.Name = "txtNo";
            this.txtNo.Size = new System.Drawing.Size(95, 26);
            this.txtNo.TabIndex = 0;
            this.txtNo.Text = "No(50)";
            this.txtNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtNo_KeyUp);
            // 
            // labNo
            // 
            this.labNo.AutoSize = true;
            this.labNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labNo.Location = new System.Drawing.Point(8, 16);
            this.labNo.Name = "labNo";
            this.labNo.Size = new System.Drawing.Size(77, 20);
            this.labNo.TabIndex = 490;
            this.labNo.Text = "Serial No.";
            // 
            // labVDate
            // 
            this.labVDate.AutoSize = true;
            this.labVDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labVDate.Location = new System.Drawing.Point(511, 16);
            this.labVDate.Name = "labVDate";
            this.labVDate.Size = new System.Drawing.Size(44, 20);
            this.labVDate.TabIndex = 500;
            this.labVDate.Text = "Date";
            // 
            // labBeneficiary
            // 
            this.labBeneficiary.AutoSize = true;
            this.labBeneficiary.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labBeneficiary.Location = new System.Drawing.Point(8, 48);
            this.labBeneficiary.Name = "labBeneficiary";
            this.labBeneficiary.Size = new System.Drawing.Size(87, 20);
            this.labBeneficiary.TabIndex = 510;
            this.labBeneficiary.Text = "Beneficiary";
            // 
            // labOnAccount
            // 
            this.labOnAccount.AutoSize = true;
            this.labOnAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labOnAccount.Location = new System.Drawing.Point(8, 114);
            this.labOnAccount.Name = "labOnAccount";
            this.labOnAccount.Size = new System.Drawing.Size(111, 20);
            this.labOnAccount.TabIndex = 530;
            this.labOnAccount.Text = "On Account of";
            // 
            // txtChequeDrawn
            // 
            this.txtChequeDrawn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChequeDrawn.Location = new System.Drawing.Point(147, 175);
            this.txtChequeDrawn.Name = "txtChequeDrawn";
            this.txtChequeDrawn.Size = new System.Drawing.Size(525, 26);
            this.txtChequeDrawn.TabIndex = 5;
            this.txtChequeDrawn.Text = "ChequeDrawn(50)";
            this.txtChequeDrawn.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtChequeDrawn_KeyUp);
            // 
            // labChequeDrawn
            // 
            this.labChequeDrawn.AutoSize = true;
            this.labChequeDrawn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labChequeDrawn.Location = new System.Drawing.Point(8, 178);
            this.labChequeDrawn.Name = "labChequeDrawn";
            this.labChequeDrawn.Size = new System.Drawing.Size(134, 20);
            this.labChequeDrawn.TabIndex = 540;
            this.labChequeDrawn.Text = "Cheque drawn on";
            // 
            // txtChequeNo
            // 
            this.txtChequeNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChequeNo.Location = new System.Drawing.Point(147, 207);
            this.txtChequeNo.Name = "txtChequeNo";
            this.txtChequeNo.Size = new System.Drawing.Size(111, 26);
            this.txtChequeNo.TabIndex = 6;
            this.txtChequeNo.Text = "ChequeNo(50)";
            this.txtChequeNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtChequeNo_KeyUp);
            // 
            // labChequeNo
            // 
            this.labChequeNo.AutoSize = true;
            this.labChequeNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labChequeNo.Location = new System.Drawing.Point(8, 210);
            this.labChequeNo.Name = "labChequeNo";
            this.labChequeNo.Size = new System.Drawing.Size(93, 20);
            this.labChequeNo.TabIndex = 550;
            this.labChequeNo.Text = "Cheque No.";
            // 
            // txtAccountNo
            // 
            this.txtAccountNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountNo.Location = new System.Drawing.Point(7, 35);
            this.txtAccountNo.Name = "txtAccountNo";
            this.txtAccountNo.Size = new System.Drawing.Size(111, 26);
            this.txtAccountNo.TabIndex = 0;
            this.txtAccountNo.Text = "AccountNo(50)";
            this.txtAccountNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountNo_KeyUp);
            // 
            // labAccountNo
            // 
            this.labAccountNo.AutoSize = true;
            this.labAccountNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labAccountNo.Location = new System.Drawing.Point(27, 13);
            this.labAccountNo.Name = "labAccountNo";
            this.labAccountNo.Size = new System.Drawing.Size(70, 20);
            this.labAccountNo.TabIndex = 560;
            this.labAccountNo.Text = "A/C No.";
            // 
            // txtAccountNo1
            // 
            this.txtAccountNo1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountNo1.Location = new System.Drawing.Point(7, 69);
            this.txtAccountNo1.Name = "txtAccountNo1";
            this.txtAccountNo1.Size = new System.Drawing.Size(111, 26);
            this.txtAccountNo1.TabIndex = 4;
            this.txtAccountNo1.Text = "AccountNo1(50)";
            this.txtAccountNo1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountNo1_KeyUp);
            // 
            // txtAccountNo2
            // 
            this.txtAccountNo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountNo2.Location = new System.Drawing.Point(7, 103);
            this.txtAccountNo2.Name = "txtAccountNo2";
            this.txtAccountNo2.Size = new System.Drawing.Size(111, 26);
            this.txtAccountNo2.TabIndex = 8;
            this.txtAccountNo2.Text = "AccountNo2(50)";
            this.txtAccountNo2.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountNo2_KeyUp);
            // 
            // txtAccountNo3
            // 
            this.txtAccountNo3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountNo3.Location = new System.Drawing.Point(7, 138);
            this.txtAccountNo3.Name = "txtAccountNo3";
            this.txtAccountNo3.Size = new System.Drawing.Size(111, 26);
            this.txtAccountNo3.TabIndex = 12;
            this.txtAccountNo3.Text = "AccountNo3(50)";
            this.txtAccountNo3.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountNo3_KeyUp);
            // 
            // txtAccountNo4
            // 
            this.txtAccountNo4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountNo4.Location = new System.Drawing.Point(7, 173);
            this.txtAccountNo4.Name = "txtAccountNo4";
            this.txtAccountNo4.Size = new System.Drawing.Size(111, 26);
            this.txtAccountNo4.TabIndex = 16;
            this.txtAccountNo4.Text = "AccountNo4(50)";
            this.txtAccountNo4.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountNo4_KeyUp);
            // 
            // txtAccountNo5
            // 
            this.txtAccountNo5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountNo5.Location = new System.Drawing.Point(7, 208);
            this.txtAccountNo5.Name = "txtAccountNo5";
            this.txtAccountNo5.Size = new System.Drawing.Size(111, 26);
            this.txtAccountNo5.TabIndex = 20;
            this.txtAccountNo5.Text = "AccountNo5(50)";
            this.txtAccountNo5.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountNo5_KeyUp);
            // 
            // txtAccountNo6
            // 
            this.txtAccountNo6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountNo6.Location = new System.Drawing.Point(7, 242);
            this.txtAccountNo6.Name = "txtAccountNo6";
            this.txtAccountNo6.Size = new System.Drawing.Size(111, 26);
            this.txtAccountNo6.TabIndex = 24;
            this.txtAccountNo6.Text = "AccountNo6(50)";
            this.txtAccountNo6.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountNo6_KeyUp);
            // 
            // txtAccountNo7
            // 
            this.txtAccountNo7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountNo7.Location = new System.Drawing.Point(7, 276);
            this.txtAccountNo7.Name = "txtAccountNo7";
            this.txtAccountNo7.Size = new System.Drawing.Size(111, 26);
            this.txtAccountNo7.TabIndex = 28;
            this.txtAccountNo7.Text = "AccountNo7(50)";
            this.txtAccountNo7.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountNo7_KeyUp);
            // 
            // txtAccountNo8
            // 
            this.txtAccountNo8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountNo8.Location = new System.Drawing.Point(7, 310);
            this.txtAccountNo8.Name = "txtAccountNo8";
            this.txtAccountNo8.Size = new System.Drawing.Size(111, 26);
            this.txtAccountNo8.TabIndex = 32;
            this.txtAccountNo8.Text = "AccountNo8(50)";
            this.txtAccountNo8.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountNo8_KeyUp);
            // 
            // txtAccountName
            // 
            this.txtAccountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountName.Location = new System.Drawing.Point(124, 35);
            this.txtAccountName.Name = "txtAccountName";
            this.txtAccountName.Size = new System.Drawing.Size(147, 26);
            this.txtAccountName.TabIndex = 1;
            this.txtAccountName.Text = "AccountName(50)";
            this.txtAccountName.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountName_KeyUp);
            // 
            // labAccountName
            // 
            this.labAccountName.AutoSize = true;
            this.labAccountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labAccountName.Location = new System.Drawing.Point(150, 13);
            this.labAccountName.Name = "labAccountName";
            this.labAccountName.Size = new System.Drawing.Size(89, 20);
            this.labAccountName.TabIndex = 660;
            this.labAccountName.Text = "A/C Name";
            // 
            // txtAccountName1
            // 
            this.txtAccountName1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountName1.Location = new System.Drawing.Point(124, 69);
            this.txtAccountName1.Name = "txtAccountName1";
            this.txtAccountName1.Size = new System.Drawing.Size(147, 26);
            this.txtAccountName1.TabIndex = 5;
            this.txtAccountName1.Text = "AccountName1(50)";
            this.txtAccountName1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountName1_KeyUp);
            // 
            // txtAccountName2
            // 
            this.txtAccountName2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountName2.Location = new System.Drawing.Point(124, 103);
            this.txtAccountName2.Name = "txtAccountName2";
            this.txtAccountName2.Size = new System.Drawing.Size(147, 26);
            this.txtAccountName2.TabIndex = 9;
            this.txtAccountName2.Text = "AccountName2(50)";
            this.txtAccountName2.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountName2_KeyUp);
            // 
            // txtAccountName3
            // 
            this.txtAccountName3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountName3.Location = new System.Drawing.Point(124, 138);
            this.txtAccountName3.Name = "txtAccountName3";
            this.txtAccountName3.Size = new System.Drawing.Size(147, 26);
            this.txtAccountName3.TabIndex = 13;
            this.txtAccountName3.Text = "AccountName3(50)";
            this.txtAccountName3.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountName3_KeyUp);
            // 
            // txtAccountName4
            // 
            this.txtAccountName4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountName4.Location = new System.Drawing.Point(124, 173);
            this.txtAccountName4.Name = "txtAccountName4";
            this.txtAccountName4.Size = new System.Drawing.Size(147, 26);
            this.txtAccountName4.TabIndex = 17;
            this.txtAccountName4.Text = "AccountName4(50)";
            this.txtAccountName4.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountName4_KeyUp);
            // 
            // txtAccountName5
            // 
            this.txtAccountName5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountName5.Location = new System.Drawing.Point(124, 208);
            this.txtAccountName5.Name = "txtAccountName5";
            this.txtAccountName5.Size = new System.Drawing.Size(147, 26);
            this.txtAccountName5.TabIndex = 21;
            this.txtAccountName5.Text = "AccountName5(50)";
            this.txtAccountName5.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountName5_KeyUp);
            // 
            // txtAccountName6
            // 
            this.txtAccountName6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountName6.Location = new System.Drawing.Point(124, 242);
            this.txtAccountName6.Name = "txtAccountName6";
            this.txtAccountName6.Size = new System.Drawing.Size(147, 26);
            this.txtAccountName6.TabIndex = 25;
            this.txtAccountName6.Text = "AccountName6(50)";
            this.txtAccountName6.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountName6_KeyUp);
            // 
            // txtAccountName7
            // 
            this.txtAccountName7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountName7.Location = new System.Drawing.Point(124, 276);
            this.txtAccountName7.Name = "txtAccountName7";
            this.txtAccountName7.Size = new System.Drawing.Size(147, 26);
            this.txtAccountName7.TabIndex = 29;
            this.txtAccountName7.Text = "AccountName7(50)";
            this.txtAccountName7.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountName7_KeyUp);
            // 
            // txtAccountName8
            // 
            this.txtAccountName8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountName8.Location = new System.Drawing.Point(124, 310);
            this.txtAccountName8.Name = "txtAccountName8";
            this.txtAccountName8.Size = new System.Drawing.Size(147, 26);
            this.txtAccountName8.TabIndex = 33;
            this.txtAccountName8.Text = "AccountName8(50)";
            this.txtAccountName8.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAccountName8_KeyUp);
            // 
            // txtDetail
            // 
            this.txtDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetail.Location = new System.Drawing.Point(276, 35);
            this.txtDetail.MaxLength = 100;
            this.txtDetail.Name = "txtDetail";
            this.txtDetail.Size = new System.Drawing.Size(307, 26);
            this.txtDetail.TabIndex = 2;
            this.txtDetail.Text = "XXXXXXXXXXXXXXXXXXXXXXXXXXX";
            this.txtDetail.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDetail_KeyUp);
            // 
            // labDetail
            // 
            this.labDetail.AutoSize = true;
            this.labDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labDetail.Location = new System.Drawing.Point(458, 12);
            this.labDetail.Name = "labDetail";
            this.labDetail.Size = new System.Drawing.Size(56, 20);
            this.labDetail.TabIndex = 760;
            this.labDetail.Text = "Detail";
            // 
            // txtDetail1
            // 
            this.txtDetail1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetail1.Location = new System.Drawing.Point(276, 69);
            this.txtDetail1.MaxLength = 100;
            this.txtDetail1.Name = "txtDetail1";
            this.txtDetail1.Size = new System.Drawing.Size(307, 26);
            this.txtDetail1.TabIndex = 6;
            this.txtDetail1.Text = "Detail1(50)";
            this.txtDetail1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDetail1_KeyUp);
            // 
            // txtDetail2
            // 
            this.txtDetail2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetail2.Location = new System.Drawing.Point(276, 103);
            this.txtDetail2.MaxLength = 100;
            this.txtDetail2.Name = "txtDetail2";
            this.txtDetail2.Size = new System.Drawing.Size(307, 26);
            this.txtDetail2.TabIndex = 10;
            this.txtDetail2.Text = "Detail2(50)";
            this.txtDetail2.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDetail2_KeyUp);
            // 
            // txtDetail3
            // 
            this.txtDetail3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetail3.Location = new System.Drawing.Point(276, 138);
            this.txtDetail3.MaxLength = 100;
            this.txtDetail3.Name = "txtDetail3";
            this.txtDetail3.Size = new System.Drawing.Size(307, 26);
            this.txtDetail3.TabIndex = 14;
            this.txtDetail3.Text = "Detail3(50)";
            this.txtDetail3.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDetail3_KeyUp);
            // 
            // txtDetail4
            // 
            this.txtDetail4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetail4.Location = new System.Drawing.Point(276, 173);
            this.txtDetail4.MaxLength = 100;
            this.txtDetail4.Name = "txtDetail4";
            this.txtDetail4.Size = new System.Drawing.Size(307, 26);
            this.txtDetail4.TabIndex = 18;
            this.txtDetail4.Text = "Detail4(50)";
            this.txtDetail4.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDetail4_KeyUp);
            // 
            // txtDetail5
            // 
            this.txtDetail5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetail5.Location = new System.Drawing.Point(276, 208);
            this.txtDetail5.MaxLength = 100;
            this.txtDetail5.Name = "txtDetail5";
            this.txtDetail5.Size = new System.Drawing.Size(307, 26);
            this.txtDetail5.TabIndex = 22;
            this.txtDetail5.Text = "Detail5(50)";
            this.txtDetail5.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDetail5_KeyUp);
            // 
            // txtDetail6
            // 
            this.txtDetail6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetail6.Location = new System.Drawing.Point(276, 242);
            this.txtDetail6.MaxLength = 100;
            this.txtDetail6.Name = "txtDetail6";
            this.txtDetail6.Size = new System.Drawing.Size(307, 26);
            this.txtDetail6.TabIndex = 26;
            this.txtDetail6.Text = "Detail6(50)";
            this.txtDetail6.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDetail6_KeyUp);
            // 
            // txtDetail7
            // 
            this.txtDetail7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetail7.Location = new System.Drawing.Point(276, 276);
            this.txtDetail7.MaxLength = 100;
            this.txtDetail7.Name = "txtDetail7";
            this.txtDetail7.Size = new System.Drawing.Size(307, 26);
            this.txtDetail7.TabIndex = 30;
            this.txtDetail7.Text = "Detail7(50)";
            this.txtDetail7.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDetail7_KeyUp);
            // 
            // txtDetail8
            // 
            this.txtDetail8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetail8.Location = new System.Drawing.Point(276, 310);
            this.txtDetail8.MaxLength = 100;
            this.txtDetail8.Name = "txtDetail8";
            this.txtDetail8.Size = new System.Drawing.Size(307, 26);
            this.txtDetail8.TabIndex = 34;
            this.txtDetail8.Text = "Detail8(50)";
            this.txtDetail8.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDetail8_KeyUp);
            // 
            // txtAmount
            // 
            this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.Location = new System.Drawing.Point(588, 35);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(87, 26);
            this.txtAmount.TabIndex = 3;
            this.txtAmount.Text = "Amount(10)";
            this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAmount_KeyUp);
            // 
            // labAmount
            // 
            this.labAmount.AutoSize = true;
            this.labAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labAmount.Location = new System.Drawing.Point(594, 13);
            this.labAmount.Name = "labAmount";
            this.labAmount.Size = new System.Drawing.Size(71, 20);
            this.labAmount.TabIndex = 860;
            this.labAmount.Text = "Amount";
            // 
            // txtAmount1
            // 
            this.txtAmount1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount1.Location = new System.Drawing.Point(588, 69);
            this.txtAmount1.Name = "txtAmount1";
            this.txtAmount1.Size = new System.Drawing.Size(87, 26);
            this.txtAmount1.TabIndex = 7;
            this.txtAmount1.Text = "Amount1(10)";
            this.txtAmount1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAmount1_KeyUp);
            // 
            // txtAmount2
            // 
            this.txtAmount2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount2.Location = new System.Drawing.Point(588, 103);
            this.txtAmount2.Name = "txtAmount2";
            this.txtAmount2.Size = new System.Drawing.Size(87, 26);
            this.txtAmount2.TabIndex = 11;
            this.txtAmount2.Text = "Amount2(10)";
            this.txtAmount2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount2.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAmount2_KeyUp);
            // 
            // txtAmount3
            // 
            this.txtAmount3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount3.Location = new System.Drawing.Point(587, 138);
            this.txtAmount3.Name = "txtAmount3";
            this.txtAmount3.Size = new System.Drawing.Size(87, 26);
            this.txtAmount3.TabIndex = 15;
            this.txtAmount3.Text = "Amount3(10)";
            this.txtAmount3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount3.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAmount3_KeyUp);
            // 
            // txtAmount4
            // 
            this.txtAmount4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount4.Location = new System.Drawing.Point(588, 173);
            this.txtAmount4.Name = "txtAmount4";
            this.txtAmount4.Size = new System.Drawing.Size(87, 26);
            this.txtAmount4.TabIndex = 19;
            this.txtAmount4.Text = "Amount4(10)";
            this.txtAmount4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount4.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAmount4_KeyUp);
            // 
            // txtAmount5
            // 
            this.txtAmount5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount5.Location = new System.Drawing.Point(588, 208);
            this.txtAmount5.Name = "txtAmount5";
            this.txtAmount5.Size = new System.Drawing.Size(87, 26);
            this.txtAmount5.TabIndex = 23;
            this.txtAmount5.Text = "Amount5(10)";
            this.txtAmount5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount5.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAmount5_KeyUp);
            // 
            // txtAmount6
            // 
            this.txtAmount6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount6.Location = new System.Drawing.Point(588, 242);
            this.txtAmount6.Name = "txtAmount6";
            this.txtAmount6.Size = new System.Drawing.Size(87, 26);
            this.txtAmount6.TabIndex = 27;
            this.txtAmount6.Text = "Amount6(10)";
            this.txtAmount6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount6.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAmount6_KeyUp);
            // 
            // txtAmount7
            // 
            this.txtAmount7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount7.Location = new System.Drawing.Point(588, 276);
            this.txtAmount7.Name = "txtAmount7";
            this.txtAmount7.Size = new System.Drawing.Size(87, 26);
            this.txtAmount7.TabIndex = 31;
            this.txtAmount7.Text = "Amount7(10)";
            this.txtAmount7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount7.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAmount7_KeyUp);
            // 
            // txtAmount8
            // 
            this.txtAmount8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount8.Location = new System.Drawing.Point(588, 310);
            this.txtAmount8.Name = "txtAmount8";
            this.txtAmount8.Size = new System.Drawing.Size(87, 26);
            this.txtAmount8.TabIndex = 35;
            this.txtAmount8.Text = "Amount8(10)";
            this.txtAmount8.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount8.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAmount8_KeyUp);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem,
            this.printToolStripMenuItem,
            this.findToolStripMenuItem,
            this.deleteToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1162, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.newToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
            this.newToolStripMenuItem.Text = "New";
            this.newToolStripMenuItem.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.saveAsToolStripMenuItem.Text = "Save As";
            this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.saveAsToolStripMenuItem_Click);
            // 
            // printToolStripMenuItem
            // 
            this.printToolStripMenuItem.Name = "printToolStripMenuItem";
            this.printToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.printToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.printToolStripMenuItem.Text = "Print";
            this.printToolStripMenuItem.Click += new System.EventHandler(this.aLYUSRCARSToolStripMenuItem_Click);
            // 
            // findToolStripMenuItem
            // 
            this.findToolStripMenuItem.Name = "findToolStripMenuItem";
            this.findToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
            this.findToolStripMenuItem.Size = new System.Drawing.Size(42, 20);
            this.findToolStripMenuItem.Text = "Find";
            this.findToolStripMenuItem.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Delete)));
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(52, 20);
            this.deleteToolStripMenuItem.Text = "Delete";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.DG);
            this.groupBox1.Controls.Add(this.txtID);
            this.groupBox1.Location = new System.Drawing.Point(7, 25);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(457, 620);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // DG
            // 
            this.DG.AllowUserToAddRows = false;
            this.DG.AllowUserToDeleteRows = false;
            this.DG.BackgroundColor = System.Drawing.Color.DarkGray;
            this.DG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DG.Location = new System.Drawing.Point(3, 16);
            this.DG.MultiSelect = false;
            this.DG.Name = "DG";
            this.DG.ReadOnly = true;
            this.DG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DG.Size = new System.Drawing.Size(451, 601);
            this.DG.TabIndex = 0;
            this.DG.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellClick);
            this.DG.KeyUp += new System.Windows.Forms.KeyEventHandler(this.DG_KeyUp);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.labAccountNo);
            this.groupBox2.Controls.Add(this.txtTotal);
            this.groupBox2.Controls.Add(this.txtAmount8);
            this.groupBox2.Controls.Add(this.txtAmount7);
            this.groupBox2.Controls.Add(this.txtAmount6);
            this.groupBox2.Controls.Add(this.txtAmount5);
            this.groupBox2.Controls.Add(this.txtAmount4);
            this.groupBox2.Controls.Add(this.txtAmount3);
            this.groupBox2.Controls.Add(this.txtAmount2);
            this.groupBox2.Controls.Add(this.txtAmount1);
            this.groupBox2.Controls.Add(this.labAmount);
            this.groupBox2.Controls.Add(this.txtAmount);
            this.groupBox2.Controls.Add(this.txtDetail8);
            this.groupBox2.Controls.Add(this.txtDetail7);
            this.groupBox2.Controls.Add(this.txtDetail6);
            this.groupBox2.Controls.Add(this.txtDetail5);
            this.groupBox2.Controls.Add(this.txtAccountNo);
            this.groupBox2.Controls.Add(this.txtDetail4);
            this.groupBox2.Controls.Add(this.txtDetail3);
            this.groupBox2.Controls.Add(this.txtAccountNo1);
            this.groupBox2.Controls.Add(this.txtDetail2);
            this.groupBox2.Controls.Add(this.txtAccountNo2);
            this.groupBox2.Controls.Add(this.txtDetail1);
            this.groupBox2.Controls.Add(this.txtAccountNo3);
            this.groupBox2.Controls.Add(this.labDetail);
            this.groupBox2.Controls.Add(this.txtAccountNo4);
            this.groupBox2.Controls.Add(this.txtDetail);
            this.groupBox2.Controls.Add(this.txtAccountNo5);
            this.groupBox2.Controls.Add(this.txtAccountNo6);
            this.groupBox2.Controls.Add(this.txtAccountName8);
            this.groupBox2.Controls.Add(this.txtAccountNo7);
            this.groupBox2.Controls.Add(this.txtAccountName7);
            this.groupBox2.Controls.Add(this.txtAccountNo8);
            this.groupBox2.Controls.Add(this.txtAccountName6);
            this.groupBox2.Controls.Add(this.txtAccountName5);
            this.groupBox2.Controls.Add(this.txtAccountName);
            this.groupBox2.Controls.Add(this.txtAccountName4);
            this.groupBox2.Controls.Add(this.labAccountName);
            this.groupBox2.Controls.Add(this.txtAccountName3);
            this.groupBox2.Controls.Add(this.txtAccountName1);
            this.groupBox2.Controls.Add(this.txtAccountName2);
            this.groupBox2.Location = new System.Drawing.Point(470, 266);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(683, 378);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(513, 347);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 20);
            this.label2.TabIndex = 861;
            this.label2.Text = "TOTAL:";
            // 
            // txtTotal
            // 
            this.txtTotal.Enabled = false;
            this.txtTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotal.Location = new System.Drawing.Point(588, 344);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(87, 26);
            this.txtTotal.TabIndex = 35;
            this.txtTotal.Text = "Total";
            this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTotal.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAmount8_KeyUp);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.cmbBeneficiary);
            this.groupBox3.Controls.Add(this.dtVDate);
            this.groupBox3.Controls.Add(this.labNo);
            this.groupBox3.Controls.Add(this.labChequeNo);
            this.groupBox3.Controls.Add(this.txtChequeNo);
            this.groupBox3.Controls.Add(this.labChequeDrawn);
            this.groupBox3.Controls.Add(this.txtNo);
            this.groupBox3.Controls.Add(this.txtOnAccount1);
            this.groupBox3.Controls.Add(this.txtOnAccount);
            this.groupBox3.Controls.Add(this.txtChequeDrawn);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.labOnAccount);
            this.groupBox3.Controls.Add(this.txtAmountInWords);
            this.groupBox3.Controls.Add(this.labVDate);
            this.groupBox3.Controls.Add(this.labBeneficiary);
            this.groupBox3.Location = new System.Drawing.Point(470, 24);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(683, 240);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            // 
            // cmbBeneficiary
            // 
            this.cmbBeneficiary.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBeneficiary.FormattingEnabled = true;
            this.cmbBeneficiary.Location = new System.Drawing.Point(147, 45);
            this.cmbBeneficiary.Name = "cmbBeneficiary";
            this.cmbBeneficiary.Size = new System.Drawing.Size(525, 28);
            this.cmbBeneficiary.TabIndex = 2;
            this.cmbBeneficiary.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtBeneficiary_KeyUp);
            // 
            // dtVDate
            // 
            this.dtVDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtVDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtVDate.Location = new System.Drawing.Point(561, 13);
            this.dtVDate.Name = "dtVDate";
            this.dtVDate.Size = new System.Drawing.Size(111, 26);
            this.dtVDate.TabIndex = 1;
            // 
            // txtOnAccount1
            // 
            this.txtOnAccount1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOnAccount1.Location = new System.Drawing.Point(147, 143);
            this.txtOnAccount1.MaxLength = 95;
            this.txtOnAccount1.Name = "txtOnAccount1";
            this.txtOnAccount1.Size = new System.Drawing.Size(525, 26);
            this.txtOnAccount1.TabIndex = 4;
            this.txtOnAccount1.Text = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";
            this.txtOnAccount1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtChequeDrawn_KeyUp);
            // 
            // txtOnAccount
            // 
            this.txtOnAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOnAccount.Location = new System.Drawing.Point(147, 111);
            this.txtOnAccount.MaxLength = 100;
            this.txtOnAccount.Name = "txtOnAccount";
            this.txtOnAccount.Size = new System.Drawing.Size(525, 26);
            this.txtOnAccount.TabIndex = 3;
            this.txtOnAccount.Text = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";
            this.txtOnAccount.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtChequeDrawn_KeyUp);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(8, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 20);
            this.label1.TabIndex = 530;
            this.label1.Text = "Amount In Words";
            // 
            // txtAmountInWords
            // 
            this.txtAmountInWords.Enabled = false;
            this.txtAmountInWords.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmountInWords.Location = new System.Drawing.Point(148, 79);
            this.txtAmountInWords.Name = "txtAmountInWords";
            this.txtAmountInWords.ReadOnly = true;
            this.txtAmountInWords.Size = new System.Drawing.Size(524, 26);
            this.txtAmountInWords.TabIndex = 8;
            this.txtAmountInWords.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtOnAccount_KeyUp);
            // 
            // frmPaymentVoucher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1162, 651);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmPaymentVoucher";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payment Voucher AL YUSR CARS";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmPaymentVoucher_FormClosed);
            this.Load += new System.EventHandler(this.frmPaymentVoucher_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		#endregion

		private System.Windows.Forms.TextBox txtID;
		private System.Windows.Forms.TextBox txtNo;
		private System.Windows.Forms.Label labNo;
		private System.Windows.Forms.Label labVDate;
		private System.Windows.Forms.Label labBeneficiary;
		private System.Windows.Forms.Label labOnAccount;
		private System.Windows.Forms.TextBox txtChequeDrawn;
		private System.Windows.Forms.Label labChequeDrawn;
		private System.Windows.Forms.TextBox txtChequeNo;
		private System.Windows.Forms.Label labChequeNo;
		private System.Windows.Forms.TextBox txtAccountNo;
		private System.Windows.Forms.Label labAccountNo;
		private System.Windows.Forms.TextBox txtAccountNo1;
		private System.Windows.Forms.TextBox txtAccountNo2;
		private System.Windows.Forms.TextBox txtAccountNo3;
		private System.Windows.Forms.TextBox txtAccountNo4;
		private System.Windows.Forms.TextBox txtAccountNo5;
		private System.Windows.Forms.TextBox txtAccountNo6;
		private System.Windows.Forms.TextBox txtAccountNo7;
		private System.Windows.Forms.TextBox txtAccountNo8;
		private System.Windows.Forms.TextBox txtAccountName;
		private System.Windows.Forms.Label labAccountName;
		private System.Windows.Forms.TextBox txtAccountName1;
		private System.Windows.Forms.TextBox txtAccountName2;
		private System.Windows.Forms.TextBox txtAccountName3;
		private System.Windows.Forms.TextBox txtAccountName4;
		private System.Windows.Forms.TextBox txtAccountName5;
		private System.Windows.Forms.TextBox txtAccountName6;
		private System.Windows.Forms.TextBox txtAccountName7;
		private System.Windows.Forms.TextBox txtAccountName8;
		private System.Windows.Forms.TextBox txtDetail;
		private System.Windows.Forms.Label labDetail;
		private System.Windows.Forms.TextBox txtDetail1;
		private System.Windows.Forms.TextBox txtDetail2;
		private System.Windows.Forms.TextBox txtDetail3;
		private System.Windows.Forms.TextBox txtDetail4;
		private System.Windows.Forms.TextBox txtDetail5;
		private System.Windows.Forms.TextBox txtDetail6;
		private System.Windows.Forms.TextBox txtDetail7;
		private System.Windows.Forms.TextBox txtDetail8;
		private System.Windows.Forms.TextBox txtAmount;
		private System.Windows.Forms.Label labAmount;
		private System.Windows.Forms.TextBox txtAmount1;
		private System.Windows.Forms.TextBox txtAmount2;
		private System.Windows.Forms.TextBox txtAmount3;
		private System.Windows.Forms.TextBox txtAmount4;
		private System.Windows.Forms.TextBox txtAmount5;
		private System.Windows.Forms.TextBox txtAmount6;
		private System.Windows.Forms.TextBox txtAmount7;
		private System.Windows.Forms.TextBox txtAmount8;
		private System.Windows.Forms.MenuStrip menuStrip1;
		private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem findToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.DataGridView DG;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.GroupBox groupBox3;
		private System.Windows.Forms.DateTimePicker dtVDate;
		private System.Windows.Forms.ToolStripMenuItem printToolStripMenuItem;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtAmountInWords;
		private System.Windows.Forms.ComboBox cmbBeneficiary;
		private System.Windows.Forms.TextBox txtTotal;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtOnAccount;
		private System.Windows.Forms.TextBox txtOnAccount1;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
    }
}