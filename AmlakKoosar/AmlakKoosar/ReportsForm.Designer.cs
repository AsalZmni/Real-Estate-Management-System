namespace AmlakKoosar
{
    partial class ReportsForm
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.ShowAll = new System.Windows.Forms.Button();
            this.Serch_textb = new System.Windows.Forms.TextBox();
            this.button9 = new System.Windows.Forms.Button();
            this.Serchbtn = new System.Windows.Forms.Button();
            this.btn_NewClient = new System.Windows.Forms.Button();
            this.SerchClear_Click = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.ShowAll);
            this.panel2.Controls.Add(this.Serch_textb);
            this.panel2.Controls.Add(this.button9);
            this.panel2.Controls.Add(this.Serchbtn);
            this.panel2.Controls.Add(this.btn_NewClient);
            this.panel2.Controls.Add(this.SerchClear_Click);
            this.panel2.Location = new System.Drawing.Point(12, 12);
            this.panel2.Name = "panel2";
            this.panel2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.panel2.Size = new System.Drawing.Size(1129, 48);
            this.panel2.TabIndex = 23;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(689, 11);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(420, 24);
            this.label13.TabIndex = 22;
            this.label13.Text = "جستجو فقط با شماره قرارداد یا عنوان قرار که دست طرفین است صورت میگیرد.";
            // 
            // ShowAll
            // 
            this.ShowAll.Location = new System.Drawing.Point(19, 6);
            this.ShowAll.Name = "ShowAll";
            this.ShowAll.Size = new System.Drawing.Size(75, 35);
            this.ShowAll.TabIndex = 21;
            this.ShowAll.Text = "نمایش همه";
            this.ShowAll.UseVisualStyleBackColor = true;
            // 
            // Serch_textb
            // 
            this.Serch_textb.Location = new System.Drawing.Point(465, 6);
            this.Serch_textb.Multiline = true;
            this.Serch_textb.Name = "Serch_textb";
            this.Serch_textb.Size = new System.Drawing.Size(218, 34);
            this.Serch_textb.TabIndex = 9;
            this.Serch_textb.Text = "شماره / عنوان قرارداد را واردکنید.";
            this.Serch_textb.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(100, 6);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(83, 35);
            this.button9.TabIndex = 20;
            this.button9.Text = "ویرایش";
            this.button9.UseVisualStyleBackColor = true;
            // 
            // Serchbtn
            // 
            this.Serchbtn.Location = new System.Drawing.Point(376, 6);
            this.Serchbtn.Name = "Serchbtn";
            this.Serchbtn.Size = new System.Drawing.Size(83, 35);
            this.Serchbtn.TabIndex = 17;
            this.Serchbtn.Text = "جستجو";
            this.Serchbtn.UseVisualStyleBackColor = true;
            // 
            // btn_NewClient
            // 
            this.btn_NewClient.Location = new System.Drawing.Point(189, 6);
            this.btn_NewClient.Name = "btn_NewClient";
            this.btn_NewClient.Size = new System.Drawing.Size(92, 35);
            this.btn_NewClient.TabIndex = 18;
            this.btn_NewClient.Text = "افزودن /حذف";
            this.btn_NewClient.UseVisualStyleBackColor = true;
            // 
            // SerchClear_Click
            // 
            this.SerchClear_Click.Location = new System.Drawing.Point(287, 6);
            this.SerchClear_Click.Name = "SerchClear_Click";
            this.SerchClear_Click.Size = new System.Drawing.Size(83, 35);
            this.SerchClear_Click.TabIndex = 19;
            this.SerchClear_Click.Text = "پاک کردن";
            this.SerchClear_Click.UseVisualStyleBackColor = true;
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1157, 662);
            this.Controls.Add(this.panel2);
            this.Font = new System.Drawing.Font("B Nazanin", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.Name = "ReportsForm";
            this.Text = "ReportsForm";
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button ShowAll;
        private System.Windows.Forms.TextBox Serch_textb;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button Serchbtn;
        private System.Windows.Forms.Button btn_NewClient;
        private System.Windows.Forms.Button SerchClear_Click;
    }
}