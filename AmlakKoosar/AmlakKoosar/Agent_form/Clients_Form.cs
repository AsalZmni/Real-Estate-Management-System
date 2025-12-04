using AmlakKoosar._admin_form;
using DataLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace AmlakKoosar
{
    public partial class Clients_Form : Form
    {
        private int currentClientId = -1;
        public Clients_Form()
        {
            InitializeComponent();
        }
        public void ShoWWW()
        {
            using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
            {
                string query = $"SELECT * FROM Customers";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();

                adapter.Fill(dt);

                //  نمایش داده‌ها در DataGridView
                dataGridView1.DataSource = dt;
                dataGridView1.AutoResizeColumns();
            }
        }
        private void btn_NewClient_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("برای افزودن یا حذف مشتری مورد نظر؛\nابتدا فرم را پر کرده و\n روی علمیات موردنظر (ذخیره/حذف) کلیک کنید.", "راهنما!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            GropBox_Client.Visible = true;
            panel1.Visible = true;
        }

        private void SerchClear_Click_Click(object sender, EventArgs e)
        {
            foreach (Control control in Gb_SerUser.Controls)
            {
                switch (control)
                {
                    case TextBox textBox:
                        textBox.Text = "";
                        break;
                    case System.Windows.Forms.CheckBox checkBox:
                        checkBox.Checked = false;
                        break;
                }

            }
        }

        private void Serchbtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                {
                    connection.Open();
                    string query = $"SELECT  *  FROM Customers" +
                        $" WHERE FirstName LIKE '%{Serch_textb.Text}%' or" +
                        $" LastName LIKE '%{Serch_textb.Text}%' or" +
                        $" NationalCode LIKE'%{Serch_textb.Text}%' or" +
                        $" MobilePhone LIKE '%{Serch_textb.Text}%' or" +
                        $" Email LIKE '%{Serch_textb.Text}%' ";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    // 4. نمایش داده‌ها در DataGridView
                    dataGridView1.DataSource = dt;
                    dataGridView1.AutoResizeColumns();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در بارگذاری داده‌ها: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAll_Click(object sender, EventArgs e)
        {
            try
            {
                ShoWWW();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در بارگذاری داده‌ها: " + ex.Message, "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            MessageBox.Show("برای ویرایش اطلاعات مشتری مورد نظر؛\nابتدا فرم را پر کرده و\n روی دکمه آپدیت کلیک کنید.", "راهنما!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            GropBox_Client.Visible = true;
            panel1.Visible = true;


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {


            try
            {
                if (e.RowIndex < 0) return;

                var row = dataGridView1.Rows[e.RowIndex];

                GropBox_Client.Visible = true;
                panel1.Visible = true;

                txtFname.Text = row.Cells["FirstName"].Value?.ToString() ?? "";
                txtLname.Text = row.Cells["LastName"].Value?.ToString() ?? "";
                txtNatioCo.Text = row.Cells["NationalCode"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["MobilePhone"].Value?.ToString() ?? "";
                txtPhone2.Text = row.Cells["HomePhone"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtAddres.Text = row.Cells["Address"].Value?.ToString() ?? "";
                txtDisc.Text = row.Cells["Description"].Value?.ToString() ?? "";
                dtp_brth.Text = row.Cells["BirthDate"].Value?.ToString() ?? "";
                comClientTy.Text = row.Cells["CustomerType"].Value?.ToString() ?? "";
                currentClientId = Convert.ToInt32(row.Cells["CustomerID"].Value);

            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در بارگذاری اطلاعات: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCLEAR_Click(object sender, EventArgs e)
        {
            Clear();
        }

      
        private void Clients_Form_Load(object sender, EventArgs e)
        {
            comClientTy.Items.Add("عادی");
            comClientTy.Items.Add("ویژه");
            comClientTy.Items.Add("حقوقی");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Clear();
            GropBox_Client.Visible = false;
            panel1.Visible = false;
        }

        private void Clear()
        {
            foreach (Control control in GropBox_Client.Controls)
            {
                switch (control)
                {
                    case TextBox textBox:
                        textBox.Text = "";
                        break;
                    case DateTimePicker dtp:
                        dtp.Value = DateTime.Now;
                        break;
                    case ComboBox cmb:
                        cmb.SelectedIndex = -1;
                        break;
                }

            }
        }

        private void btn_Print_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                PrinterHelper.PrintDataGridView(dataGridView1);
            }
            else
            {
                MessageBox.Show("داده‌ای برای چاپ وجود ندارد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            try
            {
                using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                {

                    string query = $"INSERT INTO Customers (FirstName,LastName,NationalCode,MobilePhone,HomePhone,CustomerType,Email,BirthDate,Address,Description)" +
                        $" VALUES('{txtFname.Text}','{txtLname.Text}','{txtNatioCo.Text}','{txtPhone.Text}','{txtPhone2.Text}','{comClientTy.Text}','{txtEmail.Text}','{dtp_brth.Value:yyyy-MM-dd}','{txtAddres.Text}','{txtDisc.Text}');";
                    SqlCommand cmd = new SqlCommand(query, connection);

                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("مشتری با موفقیت ثبت شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ShoWWW(); // تابع برای نمایش داده‌های جدید
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در بارگذاری داده‌ها: " + ex.Message, "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDEl_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                {

                    string query = $"DELETE FROM Customers WHERE " +
                        $"FirstName ='{txtFname.Text}' AND LastName='{txtLname.Text}' AND NationalCode='{txtNatioCo.Text}';";
                    SqlCommand cmd = new SqlCommand(query, connection);

                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("مشتری با موفقیت حذف شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ShoWWW(); // تابع برای نمایش داده‌های جدید
                    }
                    else
                    {
                        MessageBox.Show("مشتری با این مشخصات یافت نشد", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در بارگذاری داده‌ها: " + ex.Message, "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUPD_Click(object sender, EventArgs e)
        {
            if(currentClientId == -1)
            {
                MessageBox.Show("لطفاً ابتدا یک مشتری را انتخاب کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (ValidateEstateForm() == true)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                    {

                        string query = $"UPDATE Customers SET FirstName='{txtFname.Text}'," +
                            $"LastName='{txtLname.Text}',NationalCode='{txtNatioCo.Text}'," +
                            $"MobilePhone='{txtPhone.Text}',HomePhone='{txtPhone2.Text}'," +
                            $"CustomerType='{comClientTy.Text}',Email='{txtEmail.Text}',BirthDate='{dtp_brth.Value:yyyy-MM-dd}'," +
                            $"Address='{txtAddres.Text}',Description='{txtDisc.Text}'" +
                            $"WHERE CustomerID = {currentClientId}";
                        SqlCommand cmd = new SqlCommand(query, connection);

                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("مشتری با موفقیت ویرایش شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ShoWWW(); // تابع برای نمایش داده‌های جدید
                        }

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطا در بارگذاری داده‌ها: " + ex.Message, "خطا",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
        private bool ValidateEstateForm()
        {
            if (string.IsNullOrEmpty(txtFname.Text) || string.IsNullOrEmpty(txtLname.Text) ||
                string.IsNullOrEmpty(txtNatioCo.Text))
            {
                MessageBox.Show("لطفاً فیلدهای ضروری را پر کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
