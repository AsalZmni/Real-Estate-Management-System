using DataLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.MonthCalendar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace AmlakKoosar._admin_form
{
    public partial class UsersForm : Form
    {
        private int currentUserId = -1;
        public UsersForm()
        {
            InitializeComponent();
        }
        public void ShoWWW()
        {
            using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
            {
                string query = $"SELECT * FROM UsersLog";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();

                adapter.Fill(dt);

                //  نمایش داده‌ها در DataGridView
                dataGridView1.DataSource = dt;
                dataGridView1.AutoResizeColumns();
            }
        }
        public void CLEAR()
        {
            foreach (Control control in Gropbox_User.Controls)
            {
                switch (control)
                {
                    case TextBox textBox:
                        textBox.Text = "";
                        break;
                    case System.Windows.Forms.RadioButton radioButton:
                        radioButton.Checked = false;
                        break;
                    case ComboBox cmb:
                        cmb.SelectedIndex = -1;
                        break;
                }

            }
        }
        private void btn_NewClient_Click(object sender, EventArgs e)
        {

            MessageBox.Show("برای افزودن یا حذف کاربر مورد نظر؛\nابتدا فرم را پر کرده و\n روی علمیات موردنظر (ذخیره/حذف) کلیک کنید.", "راهنما!", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Gropbox_User.Visible = true;
            panel1.Visible = true;
        }

        private void showAll_Click(object sender, EventArgs e)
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

        private void SerchClear_Click(object sender, EventArgs e)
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

        private void Serching_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Serch_textb.Text))
            {
                MessageBox.Show("لطفاً عبارت جستجو را وارد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                {
                    connection.Open();
                    string query = $"SELECT * FROM UsersLog" +
                         $" WHERE UserID LIKE '%{Serch_textb.Text}%' or" +
                         $" Username LIKE '%{Serch_textb.Text}%'  or" +
                         $" FullName LIKE '%{Serch_textb.Text}%' or" +
                         $" Password LIKE '%{Serch_textb.Text}%' ";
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

        private void button9_Click(object sender, EventArgs e)
        {
            MessageBox.Show("برای ویرایش اطلاعات کاربر مورد نظر؛\nابتدا فرم  را پر کرده و\n روی دکمه آپدیت کلیک کنید.", "راهنما!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Gropbox_User.Visible = true;
            panel1.Visible = true;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                var row = dataGridView1.Rows[e.RowIndex];

                Gropbox_User.Visible = true;
                panel1.Visible = true;

                txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
                txtUserName.Text = row.Cells["UserName"].Value?.ToString() ?? "";
                txtPassword.Text = row.Cells["Password"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtDiscrip.Text = row.Cells["discription"].Value?.ToString() ?? "";
                cmbRole.Text = row.Cells["Role"].Value?.ToString() ?? "";
                currentUserId = Convert.ToInt32(row.Cells["UserID"].Value);

            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در بارگذاری اطلاعات: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }



        private void btnCLEAR_Click(object sender, EventArgs e)
        {
            CLEAR();

        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            cmbRole.Items.Add("Agent");
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Operator");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            CLEAR();
            Gropbox_User.Visible = false;
            panel1.Visible = false;
        }

        private void btnDEL_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                MessageBox.Show("لطفاً نام کاربری را وارد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                {
                    bool Active = radioButton1.Checked;

                    string query = $"DELETE FROM UsersLog where UserName='{txtUserName.Text}';";

                    SqlCommand cmd = new SqlCommand(query, connection);

                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("کاربر با موفقیت حذف شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ShoWWW(); // تابع برای نمایش داده‌های جدید
                    }
                    else
                    {
                        MessageBox.Show("کاربری با این مشخصات یافت نشد", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در بارگذاری داده‌ها: " + ex.Message, "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnSAve_Click(object sender, EventArgs e)
        {


            try
            {
                using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                {
                    bool Active = radioButton1.Checked;

                    string query = $"INSERT INTO UsersLog (UserName,Password,FullName,Role,IsActive,Email,discription) VALUES" +
                        $" ('{txtUserName.Text}','{txtPassword.Text}','{txtFullName.Text}','{cmbRole.Text}','{Active}','{txtEmail.Text}','{txtDiscrip.Text}');";

                    SqlCommand cmd = new SqlCommand(query, connection);

                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("کاربر با موفقیت ثبت شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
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



        private void btnUPd_Click(object sender, EventArgs e)
        {
            if (currentUserId == -1)
            {
                MessageBox.Show("لطفاً ابتدا یک کاربر را انتخاب کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(ValidateEstateForm() == true)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                    {
                        bool Active = radioButton1.Checked;

                        string query = $"UPDATE UsersLog SET UserName ='{txtUserName.Text}'" +
                            $",Password='{txtPassword.Text}',FullName='{txtFullName.Text}'" +
                            $",Role='{cmbRole.Text}',IsActive='{Active}',Email='{txtEmail.Text}'" +
                            $",discription='{txtDiscrip.Text}'" +
                            $"WHERE UserID ={currentUserId}";

                        SqlCommand cmd = new SqlCommand(query, connection);

                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("کاربر با موفقیت ویرایش شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (string.IsNullOrEmpty(txtUserName.Text) || string.IsNullOrEmpty(txtPassword.Text) ||
                string.IsNullOrEmpty(txtFullName.Text))
            {
                MessageBox.Show("لطفاً فیلدهای ضروری را پر کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
