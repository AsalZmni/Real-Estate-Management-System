namespace AmlakKoosar
{
    partial class ReportForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Gb_SerUser = new System.Windows.Forms.GroupBox();
            this.dtmpTA = new System.Windows.Forms.DateTimePicker();
            this.comContRol = new System.Windows.Forms.ComboBox();
            this.comContStatus = new System.Windows.Forms.ComboBox();
            this.dtpAZ = new System.Windows.Forms.DateTimePicker();
            this.btn_Serch = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btn_Print = new System.Windows.Forms.Button();
            this.btn_Exl = new System.Windows.Forms.Button();
            this.btn_Chenage = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.ReportID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReportNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ContractNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ContractType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Modat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ContractStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TitleES = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PropertyStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RegistrationDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AdvancePayment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PaymentMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerNationalCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerNationalCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OwnerPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StartDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreatedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.Gb_SerUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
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
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("B Nazanin", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ReportID,
            this.ReportNumber,
            this.ContractNumber,
            this.ContractType,
            this.Modat,
            this.ContractStatus,
            this.OwnerFullName,
            this.CustomerFullName,
            this.TitleES,
            this.PropertyStatus,
            this.RegistrationDate,
            this.TotalAmount,
            this.AdvancePayment,
            this.PaymentMethod,
            this.OwnerNationalCode,
            this.CustomerNationalCode,
            this.OwnerPhone,
            this.CustomerPhone,
            this.StartDate,
            this.CreatedDate,
            this.Description});
            this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("B Nazanin", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridView1.GridColor = System.Drawing.SystemColors.ButtonFace;
            this.dataGridView1.Location = new System.Drawing.Point(16, 346);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridView1.Size = new System.Drawing.Size(1129, 255);
            this.dataGridView1.TabIndex = 11;
            // 
            // Gb_SerUser
            // 
            this.Gb_SerUser.Controls.Add(this.dtmpTA);
            this.Gb_SerUser.Controls.Add(this.comContRol);
            this.Gb_SerUser.Controls.Add(this.comContStatus);
            this.Gb_SerUser.Controls.Add(this.dtpAZ);
            this.Gb_SerUser.Controls.Add(this.btn_Serch);
            this.Gb_SerUser.Controls.Add(this.label4);
            this.Gb_SerUser.Controls.Add(this.label3);
            this.Gb_SerUser.Controls.Add(this.label2);
            this.Gb_SerUser.Controls.Add(this.label1);
            this.Gb_SerUser.Location = new System.Drawing.Point(16, 12);
            this.Gb_SerUser.Name = "Gb_SerUser";
            this.Gb_SerUser.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Gb_SerUser.Size = new System.Drawing.Size(1129, 100);
            this.Gb_SerUser.TabIndex = 12;
            this.Gb_SerUser.TabStop = false;
            this.Gb_SerUser.Text = "جست و جو بر اساس:";
            // 
            // dtmpTA
            // 
            this.dtmpTA.Font = new System.Drawing.Font("MV Boli", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.dtmpTA.Location = new System.Drawing.Point(621, 48);
            this.dtmpTA.Name = "dtmpTA";
            this.dtmpTA.Size = new System.Drawing.Size(182, 23);
            this.dtmpTA.TabIndex = 9;
            // 
            // comContRol
            // 
            this.comContRol.FormattingEnabled = true;
            this.comContRol.Location = new System.Drawing.Point(390, 40);
            this.comContRol.Name = "comContRol";
            this.comContRol.Size = new System.Drawing.Size(101, 32);
            this.comContRol.TabIndex = 8;
            // 
            // comContStatus
            // 
            this.comContStatus.FormattingEnabled = true;
            this.comContStatus.Location = new System.Drawing.Point(193, 40);
            this.comContStatus.Name = "comContStatus";
            this.comContStatus.Size = new System.Drawing.Size(97, 32);
            this.comContStatus.TabIndex = 7;
            // 
            // dtpAZ
            // 
            this.dtpAZ.Font = new System.Drawing.Font("MV Boli", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.dtpAZ.Location = new System.Drawing.Point(875, 50);
            this.dtpAZ.Name = "dtpAZ";
            this.dtpAZ.Size = new System.Drawing.Size(186, 23);
            this.dtpAZ.TabIndex = 5;
            // 
            // btn_Serch
            // 
            this.btn_Serch.BackColor = System.Drawing.Color.AntiqueWhite;
            this.btn_Serch.Location = new System.Drawing.Point(24, 37);
            this.btn_Serch.Name = "btn_Serch";
            this.btn_Serch.Size = new System.Drawing.Size(123, 43);
            this.btn_Serch.TabIndex = 4;
            this.btn_Serch.Text = "اعمال فیلتر";
            this.btn_Serch.UseVisualStyleBackColor = false;
            this.btn_Serch.Click += new System.EventHandler(this.btn_Serch_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(309, 47);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 24);
            this.label4.TabIndex = 3;
            this.label4.Text = "وضعیت :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(515, 48);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 24);
            this.label3.TabIndex = 2;
            this.label3.Text = "نوع قرارداد :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(809, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "تاریخ تا :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1067, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "تاریخ از :";
            // 
            // chart1
            // 
            this.chart1.BorderlineColor = System.Drawing.SystemColors.ControlLight;
            chartArea2.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chart1.Legends.Add(legend2);
            this.chart1.Location = new System.Drawing.Point(16, 118);
            this.chart1.Name = "chart1";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chart1.Series.Add(series2);
            this.chart1.Size = new System.Drawing.Size(1129, 219);
            this.chart1.TabIndex = 23;
            this.chart1.Text = "chart1";
            // 
            // btn_Print
            // 
            this.btn_Print.Location = new System.Drawing.Point(701, 9);
            this.btn_Print.Name = "btn_Print";
            this.btn_Print.Size = new System.Drawing.Size(102, 40);
            this.btn_Print.TabIndex = 24;
            this.btn_Print.Text = "چاپ گزارش";
            this.btn_Print.UseVisualStyleBackColor = true;
            this.btn_Print.Click += new System.EventHandler(this.btn_Print_Click);
            // 
            // btn_Exl
            // 
            this.btn_Exl.Location = new System.Drawing.Point(515, 9);
            this.btn_Exl.Name = "btn_Exl";
            this.btn_Exl.Size = new System.Drawing.Size(102, 40);
            this.btn_Exl.TabIndex = 25;
            this.btn_Exl.Text = "خروجی";
            this.btn_Exl.UseVisualStyleBackColor = true;
            // 
            // btn_Chenage
            // 
            this.btn_Chenage.Location = new System.Drawing.Point(329, 9);
            this.btn_Chenage.Name = "btn_Chenage";
            this.btn_Chenage.Size = new System.Drawing.Size(102, 40);
            this.btn_Chenage.TabIndex = 26;
            this.btn_Chenage.Text = "تغییر نمودار";
            this.btn_Chenage.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_Chenage);
            this.panel1.Controls.Add(this.btn_Print);
            this.panel1.Controls.Add(this.btn_Exl);
            this.panel1.Location = new System.Drawing.Point(16, 601);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1129, 59);
            this.panel1.TabIndex = 27;
            // 
            // ReportID
            // 
            this.ReportID.DataPropertyName = "ReportID";
            this.ReportID.HeaderText = "ReportID";
            this.ReportID.Name = "ReportID";
            this.ReportID.Visible = false;
            // 
            // ReportNumber
            // 
            this.ReportNumber.DataPropertyName = "ReportNumber";
            this.ReportNumber.HeaderText = "شماره گزارش";
            this.ReportNumber.Name = "ReportNumber";
            // 
            // ContractNumber
            // 
            this.ContractNumber.DataPropertyName = "ContractNumber";
            this.ContractNumber.HeaderText = "شماره قرارداد";
            this.ContractNumber.Name = "ContractNumber";
            // 
            // ContractType
            // 
            this.ContractType.DataPropertyName = "ContractType";
            this.ContractType.HeaderText = "نوع قرارداد";
            this.ContractType.Name = "ContractType";
            // 
            // Modat
            // 
            this.Modat.DataPropertyName = "Modat";
            this.Modat.HeaderText = "مدت قرارداد";
            this.Modat.Name = "Modat";
            // 
            // ContractStatus
            // 
            this.ContractStatus.DataPropertyName = "ContractStatus";
            this.ContractStatus.HeaderText = "وضعیت قرارداد";
            this.ContractStatus.Name = "ContractStatus";
            // 
            // OwnerFullName
            // 
            this.OwnerFullName.DataPropertyName = "OwnerFullName";
            this.OwnerFullName.HeaderText = "نام و نام خانوادگی فروشنده";
            this.OwnerFullName.Name = "OwnerFullName";
            // 
            // CustomerFullName
            // 
            this.CustomerFullName.DataPropertyName = "CustomerFullName";
            this.CustomerFullName.HeaderText = "نام و نام خانوادگی خریدار";
            this.CustomerFullName.Name = "CustomerFullName";
            // 
            // TitleES
            // 
            this.TitleES.DataPropertyName = "TitleES";
            this.TitleES.HeaderText = "عنوان ملک";
            this.TitleES.Name = "TitleES";
            // 
            // PropertyStatus
            // 
            this.PropertyStatus.DataPropertyName = "PropertyStatus";
            this.PropertyStatus.HeaderText = "وضعیت ملک";
            this.PropertyStatus.Name = "PropertyStatus";
            // 
            // RegistrationDate
            // 
            this.RegistrationDate.DataPropertyName = "RegistrationDate";
            this.RegistrationDate.HeaderText = "تاریخ ثبت ملک";
            this.RegistrationDate.Name = "RegistrationDate";
            // 
            // TotalAmount
            // 
            this.TotalAmount.DataPropertyName = "TotalAmount";
            this.TotalAmount.HeaderText = "مبلغ کل";
            this.TotalAmount.Name = "TotalAmount";
            // 
            // AdvancePayment
            // 
            this.AdvancePayment.DataPropertyName = "AdvancePayment";
            this.AdvancePayment.HeaderText = "پیش پرداخت";
            this.AdvancePayment.Name = "AdvancePayment";
            // 
            // PaymentMethod
            // 
            this.PaymentMethod.DataPropertyName = "PaymentMethod";
            this.PaymentMethod.HeaderText = "شیوه پرداخت";
            this.PaymentMethod.Name = "PaymentMethod";
            // 
            // OwnerNationalCode
            // 
            this.OwnerNationalCode.DataPropertyName = "OwnerNationalCode";
            this.OwnerNationalCode.HeaderText = "کدملی فروشنده";
            this.OwnerNationalCode.Name = "OwnerNationalCode";
            // 
            // CustomerNationalCode
            // 
            this.CustomerNationalCode.DataPropertyName = "CustomerNationalCode";
            this.CustomerNationalCode.HeaderText = "کدملی خریدار";
            this.CustomerNationalCode.Name = "CustomerNationalCode";
            // 
            // OwnerPhone
            // 
            this.OwnerPhone.DataPropertyName = "OwnerPhone";
            this.OwnerPhone.HeaderText = "تلفن فروشنده";
            this.OwnerPhone.Name = "OwnerPhone";
            // 
            // CustomerPhone
            // 
            this.CustomerPhone.DataPropertyName = "CustomerPhone";
            this.CustomerPhone.HeaderText = "تلفن خریدار";
            this.CustomerPhone.Name = "CustomerPhone";
            // 
            // StartDate
            // 
            this.StartDate.DataPropertyName = "StartDate";
            this.StartDate.HeaderText = "تاریخ شروع";
            this.StartDate.Name = "StartDate";
            // 
            // CreatedDate
            // 
            this.CreatedDate.DataPropertyName = "CreatedDate";
            this.CreatedDate.HeaderText = "تاریخ ثبت";
            this.CreatedDate.Name = "CreatedDate";
            // 
            // Description
            // 
            this.Description.DataPropertyName = "Description";
            this.Description.HeaderText = "توضیحات";
            this.Description.Name = "Description";
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1157, 662);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.Gb_SerUser);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("B Nazanin", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ReportForm";
            this.Text = "فرم گزارشات";
            this.Load += new System.EventHandler(this.ReportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.Gb_SerUser.ResumeLayout(false);
            this.Gb_SerUser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox Gb_SerUser;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button btn_Print;
        private System.Windows.Forms.Button btn_Exl;
        private System.Windows.Forms.Button btn_Chenage;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comContRol;
        private System.Windows.Forms.ComboBox comContStatus;
        private System.Windows.Forms.DateTimePicker dtpAZ;
        private System.Windows.Forms.Button btn_Serch;
        private System.Windows.Forms.DateTimePicker dtmpTA;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReportID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReportNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn ContractNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn ContractType;
        private System.Windows.Forms.DataGridViewTextBoxColumn Modat;
        private System.Windows.Forms.DataGridViewTextBoxColumn ContractStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn TitleES;
        private System.Windows.Forms.DataGridViewTextBoxColumn PropertyStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn RegistrationDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn AdvancePayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn PaymentMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerNationalCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerNationalCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn OwnerPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn StartDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreatedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Description;
    }
}