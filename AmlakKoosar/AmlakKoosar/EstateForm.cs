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
using static System.Windows.Forms.MonthCalendar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace AmlakKoosar
{
    public partial class EstateForm : Form
    {
        private int currentPropertyId = -1;
        public EstateForm()
        {
            InitializeComponent();
        }

        private void btn_NewClient_Click(object sender, EventArgs e)
        {
            MessageBox.Show("برای افزودن یا حذف مشتری مورد نظر؛\nابتدا فرم را پر کرده و\n روی علمیات موردنظر (ذخیره/حذف) کلیک کنید.", "راهنما!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            GropBox_Es.Visible = true;
            panel1.Visible = true;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            MessageBox.Show("برای افزودن یا حذف مشتری مورد نظر؛\nابتدا فرم را پر کرده و\n روی علمیات موردنظر (ذخیره/حذف) کلیک کنید.", "راهنما!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            GropBox_Es.Visible = true;
            panel1.Visible = true;
        }

        private void SerchClear_Click_Click(object sender, EventArgs e)
        {
            foreach (Control control in Gb_SerEs.Controls)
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                var row = dataGridView1.Rows[e.RowIndex];

                GropBox_Es.Visible = true;
                panel1.Visible = true;


                txtTitle.Text = row.Cells["Title"].Value?.ToString() ?? "";
                txtZir.Text = row.Cells["BuiltArea"].Value?.ToString() ?? "";
                txtYear.Text = row.Cells["ConstructionYear"].Value?.ToString() ?? "";
                txtRoom.Text = row.Cells["RoomCount"].Value?.ToString() ?? "";
                txtpostCo.Text = row.Cells["PostalCode"].Value?.ToString() ?? "";
                txtOwNatio.Text = row.Cells["OwnerNationalCode"].Value?.ToString() ?? "";
                txtOwNa.Text = row.Cells["OwnerName"].Value?.ToString() ?? "";
                txtMetr.Text = row.Cells["Area"].Value?.ToString() ?? "";
                txtDiscr.Text = row.Cells["Description"].Value?.ToString() ?? "";
                txtAddres.Text = row.Cells["FullAddress"].Value?.ToString() ?? "";
                comStatus.Text = row.Cells["PropertyStatus"].Value?.ToString() ?? "";
                comType.Text = row.Cells["PropertyType"].Value?.ToString() ?? "";
                currentPropertyId = Convert.ToInt32(row.Cells["PropertyID"].Value);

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

        private void EstateForm_Load(object sender, EventArgs e)
        {
            comType.Items.Add("آپارتمان");
            comType.Items.Add("ویلا");
            comType.Items.Add("زمین");

            comStatus.Items.Add("آزاد");
            comStatus.Items.Add("رهن");
            comStatus.Items.Add("اجاره");

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                {
                    string query = $"INSERT INTO Properties (Title,PropertyType,PostalCode,OwnerName,OwnerNationalCode,PropertyStatus,Area,BuiltArea,ConstructionYear,RoomCount,FullAddress,Description) " +
                        $"VALUES('{txtTitle.Text}','{comType.Text}','{txtpostCo.Text}','{txtOwNa.Text}','{txtOwNatio.Text}','{comStatus.Text}','{txtMetr.Text}','{txtZir.Text}','{txtYear.Text}','{txtRoom.Text}','{txtAddres.Text}','{txtDiscr.Text}');";

                    SqlCommand cmd = new SqlCommand(query, connection);

                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("ملک با موفقیت ثبت شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void ShoWWW()
        {
            using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
            {
                string query = $"SELECT * FROM Properties";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();

                adapter.Fill(dt);

                //  نمایش داده‌ها در DataGridView
                dataGridView1.DataSource = dt;
                dataGridView1.AutoResizeColumns();
            }
        }
        private void Clear()
        {
            foreach (Control control in GropBox_Es.Controls)
            {
                switch (control)
                {
                    case TextBox textBox:
                        textBox.Text = "";
                        break;
                    case ComboBox cmb:
                        cmb.SelectedIndex = -1;
                        break;
                }

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Clear();
            GropBox_Es.Visible = false;
            panel1.Visible = false;
        }

        private void btnDEL_Click(object sender, EventArgs e)
        {
            if (currentPropertyId == -1)
            {
                MessageBox.Show("لطفاً ابتدا یک ملک را انتخاب کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                    {

                        string query = $"DELETE FROM Properties WHERE Title='{txtTitle.Text}' AND OwnerNationalCode='{txtOwNatio.Text}';";
                        SqlCommand cmd = new SqlCommand(query, connection);

                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("ملک با موفقیت حذف شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ShoWWW(); // تابع برای نمایش داده‌های جدید
                        }
                        else
                        {
                            MessageBox.Show("ملکی با این مشخصات یافت نشد", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void Serchbtn_Click(object sender, EventArgs e)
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
                    string query = $"SELECT * FROM Properties " +
                        $"WHERE Title LIKE '%{Serch_textb.Text}%'" +
                        $" or ConstructionYear LIKE '%{Serch_textb.Text}%'" +
                        $" or RoomCount LIKE '%{Serch_textb.Text}%'" +
                        $" or Area LIKE '%{Serch_textb.Text}%' ";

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

        private void btnUPD_Click(object sender, EventArgs e)
        {
            if (currentPropertyId == -1)
            {
                MessageBox.Show("لطفاً ابتدا یک ملک را انتخاب کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(ValidateEstateForm())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                    {

                        string query = $"UPDATE Properties SET Title ='{txtTitle.Text}'" +
                            $" ,PropertyType = '{comType.Text}'" +
                            $", PostalCode = '{txtpostCo.Text}'," +
                            $"OwnerName = '{txtOwNa.Text}'," +
                            $"OwnerNationalCode = '{txtOwNatio.Text}'," +
                            $"PropertyStatus = '{comStatus.Text}'," +
                            $"Area = {txtMetr.Text}," +
                            $"BuiltArea = {txtZir.Text}," +
                            $" ConstructionYear = {txtYear.Text}," +
                            $"RoomCount = {txtRoom.Text}," +
                            $"FullAddress = '{txtAddres.Text}'," +
                            $"Description = '{txtDiscr.Text}'" +
                            $"WHERE PropertyID = {currentPropertyId}";

                        SqlCommand cmd = new SqlCommand(query, connection);

                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("ملک با موفقیت ویرایش شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ShoWWW(); // تابع برای نمایش داده‌های جدید
                        }
                        else
                        {
                            MessageBox.Show("ملکی با این مشخصات یافت نشد", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            if (string.IsNullOrEmpty(txtTitle.Text) || string.IsNullOrEmpty(txtOwNa.Text) ||
                string.IsNullOrEmpty(txtOwNatio.Text) || string.IsNullOrEmpty(txtMetr.Text))
            {
                MessageBox.Show("لطفاً فیلدهای ضروری را پر کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
    
}
