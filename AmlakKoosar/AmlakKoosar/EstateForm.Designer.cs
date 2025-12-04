namespace AmlakKoosar
{
    partial class EstateForm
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
            this.Gb_SerEs = new System.Windows.Forms.GroupBox();
            this.ShowAll = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.SerchClear_Click = new System.Windows.Forms.Button();
            this.btn_NewClient = new System.Windows.Forms.Button();
            this.Serchbtn = new System.Windows.Forms.Button();
            this.Serch_textb = new System.Windows.Forms.TextBox();
            this.Codecheck_ser = new System.Windows.Forms.CheckBox();
            this.Numbercheck_ser = new System.Windows.Forms.CheckBox();
            this.Namecheck_ser = new System.Windows.Forms.CheckBox();
            this.IDcheck_ser = new System.Windows.Forms.CheckBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.PropertyID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PropertyType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PostalCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerNationalCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PropertyStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Area = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BuiltArea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConstructionYear = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RoomCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FullAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RegistrationDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDEL = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btn_Print = new System.Windows.Forms.Button();
            this.btnUPD = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.btnCLEAR = new System.Windows.Forms.Button();
            this.GropBox_Es = new System.Windows.Forms.GroupBox();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.txtMetr = new System.Windows.Forms.TextBox();
            this.txtZir = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.comStatus = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.comType = new System.Windows.Forms.ComboBox();
            this.txtDiscr = new System.Windows.Forms.TextBox();
            this.txtOwNatio = new System.Windows.Forms.TextBox();
            this.txtAddres = new System.Windows.Forms.TextBox();
            this.txtRoom = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtpostCo = new System.Windows.Forms.TextBox();
            this.txtOwNa = new System.Windows.Forms.TextBox();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Gb_SerEs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.GropBox_Es.SuspendLayout();
            this.SuspendLayout();
            // 
            // Gb_SerEs
            // 
            this.Gb_SerEs.Controls.Add(this.ShowAll);
            this.Gb_SerEs.Controls.Add(this.button9);
            this.Gb_SerEs.Controls.Add(this.SerchClear_Click);
            this.Gb_SerEs.Controls.Add(this.btn_NewClient);
            this.Gb_SerEs.Controls.Add(this.Serchbtn);
            this.Gb_SerEs.Controls.Add(this.Serch_textb);
            this.Gb_SerEs.Controls.Add(this.Codecheck_ser);
            this.Gb_SerEs.Controls.Add(this.Numbercheck_ser);
            this.Gb_SerEs.Controls.Add(this.Namecheck_ser);
            this.Gb_SerEs.Controls.Add(this.IDcheck_ser);
            this.Gb_SerEs.Location = new System.Drawing.Point(16, 21);
            this.Gb_SerEs.Name = "Gb_SerEs";
            this.Gb_SerEs.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Gb_SerEs.Size = new System.Drawing.Size(1129, 100);
            this.Gb_SerEs.TabIndex = 4;
            this.Gb_SerEs.TabStop = false;
            this.Gb_SerEs.Text = "جست و جو بر اساس:";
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
            this.btn_NewClient.Click += new System.EventHandler(this.btn_NewClient_Click);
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
            this.Serch_textb.Location = new System.Drawing.Point(496, 32);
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
            this.Codecheck_ser.Location = new System.Drawing.Point(932, 39);
            this.Codecheck_ser.Name = "Codecheck_ser";
            this.Codecheck_ser.Size = new System.Drawing.Size(87, 28);
            this.Codecheck_ser.TabIndex = 3;
            this.Codecheck_ser.Text = "سال ساخت";
            this.Codecheck_ser.UseVisualStyleBackColor = true;
            // 
            // Numbercheck_ser
            // 
            this.Numbercheck_ser.AutoSize = true;
            this.Numbercheck_ser.Location = new System.Drawing.Point(868, 39);
            this.Numbercheck_ser.Name = "Numbercheck_ser";
            this.Numbercheck_ser.Size = new System.Drawing.Size(55, 28);
            this.Numbercheck_ser.TabIndex = 2;
            this.Numbercheck_ser.Text = "متراژ";
            this.Numbercheck_ser.UseVisualStyleBackColor = true;
            // 
            // Namecheck_ser
            // 
            this.Namecheck_ser.AutoSize = true;
            this.Namecheck_ser.Location = new System.Drawing.Point(1014, 39);
            this.Namecheck_ser.Name = "Namecheck_ser";
            this.Namecheck_ser.Size = new System.Drawing.Size(88, 28);
            this.Namecheck_ser.TabIndex = 1;
            this.Namecheck_ser.Text = "عنوان ملک";
            this.Namecheck_ser.UseVisualStyleBackColor = true;
            // 
            // IDcheck_ser
            // 
            this.IDcheck_ser.AutoSize = true;
            this.IDcheck_ser.Location = new System.Drawing.Point(782, 39);
            this.IDcheck_ser.Name = "IDcheck_ser";
            this.IDcheck_ser.Size = new System.Drawing.Size(80, 28);
            this.IDcheck_ser.TabIndex = 0;
            this.IDcheck_ser.Text = "تعداد اتاق";
            this.IDcheck_ser.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.PropertyID,
            this.Title,
            this.PropertyType,
            this.PostalCode,
            this.OwnerName,
            this.OwnerNationalCode,
            this.PropertyStatus,
            this.Area,
            this.BuiltArea,
            this.ConstructionYear,
            this.RoomCount,
            this.FullAddress,
            this.Description,
            this.RegistrationDate});
            this.dataGridView1.Location = new System.Drawing.Point(16, 127);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dataGridView1.Size = new System.Drawing.Size(1129, 291);
            this.dataGridView1.TabIndex = 5;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // PropertyID
            // 
            this.PropertyID.DataPropertyName = "PropertyID";
            this.PropertyID.HeaderText = "id";
            this.PropertyID.Name = "PropertyID";
            this.PropertyID.Visible = false;
            // 
            // Title
            // 
            this.Title.DataPropertyName = "Title";
            this.Title.HeaderText = "عنوان ملک";
            this.Title.Name = "Title";
            // 
            // PropertyType
            // 
            this.PropertyType.DataPropertyName = "PropertyType";
            this.PropertyType.HeaderText = "نوع ملک";
            this.PropertyType.Name = "PropertyType";
            // 
            // PostalCode
            // 
            this.PostalCode.DataPropertyName = "PostalCode";
            this.PostalCode.HeaderText = "کدپستی";
            this.PostalCode.Name = "PostalCode";
            // 
            // OwnerName
            // 
            this.OwnerName.DataPropertyName = "OwnerName";
            this.OwnerName.HeaderText = "نام مالک";
            this.OwnerName.Name = "OwnerName";
            // 
            // OwnerNationalCode
            // 
            this.OwnerNationalCode.DataPropertyName = "OwnerNationalCode";
            this.OwnerNationalCode.HeaderText = "کدملی مالک";
            this.OwnerNationalCode.Name = "OwnerNationalCode";
            // 
            // PropertyStatus
            // 
            this.PropertyStatus.DataPropertyName = "PropertyStatus";
            this.PropertyStatus.HeaderText = "وضعیت ملک";
            this.PropertyStatus.Name = "PropertyStatus";
            // 
            // Area
            // 
            this.Area.DataPropertyName = "Area";
            this.Area.HeaderText = "متراژ";
            this.Area.Name = "Area";
            // 
            // BuiltArea
            // 
            this.BuiltArea.DataPropertyName = "BuiltArea";
            this.BuiltArea.HeaderText = "زیربنا";
            this.BuiltArea.Name = "BuiltArea";
            // 
            // ConstructionYear
            // 
            this.ConstructionYear.DataPropertyName = "ConstructionYear";
            this.ConstructionYear.HeaderText = "سال ساخت";
            this.ConstructionYear.Name = "ConstructionYear";
            // 
            // RoomCount
            // 
            this.RoomCount.DataPropertyName = "RoomCount";
            this.RoomCount.HeaderText = "تعداد اتاق";
            this.RoomCount.Name = "RoomCount";
            // 
            // FullAddress
            // 
            this.FullAddress.DataPropertyName = "FullAddress";
            this.FullAddress.HeaderText = "آدرس";
            this.FullAddress.Name = "FullAddress";
            // 
            // Description
            // 
            this.Description.DataPropertyName = "Description";
            this.Description.HeaderText = "توضیحات";
            this.Description.Name = "Description";
            // 
            // RegistrationDate
            // 
            this.RegistrationDate.DataPropertyName = "RegistrationDate";
            this.RegistrationDate.HeaderText = "تاریخ ثبت";
            this.RegistrationDate.Name = "RegistrationDate";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnDEL);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.btn_Print);
            this.panel1.Controls.Add(this.btnUPD);
            this.panel1.Controls.Add(this.button4);
            this.panel1.Controls.Add(this.btnCLEAR);
            this.panel1.Location = new System.Drawing.Point(16, 609);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1129, 41);
            this.panel1.TabIndex = 19;
            this.panel1.Visible = false;
            // 
            // btnDEL
            // 
            this.btnDEL.Location = new System.Drawing.Point(477, 3);
            this.btnDEL.Name = "btnDEL";
            this.btnDEL.Size = new System.Drawing.Size(83, 35);
            this.btnDEL.TabIndex = 6;
            this.btnDEL.Text = "حذف";
            this.btnDEL.UseVisualStyleBackColor = true;
            this.btnDEL.Click += new System.EventHandler(this.btnDEL_Click);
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
            // GropBox_Es
            // 
            this.GropBox_Es.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.GropBox_Es.Controls.Add(this.txtYear);
            this.GropBox_Es.Controls.Add(this.txtMetr);
            this.GropBox_Es.Controls.Add(this.txtZir);
            this.GropBox_Es.Controls.Add(this.label12);
            this.GropBox_Es.Controls.Add(this.comStatus);
            this.GropBox_Es.Controls.Add(this.label11);
            this.GropBox_Es.Controls.Add(this.comType);
            this.GropBox_Es.Controls.Add(this.txtDiscr);
            this.GropBox_Es.Controls.Add(this.txtOwNatio);
            this.GropBox_Es.Controls.Add(this.txtAddres);
            this.GropBox_Es.Controls.Add(this.txtRoom);
            this.GropBox_Es.Controls.Add(this.label10);
            this.GropBox_Es.Controls.Add(this.txtpostCo);
            this.GropBox_Es.Controls.Add(this.txtOwNa);
            this.GropBox_Es.Controls.Add(this.txtTitle);
            this.GropBox_Es.Controls.Add(this.label9);
            this.GropBox_Es.Controls.Add(this.label8);
            this.GropBox_Es.Controls.Add(this.label7);
            this.GropBox_Es.Controls.Add(this.label6);
            this.GropBox_Es.Controls.Add(this.label5);
            this.GropBox_Es.Controls.Add(this.label4);
            this.GropBox_Es.Controls.Add(this.label3);
            this.GropBox_Es.Controls.Add(this.label2);
            this.GropBox_Es.Controls.Add(this.label1);
            this.GropBox_Es.Location = new System.Drawing.Point(16, 424);
            this.GropBox_Es.Name = "GropBox_Es";
            this.GropBox_Es.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.GropBox_Es.Size = new System.Drawing.Size(1131, 179);
            this.GropBox_Es.TabIndex = 20;
            this.GropBox_Es.TabStop = false;
            this.GropBox_Es.Text = "اطلاعات ملک";
            this.GropBox_Es.Visible = false;
            // 
            // txtYear
            // 
            this.txtYear.Location = new System.Drawing.Point(588, 127);
            this.txtYear.Multiline = true;
            this.txtYear.Name = "txtYear";
            this.txtYear.Size = new System.Drawing.Size(99, 31);
            this.txtYear.TabIndex = 24;
            // 
            // txtMetr
            // 
            this.txtMetr.Location = new System.Drawing.Point(939, 127);
            this.txtMetr.Multiline = true;
            this.txtMetr.Name = "txtMetr";
            this.txtMetr.Size = new System.Drawing.Size(99, 31);
            this.txtMetr.TabIndex = 23;
            // 
            // txtZir
            // 
            this.txtZir.Location = new System.Drawing.Point(770, 127);
            this.txtZir.Multiline = true;
            this.txtZir.Name = "txtZir";
            this.txtZir.Size = new System.Drawing.Size(99, 31);
            this.txtZir.TabIndex = 22;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(553, 41);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(77, 24);
            this.label12.TabIndex = 21;
            this.label12.Text = "کدملی مالک:";
            // 
            // comStatus
            // 
            this.comStatus.FormattingEnabled = true;
            this.comStatus.Location = new System.Drawing.Point(402, 86);
            this.comStatus.Name = "comStatus";
            this.comStatus.Size = new System.Drawing.Size(146, 32);
            this.comStatus.TabIndex = 21;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(788, 86);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(57, 24);
            this.label11.TabIndex = 20;
            this.label11.Text = "نام مالک:";
            // 
            // comType
            // 
            this.comType.FormattingEnabled = true;
            this.comType.Location = new System.Drawing.Point(876, 78);
            this.comType.Name = "comType";
            this.comType.Size = new System.Drawing.Size(146, 32);
            this.comType.TabIndex = 19;
            // 
            // txtDiscr
            // 
            this.txtDiscr.Location = new System.Drawing.Point(6, 97);
            this.txtDiscr.Multiline = true;
            this.txtDiscr.Name = "txtDiscr";
            this.txtDiscr.Size = new System.Drawing.Size(288, 61);
            this.txtDiscr.TabIndex = 18;
            this.txtDiscr.Text = "امکانات ملک رو اینجا ذکر کنید";
            // 
            // txtOwNatio
            // 
            this.txtOwNatio.Location = new System.Drawing.Point(401, 38);
            this.txtOwNatio.Name = "txtOwNatio";
            this.txtOwNatio.Size = new System.Drawing.Size(146, 31);
            this.txtOwNatio.TabIndex = 16;
            // 
            // txtAddres
            // 
            this.txtAddres.Location = new System.Drawing.Point(6, 30);
            this.txtAddres.Multiline = true;
            this.txtAddres.Name = "txtAddres";
            this.txtAddres.Size = new System.Drawing.Size(288, 61);
            this.txtAddres.TabIndex = 15;
            // 
            // txtRoom
            // 
            this.txtRoom.Location = new System.Drawing.Point(404, 127);
            this.txtRoom.Multiline = true;
            this.txtRoom.Name = "txtRoom";
            this.txtRoom.Size = new System.Drawing.Size(99, 31);
            this.txtRoom.TabIndex = 13;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(302, 100);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(62, 24);
            this.label10.TabIndex = 10;
            this.label10.Text = "توضیحات:";
            // 
            // txtpostCo
            // 
            this.txtpostCo.Location = new System.Drawing.Point(636, 38);
            this.txtpostCo.Name = "txtpostCo";
            this.txtpostCo.Size = new System.Drawing.Size(146, 31);
            this.txtpostCo.TabIndex = 14;
            // 
            // txtOwNa
            // 
            this.txtOwNa.Location = new System.Drawing.Point(636, 86);
            this.txtOwNa.Name = "txtOwNa";
            this.txtOwNa.Size = new System.Drawing.Size(146, 31);
            this.txtOwNa.TabIndex = 12;
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(876, 38);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(147, 31);
            this.txtTitle.TabIndex = 11;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(1046, 81);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(60, 24);
            this.label9.TabIndex = 9;
            this.label9.Text = "نوع ملک:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(319, 30);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(45, 24);
            this.label8.TabIndex = 8;
            this.label8.Text = "آدرس:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(693, 130);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 24);
            this.label7.TabIndex = 7;
            this.label7.Text = "سال ساخت:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1053, 130);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(39, 24);
            this.label6.TabIndex = 6;
            this.label6.Text = "متراژ:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(575, 89);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 24);
            this.label5.TabIndex = 5;
            this.label5.Text = "وضعیت:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(509, 130);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 24);
            this.label4.TabIndex = 4;
            this.label4.Text = "تعداد اتاق:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(801, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 24);
            this.label3.TabIndex = 3;
            this.label3.Text = "کدپستی:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(888, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "زیربنا:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1034, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "عنوان ملک:";
            // 
            // EstateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1157, 662);
            this.Controls.Add(this.GropBox_Es);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.Gb_SerEs);
            this.Font = new System.Drawing.Font("B Nazanin", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.Name = "EstateForm";
            this.Text = "مدیریت املاک";
            this.Load += new System.EventHandler(this.EstateForm_Load);
            this.Gb_SerEs.ResumeLayout(false);
            this.Gb_SerEs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.GropBox_Es.ResumeLayout(false);
            this.GropBox_Es.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox Gb_SerEs;
        private System.Windows.Forms.Button ShowAll;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button SerchClear_Click;
        private System.Windows.Forms.Button btn_NewClient;
        private System.Windows.Forms.Button Serchbtn;
        private System.Windows.Forms.TextBox Serch_textb;
        private System.Windows.Forms.CheckBox Codecheck_ser;
        private System.Windows.Forms.CheckBox Numbercheck_ser;
        private System.Windows.Forms.CheckBox Namecheck_ser;
        private System.Windows.Forms.CheckBox IDcheck_ser;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnDEL;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btn_Print;
        private System.Windows.Forms.Button btnUPD;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnCLEAR;
        private System.Windows.Forms.GroupBox GropBox_Es;
        private System.Windows.Forms.ComboBox comType;
        private System.Windows.Forms.TextBox txtDiscr;
        private System.Windows.Forms.TextBox txtOwNatio;
        private System.Windows.Forms.TextBox txtAddres;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtpostCo;
        private System.Windows.Forms.TextBox txtRoom;
        private System.Windows.Forms.TextBox txtOwNa;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.TextBox txtMetr;
        private System.Windows.Forms.TextBox txtZir;
        private System.Windows.Forms.ComboBox comStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn PropertyID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Title;
        private System.Windows.Forms.DataGridViewTextBoxColumn PropertyType;
        private System.Windows.Forms.DataGridViewTextBoxColumn PostalCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerNationalCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn PropertyStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn Area;
        private System.Windows.Forms.DataGridViewTextBoxColumn BuiltArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConstructionYear;
        private System.Windows.Forms.DataGridViewTextBoxColumn RoomCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn FullAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn Description;
        private System.Windows.Forms.DataGridViewTextBoxColumn RegistrationDate;
    }
}