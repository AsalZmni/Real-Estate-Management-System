namespace AmlakKoosar
{
    partial class Clients_Form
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label1 = new System.Windows.Forms.Label();
            this.Gb_SerUser = new System.Windows.Forms.GroupBox();
            this.ShowAll = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.SerchClear_Click = new System.Windows.Forms.Button();
            this.btn_NewClient = new System.Windows.Forms.Button();
            this.IDcheck_ser = new System.Windows.Forms.CheckBox();
            this.Serchbtn = new System.Windows.Forms.Button();
            this.Serch_textb = new System.Windows.Forms.TextBox();
            this.Codecheck_ser = new System.Windows.Forms.CheckBox();
            this.Numbercheck_ser = new System.Windows.Forms.CheckBox();
            this.Namecheck_ser = new System.Windows.Forms.CheckBox();
            this.GropBox_Client = new System.Windows.Forms.GroupBox();
            this.comClientTy = new System.Windows.Forms.ComboBox();
            this.dtp_brth = new System.Windows.Forms.DateTimePicker();
            this.txtDisc = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtAddres = new System.Windows.Forms.TextBox();
            this.txtLname = new System.Windows.Forms.TextBox();
            this.txtPhone2 = new System.Windows.Forms.TextBox();
            this.txtNatioCo = new System.Windows.Forms.TextBox();
            this.txtFname = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDEl = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btn_Print = new System.Windows.Forms.Button();
            this.btnUPD = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.btnCLEAR = new System.Windows.Forms.Button();
            this.CustomerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FirstName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LastName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NationalCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MobilePhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HomePhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BirthDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Address = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreatedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.Gb_SerUser.SuspendLayout();
            this.GropBox_Client.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowDrop = true;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("B Nazanin", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CustomerID,
            this.FirstName,
            this.LastName,
            this.NationalCode,
            this.MobilePhone,
            this.HomePhone,
            this.CustomerType,
            this.Email,
            this.BirthDate,
            this.Address,
            this.Description,
            this.CreatedDate});
            this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("B Nazanin", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.GridColor = System.Drawing.SystemColors.ButtonFace;
            this.dataGridView1.Location = new System.Drawing.Point(14, 136);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Size = new System.Drawing.Size(1129, 285);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1079, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(27, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "نام:";
            // 
            // Gb_SerUser
            // 
            this.Gb_SerUser.Controls.Add(this.ShowAll);
            this.Gb_SerUser.Controls.Add(this.button9);
            this.Gb_SerUser.Controls.Add(this.SerchClear_Click);
            this.Gb_SerUser.Controls.Add(this.btn_NewClient);
            this.Gb_SerUser.Controls.Add(this.IDcheck_ser);
            this.Gb_SerUser.Controls.Add(this.Serchbtn);
            this.Gb_SerUser.Controls.Add(this.Serch_textb);
            this.Gb_SerUser.Controls.Add(this.Codecheck_ser);
            this.Gb_SerUser.Controls.Add(this.Numbercheck_ser);
            this.Gb_SerUser.Controls.Add(this.Namecheck_ser);
            this.Gb_SerUser.Location = new System.Drawing.Point(14, 27);
            this.Gb_SerUser.Name = "Gb_SerUser";
            this.Gb_SerUser.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Gb_SerUser.Size = new System.Drawing.Size(1129, 100);
            this.Gb_SerUser.TabIndex = 3;
            this.Gb_SerUser.TabStop = false;
            this.Gb_SerUser.Text = "جست و جو بر اساس:";
            // 
            // ShowAll
            // 
            this.ShowAll.Location = new System.Drawing.Point(4, 32);
            this.ShowAll.Name = "ShowAll";
            this.ShowAll.Size = new System.Drawing.Size(75, 35);
            this.ShowAll.TabIndex = 21;
            this.ShowAll.Text = "نمایش همه";
            this.ShowAll.UseVisualStyleBackColor = true;
            this.ShowAll.Click += new System.EventHandler(this.ShowAll_Click);
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(87, 32);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(83, 35);
            this.button9.TabIndex = 20;
            this.button9.Text = "ویرایش";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // SerchClear_Click
            // 
            this.SerchClear_Click.Location = new System.Drawing.Point(280, 32);
            this.SerchClear_Click.Name = "SerchClear_Click";
            this.SerchClear_Click.Size = new System.Drawing.Size(83, 35);
            this.SerchClear_Click.TabIndex = 19;
            this.SerchClear_Click.Text = "پاک کردن";
            this.SerchClear_Click.UseVisualStyleBackColor = true;
            this.SerchClear_Click.Click += new System.EventHandler(this.SerchClear_Click_Click);
            // 
            // btn_NewClient
            // 
            this.btn_NewClient.Location = new System.Drawing.Point(182, 32);
            this.btn_NewClient.Name = "btn_NewClient";
            this.btn_NewClient.Size = new System.Drawing.Size(92, 35);
            this.btn_NewClient.TabIndex = 18;
            this.btn_NewClient.Text = "افزودن /حذف";
            this.btn_NewClient.UseVisualStyleBackColor = true;
            this.btn_NewClient.Click += new System.EventHandler(this.btn_NewClient_Click_1);
            // 
            // IDcheck_ser
            // 
            this.IDcheck_ser.AutoSize = true;
            this.IDcheck_ser.Location = new System.Drawing.Point(749, 39);
            this.IDcheck_ser.Name = "IDcheck_ser";
            this.IDcheck_ser.Size = new System.Drawing.Size(58, 28);
            this.IDcheck_ser.TabIndex = 0;
            this.IDcheck_ser.Text = "ایمیل";
            this.IDcheck_ser.UseVisualStyleBackColor = true;
            // 
            // Serchbtn
            // 
            this.Serchbtn.Location = new System.Drawing.Point(369, 32);
            this.Serchbtn.Name = "Serchbtn";
            this.Serchbtn.Size = new System.Drawing.Size(83, 35);
            this.Serchbtn.TabIndex = 17;
            this.Serchbtn.Text = "جستجو";
            this.Serchbtn.UseVisualStyleBackColor = true;
            this.Serchbtn.Click += new System.EventHandler(this.Serchbtn_Click);
            // 
            // Serch_textb
            // 
            this.Serch_textb.Location = new System.Drawing.Point(497, 32);
            this.Serch_textb.Multiline = true;
            this.Serch_textb.Name = "Serch_textb";
            this.Serch_textb.Size = new System.Drawing.Size(246, 35);
            this.Serch_textb.TabIndex = 9;
            this.Serch_textb.Text = "مشخصات مورد نظر را وارد کنید";
            this.Serch_textb.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Codecheck_ser
            // 
            this.Codecheck_ser.AutoSize = true;
            this.Codecheck_ser.Location = new System.Drawing.Point(813, 39);
            this.Codecheck_ser.Name = "Codecheck_ser";
            this.Codecheck_ser.Size = new System.Drawing.Size(66, 28);
            this.Codecheck_ser.TabIndex = 3;
            this.Codecheck_ser.Text = "کد ملی";
            this.Codecheck_ser.UseVisualStyleBackColor = true;
            // 
            // Numbercheck_ser
            // 
            this.Numbercheck_ser.AutoSize = true;
            this.Numbercheck_ser.Location = new System.Drawing.Point(885, 39);
            this.Numbercheck_ser.Name = "Numbercheck_ser";
            this.Numbercheck_ser.Size = new System.Drawing.Size(89, 28);
            this.Numbercheck_ser.TabIndex = 2;
            this.Numbercheck_ser.Text = "شماره تلفن";
            this.Numbercheck_ser.UseVisualStyleBackColor = true;
            // 
            // Namecheck_ser
            // 
            this.Namecheck_ser.AutoSize = true;
            this.Namecheck_ser.Location = new System.Drawing.Point(980, 39);
            this.Namecheck_ser.Name = "Namecheck_ser";
            this.Namecheck_ser.Size = new System.Drawing.Size(120, 28);
            this.Namecheck_ser.TabIndex = 1;
            this.Namecheck_ser.Text = "نام و نام خانوادگی";
            this.Namecheck_ser.UseVisualStyleBackColor = true;
            // 
            // GropBox_Client
            // 
            this.GropBox_Client.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.GropBox_Client.Controls.Add(this.comClientTy);
            this.GropBox_Client.Controls.Add(this.dtp_brth);
            this.GropBox_Client.Controls.Add(this.txtDisc);
            this.GropBox_Client.Controls.Add(this.txtEmail);
            this.GropBox_Client.Controls.Add(this.txtPhone);
            this.GropBox_Client.Controls.Add(this.txtAddres);
            this.GropBox_Client.Controls.Add(this.txtLname);
            this.GropBox_Client.Controls.Add(this.txtPhone2);
            this.GropBox_Client.Controls.Add(this.txtNatioCo);
            this.GropBox_Client.Controls.Add(this.txtFname);
            this.GropBox_Client.Controls.Add(this.label10);
            this.GropBox_Client.Controls.Add(this.label9);
            this.GropBox_Client.Controls.Add(this.label8);
            this.GropBox_Client.Controls.Add(this.label7);
            this.GropBox_Client.Controls.Add(this.label6);
            this.GropBox_Client.Controls.Add(this.label5);
            this.GropBox_Client.Controls.Add(this.label4);
            this.GropBox_Client.Controls.Add(this.label3);
            this.GropBox_Client.Controls.Add(this.label2);
            this.GropBox_Client.Controls.Add(this.label1);
            this.GropBox_Client.Location = new System.Drawing.Point(12, 430);
            this.GropBox_Client.Name = "GropBox_Client";
            this.GropBox_Client.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.GropBox_Client.Size = new System.Drawing.Size(1131, 179);
            this.GropBox_Client.TabIndex = 5;
            this.GropBox_Client.TabStop = false;
            this.GropBox_Client.Text = "اطلاعات مشتری";
            this.GropBox_Client.Visible = false;
            // 
            // comClientTy
            // 
            this.comClientTy.FormattingEnabled = true;
            this.comClientTy.Location = new System.Drawing.Point(636, 131);
            this.comClientTy.Name = "comClientTy";
            this.comClientTy.Size = new System.Drawing.Size(146, 32);
            this.comClientTy.TabIndex = 19;
            // 
            // dtp_brth
            // 
            this.dtp_brth.Font = new System.Drawing.Font("B Nazanin", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.dtp_brth.Location = new System.Drawing.Point(316, 131);
            this.dtp_brth.Name = "dtp_brth";
            this.dtp_brth.Size = new System.Drawing.Size(232, 27);
            this.dtp_brth.TabIndex = 6;
            // 
            // txtDisc
            // 
            this.txtDisc.Location = new System.Drawing.Point(6, 81);
            this.txtDisc.Multiline = true;
            this.txtDisc.Name = "txtDisc";
            this.txtDisc.Size = new System.Drawing.Size(288, 77);
            this.txtDisc.TabIndex = 18;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(316, 81);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(263, 31);
            this.txtEmail.TabIndex = 17;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(636, 38);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(146, 31);
            this.txtPhone.TabIndex = 16;
            // 
            // txtAddres
            // 
            this.txtAddres.Location = new System.Drawing.Point(316, 38);
            this.txtAddres.Name = "txtAddres";
            this.txtAddres.Size = new System.Drawing.Size(263, 31);
            this.txtAddres.TabIndex = 15;
            // 
            // txtLname
            // 
            this.txtLname.Location = new System.Drawing.Point(876, 81);
            this.txtLname.Name = "txtLname";
            this.txtLname.Size = new System.Drawing.Size(146, 31);
            this.txtLname.TabIndex = 14;
            // 
            // txtPhone2
            // 
            this.txtPhone2.Location = new System.Drawing.Point(636, 84);
            this.txtPhone2.Name = "txtPhone2";
            this.txtPhone2.Size = new System.Drawing.Size(146, 31);
            this.txtPhone2.TabIndex = 13;
            // 
            // txtNatioCo
            // 
            this.txtNatioCo.Location = new System.Drawing.Point(876, 124);
            this.txtNatioCo.Name = "txtNatioCo";
            this.txtNatioCo.Size = new System.Drawing.Size(146, 31);
            this.txtNatioCo.TabIndex = 12;
            // 
            // txtFname
            // 
            this.txtFname.Location = new System.Drawing.Point(876, 38);
            this.txtFname.Name = "txtFname";
            this.txtFname.Size = new System.Drawing.Size(147, 31);
            this.txtFname.TabIndex = 11;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(228, 38);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(62, 24);
            this.label10.TabIndex = 10;
            this.label10.Text = "توضیحات:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(786, 127);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(73, 24);
            this.label9.TabIndex = 9;
            this.label9.Text = "نوع مشتری:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(585, 41);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(45, 24);
            this.label8.TabIndex = 8;
            this.label8.Text = "آدرس:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(585, 91);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(42, 24);
            this.label7.TabIndex = 7;
            this.label7.Text = "ایمیل:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(788, 41);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 24);
            this.label6.TabIndex = 6;
            this.label6.Text = "تلفن همراه:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(795, 84);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 24);
            this.label5.TabIndex = 5;
            this.label5.Text = "تلفن ثابت:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(561, 131);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 24);
            this.label4.TabIndex = 4;
            this.label4.Text = "تاریخ تولد:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1059, 131);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 24);
            this.label3.TabIndex = 3;
            this.label3.Text = "کدملی:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1028, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "نام خانوادگی:";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnDEl);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.btn_Print);
            this.panel1.Controls.Add(this.btnUPD);
            this.panel1.Controls.Add(this.button4);
            this.panel1.Controls.Add(this.btnCLEAR);
            this.panel1.Location = new System.Drawing.Point(14, 615);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1129, 46);
            this.panel1.TabIndex = 18;
            this.panel1.Visible = false;
            // 
            // btnDEl
            // 
            this.btnDEl.Location = new System.Drawing.Point(477, 3);
            this.btnDEl.Name = "btnDEl";
            this.btnDEl.Size = new System.Drawing.Size(83, 35);
            this.btnDEl.TabIndex = 6;
            this.btnDEl.Text = "حذف";
            this.btnDEl.UseVisualStyleBackColor = true;
            this.btnDEl.Click += new System.EventHandler(this.btnDEl_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(379, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(83, 35);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "ذخیره";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btn_Print
            // 
            this.btn_Print.Location = new System.Drawing.Point(771, 3);
            this.btn_Print.Name = "btn_Print";
            this.btn_Print.Size = new System.Drawing.Size(83, 35);
            this.btn_Print.TabIndex = 16;
            this.btn_Print.Text = "پرینت";
            this.btn_Print.UseVisualStyleBackColor = true;
            this.btn_Print.Click += new System.EventHandler(this.btn_Print_Click);
            // 
            // btnUPD
            // 
            this.btnUPD.Location = new System.Drawing.Point(281, 3);
            this.btnUPD.Name = "btnUPD";
            this.btnUPD.Size = new System.Drawing.Size(83, 35);
            this.btnUPD.TabIndex = 13;
            this.btnUPD.Text = "آپدیت";
            this.btnUPD.UseVisualStyleBackColor = true;
            this.btnUPD.Click += new System.EventHandler(this.btnUPD_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(673, 3);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(83, 35);
            this.button4.TabIndex = 15;
            this.button4.Text = "انصراف";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnCLEAR
            // 
            this.btnCLEAR.Location = new System.Drawing.Point(575, 3);
            this.btnCLEAR.Name = "btnCLEAR";
            this.btnCLEAR.Size = new System.Drawing.Size(83, 35);
            this.btnCLEAR.TabIndex = 14;
            this.btnCLEAR.Text = "پاک کردن";
            this.btnCLEAR.UseVisualStyleBackColor = true;
            this.btnCLEAR.Click += new System.EventHandler(this.btnCLEAR_Click);
            // 
            // CustomerID
            // 
            this.CustomerID.DataPropertyName = "CustomerID";
            this.CustomerID.HeaderText = "ID";
            this.CustomerID.Name = "CustomerID";
            this.CustomerID.Visible = false;
            // 
            // FirstName
            // 
            this.FirstName.DataPropertyName = "FirstName";
            this.FirstName.HeaderText = "نام";
            this.FirstName.Name = "FirstName";
            // 
            // LastName
            // 
            this.LastName.DataPropertyName = "LastName";
            this.LastName.HeaderText = "نام خانوادگی";
            this.LastName.Name = "LastName";
            // 
            // NationalCode
            // 
            this.NationalCode.DataPropertyName = "NationalCode";
            this.NationalCode.HeaderText = "کدملی";
            this.NationalCode.Name = "NationalCode";
            // 
            // MobilePhone
            // 
            this.MobilePhone.DataPropertyName = "MobilePhone";
            this.MobilePhone.HeaderText = "تلفن همراه";
            this.MobilePhone.Name = "MobilePhone";
            // 
            // HomePhone
            // 
            this.HomePhone.DataPropertyName = "HomePhone";
            this.HomePhone.HeaderText = "تلفن ثابت";
            this.HomePhone.Name = "HomePhone";
            // 
            // CustomerType
            // 
            this.CustomerType.DataPropertyName = "CustomerType";
            this.CustomerType.HeaderText = "نقش مشتری";
            this.CustomerType.Name = "CustomerType";
            // 
            // Email
            // 
            this.Email.DataPropertyName = "Email";
            this.Email.HeaderText = "ایمیل";
            this.Email.Name = "Email";
            this.Email.Width = 200;
            // 
            // BirthDate
            // 
            this.BirthDate.DataPropertyName = "BirthDate";
            this.BirthDate.HeaderText = "تاریخ تولد";
            this.BirthDate.Name = "BirthDate";
            // 
            // Address
            // 
            this.Address.DataPropertyName = "Address";
            this.Address.HeaderText = "آدرس";
            this.Address.Name = "Address";
            this.Address.Width = 350;
            // 
            // Description
            // 
            this.Description.DataPropertyName = "Description";
            this.Description.HeaderText = "توضیحات";
            this.Description.Name = "Description";
            this.Description.Width = 350;
            // 
            // CreatedDate
            // 
            this.CreatedDate.DataPropertyName = "CreatedDate";
            this.CreatedDate.HeaderText = "تاریخ ثبت ";
            this.CreatedDate.Name = "CreatedDate";
            // 
            // Clients_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1157, 662);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.GropBox_Client);
            this.Controls.Add(this.Gb_SerUser);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("B Nazanin", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.Name = "Clients_Form";
            this.Text = "فرم مدیریت مشتریان";
            this.Load += new System.EventHandler(this.Clients_Form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.Gb_SerUser.ResumeLayout(false);
            this.Gb_SerUser.PerformLayout();
            this.GropBox_Client.ResumeLayout(false);
            this.GropBox_Client.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox Gb_SerUser;
        private System.Windows.Forms.CheckBox Codecheck_ser;
        private System.Windows.Forms.CheckBox Numbercheck_ser;
        private System.Windows.Forms.CheckBox Namecheck_ser;
        private System.Windows.Forms.CheckBox IDcheck_ser;
        private System.Windows.Forms.GroupBox GropBox_Client;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDisc;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtAddres;
        private System.Windows.Forms.TextBox txtLname;
        private System.Windows.Forms.TextBox txtPhone2;
        private System.Windows.Forms.TextBox txtNatioCo;
        private System.Windows.Forms.TextBox txtFname;
        private System.Windows.Forms.ComboBox comClientTy;
        private System.Windows.Forms.DateTimePicker dtp_brth;
        private System.Windows.Forms.TextBox Serch_textb;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button SerchClear_Click;
        private System.Windows.Forms.Button btn_NewClient;
        private System.Windows.Forms.Button Serchbtn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnDEl;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btn_Print;
        private System.Windows.Forms.Button btnUPD;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnCLEAR;
        private System.Windows.Forms.Button ShowAll;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn FirstName;
        private System.Windows.Forms.DataGridViewTextBoxColumn LastName;
        private System.Windows.Forms.DataGridViewTextBoxColumn NationalCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn MobilePhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn HomePhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerType;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn BirthDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Address;
        private System.Windows.Forms.DataGridViewTextBoxColumn Description;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreatedDate;
    }
}