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
using System.Windows.Forms.DataVisualization.Charting;

namespace AmlakKoosar
{
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
        }
        private void SercLoding()
        {
            comContStatus.Items.Add("همه");
            comContStatus.Items.Add("فعال");
            comContStatus.Items.Add("خاتمه یافته");
            comContStatus.Items.Add("ملغی");
            comContStatus.SelectedIndex = 0;

            comContRol.Items.Add("همه");
            comContRol.Items.Add("خرید");
            comContRol.Items.Add("اجاره");
            comContRol.Items.Add("مشارکت");
            comContRol.SelectedIndex = 0;

            dtpAZ.Value = DateTime.Now;
            dtmpTA.Value = DateTime.Now;
        }
        private void CreateChart(DataTable data)
        {
            chart1.Series.Clear();

            Series series = new Series("قراردادها");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;

            DataView view = new DataView(data);
            DataTable groupedData = view.ToTable(true, "ContractType");

            foreach (DataRow row in groupedData.Rows)
            {
                string contractType = row["ContractType"].ToString();
                int count = data.Select($"ContractType = '{contractType}'").Length;

                series.Points.AddXY(contractType, count);
            }

            chart1.Series.Add(series);
            chart1.Titles.Clear();
            chart1.Titles.Add("تعداد قراردادها بر اساس نوع");
            chart1.ChartAreas[0].AxisX.Title = "نوع قرارداد";
            chart1.ChartAreas[0].AxisY.Title = "تعداد";
        }
        private void Show()
        {
            using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
            {
                connection.Open();

                var StartTime = dtpAZ.Value.ToString("yyyy-MM-dd");
                var EndTime = dtmpTA.Value.AddDays(1).ToString("yyyy-MM-dd");

                // کوئری برای دریافت داده‌های قراردادها
                string query = $"SELECT r.ReportNumber ,c.ContractNumber, c.RegistrationDate, c.TitleES , " +
                               $"c.ContractType, c.Modat , p.PropertyStatus, " +
                               $"c.OwnerFullName , " +
                               $"c.CustomerFullName , " +
                               $"c.OwnerNationalCode ," +
                               $"c.CustomerNationalCode ," +
                               $"c.OwnerPhone , " +
                               $"c.CustomerPhone, " +
                               $"c.TotalAmount, c.AdvancePayment, c.PaymentMethod, " +
                               $"c.StartDate, c.ContractStatus, c.Description, " +
                               $"c.CreatedDate  " +
                               $"FROM Contracts c " +
                               $"INNER JOIN Properties p ON c.PropertyID = p.PropertyID " +
                               $"INNER JOIN Customers ownerC ON c.OwnerID = ownerC.CustomerID " +
                               $"INNER JOIN Customers customerC ON c.CustomerID = customerC.CustomerID " +
                               $"LEFT JOIN Reports r ON c.ReportID = r.ReportID ";
                //$"WHERE c.CreatedDate BETWEEN '{StartTime}' AND '{EndTime}'";

                //// اضافه کردن فیلترهای اختیاری
                //if (comContRol.SelectedIndex > 0)
                //{
                //    query += $" AND c.ContractType = '{comContRol.SelectedItem.ToString()}'";
                //}

                //if (comContStatus.SelectedIndex > 0)
                //{
                //    query += $" AND c.ContractStatus = '{comContStatus.SelectedItem.ToString()}'";
                //}

                query += " ORDER BY c.CreatedDate DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();

                adapter.Fill(dt);

                MessageBox.Show($"تعداد رکوردهای بازیابی شده: {dt.Rows.Count}");
                // نمایش داده‌ها در DataGridView
                dataGridView1.DataSource = dt;
                dataGridView1.AutoResizeColumns();
                CreateChart(dt);
            }
        }
        private void ReportForm_Load(object sender, EventArgs e)
        {
            SercLoding();
            try
            {
                Show();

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

        private void btn_Serch_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                {
                    connection.Open();
                    string query = $"SELECT  *  FROM Contracts" +
                        $" WHERE StartDate LIKE %{dtpAZ.Value.ToString("yyyy-MM-dd")}% or" +
                        $" ContractType LIKE '%{comContRol.Text}%' or" +
                        $" ContractStatus LIKE'%{comContStatus.Text}%' or";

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
    }
}
