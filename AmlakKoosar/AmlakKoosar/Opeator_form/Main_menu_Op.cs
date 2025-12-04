using DataLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AmlakKoosar
{
    public partial class Main_menu_Op : Form
    {
        int currentPropertyId = -1;
        public Main_menu_Op()
        {
            InitializeComponent();
        }

        private void Main_menu_Op_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult qo = MessageBox.Show("ایا از خروج اطمینان دارید؟", "سوال", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (qo == DialogResult.OK)
            {
                Application.Exit();
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void Main_menu_Op_Resize(object sender, EventArgs e)
        {
            if (FormWindowState.Minimized == this.WindowState)
            {
                Hide();
            }
        }

        private void بازکردنصفحهToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
        }

        private void خروجToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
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
        private void Main_menu_Op_Load(object sender, EventArgs e)
        {
            ShoWWW();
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
        private void btn_Print_Click(object sender, EventArgs e)
        {
            PrinterHelper.PrintGroupBox(GropBox_Es);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Clear();
            GropBox_Es.Visible = false;
            panel1.Visible = false;
        }

        private void btnCLEAR_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void btnُsend_Click(object sender, EventArgs e)
        {
            string url = "https://web.eitaa.com/#@asal83z_eng";

            try
            {
                Process.Start("explorer", url);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در باز کردن لینک: {ex.Message}");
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

        private void btn_NewClient_Click(object sender, EventArgs e)
        {

        }
    }
}
