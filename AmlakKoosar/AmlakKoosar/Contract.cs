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

namespace AmlakKoosar
{
    public partial class Contract : Form
    {
        private int currentContId = -1;
        public void VisibleGrop()
        {

            GropBox_Cont.Visible = true;
            panel1.Visible = true;
        }
        public Contract()
        {
            InitializeComponent();
        }

        private void Contract_Load(object sender, EventArgs e)
        {
            // تنظیم اولیه فرم
            InitializeForm();

        }

        private void InitializeForm()
        {
            // پر کردن کامبو باکس‌ها
            comContTyp.Items.AddRange(new string[] { "اجاره", "خرید", "مشارکت" });
            comEsStutus.Items.AddRange(new string[] { "آزاد", "رهن", "اجاره" });
            comContParTyp.Items.AddRange(new string[] { "نقد", "اقساط" });
            comContStatus.Items.AddRange(new string[] { "فعال", "خاتمه یافته", "ملغی" });

        }
        private void SHOww()
        {
            using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
            {
                string query = @"SELECT 
                                    c.ContractID, 
                                    c.ContractNumber,
                                    c.ContractType,
                                    c.RegistrationDate,
                                    c.TitleEs,
                                    c.Modat,
                                    p.PropertyStatus,
                                    owner.FirstName + ' ' + owner.LastName AS OwnerName,
                                    customer.FirstName + ' ' + customer.LastName AS CustomerName,
                                    c.OwnerNationalCode,
                                    c.CustomerNationalCode,
                                    c.OwnerPhone,
                                    c.CustomerPhone,
                                    c.TotalAmount,
                                    c.AdvancePayment,
                                    c.PaymentMethod,
                                    c.StartDate,
                                    c.ContractStatus,
                                    c.Description
                                FROM Contracts c
                                INNER JOIN Properties p ON c.PropertyID = p.PropertyID
                                INNER JOIN Customers owner ON c.OwnerID = owner.CustomerID
                                INNER JOIN Customers customer ON c.CustomerID = customer.CustomerID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();

                adapter.Fill(dt);

                //  نمایش داده‌ها در DataGridView
                dataGridView1.DataSource = dt;
                dataGridView1.AutoResizeColumns();
            }
        }
        private void btn_NewClient_Click(object sender, EventArgs e)
        {
            MessageBox.Show("برای افزودن یا حذف قرارداد مورد نظر؛\nابتدا فرم را پر کرده و\n روی علمیات موردنظر (ذخیره/حذف) کلیک کنید.\n(وجود طرفین قرارداد الزامی است!).", "راهنما!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            VisibleGrop();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            MessageBox.Show("برای ویرایش اطلاعات قرارداد مورد نظر؛\nابتدا فرم  را پر کرده و\n روی دکمه آپدیت کلیک کنید.\n(وجود طرفین قرارداد الزامی است!).", "راهنما!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            VisibleGrop();
        }

        private void SerchClear_Click_Click(object sender, EventArgs e)
        {
            Serch_textb.Text = "";
        }


        private void ShowAll_Click(object sender, EventArgs e)
        {
            try
            {
                SHOww();

            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در بارگذاری داده‌ها: " + ex.Message, "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button4_Click(object sender, EventArgs e)
        {
            Clear();
            GropBox_Cont.Visible = false;
            panel1.Visible = false;
        }

        private void Clear()
        {
            foreach (Control control in panel3.Controls)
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
            foreach (Control control in panel4.Controls)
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
            foreach (Control control in panel5.Controls)
            {
                switch (control)
                {
                    case TextBox textBox:
                        textBox.Text = "";
                        break;
                }
            }
            foreach (Control control in panel6.Controls)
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
            PrinterHelper.PrintGroupBox(GropBox_Cont);
        }

        private void Serchbtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                {
                    string query = @"SELECT 
                                    c.ContractID, 
                                    c.ContractNumber,
                                    c.ContractType,
                                    c.RegistrationDate,
                                    p.Title AS TitleES,
                                    c.Modat,
                                    p.PropertyStatus,
                                    owner.FirstName + ' ' + owner.LastName AS OwnerName,
                                    customer.FirstName + ' ' + customer.LastName AS CustomerName,
                                    c.OwnerNationalCode,
                                    c.CustomerNationalCode,
                                    c.OwnerPhone,
                                    c.CustomerPhone,
                                    c.TotalAmount,
                                    c.AdvancePayment,
                                    c.PaymentMethod,
                                    c.StartDate,
                                    c.ContractStatus,
                                    c.Description
                                FROM Contracts c
                                INNER JOIN Properties p ON c.PropertyID = p.PropertyID
                                INNER JOIN Customers owner ON c.OwnerID = owner.CustomerID
                                INNER JOIN Customers customer ON c.CustomerID = customer.CustomerID
                                WHERE c.ContractNumber LIKE @SearchTerm OR 
                                      p.Title LIKE @SearchTerm OR
                                      owner.FirstName + ' ' + owner.LastName LIKE @SearchTerm OR
                                      customer.FirstName + ' ' + customer.LastName LIKE @SearchTerm";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + Serch_textb.Text + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                    dataGridView1.AutoResizeColumns();

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("هیچ قراردادی با مشخصات جستجو یافت نشد.", "اطلاع", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در جستجوی قراردادها: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                var row = dataGridView1.Rows[e.RowIndex];

                GropBox_Cont.Visible = true;
                panel1.Visible = true;



                txtContcod1.Text = row.Cells["OwnerNationalCode"].Value?.ToString() ?? "";
                txtContCod2.Text = row.Cells["CustomerNationalCode"].Value?.ToString() ?? "";
                txtContDiscr.Text = row.Cells["Description"].Value?.ToString() ?? "";
                txtContNum.Text = row.Cells["ContractNumber"].Value?.ToString() ?? "";
                txtContOw.Text = row.Cells["OwnerName"].Value?.ToString() ?? "";
                txtContOW2.Text = row.Cells["CustomerName"].Value?.ToString() ?? "";
                txtContOwtel1.Text = row.Cells["OwnerPhone"].Value?.ToString() ?? "";
                txtContOwtel2.Text = row.Cells["CustomerPhone"].Value?.ToString() ?? "";
                txtContPard.Text = row.Cells["TotalAmount"].Value?.ToString() ?? "";
                txtContPPard.Text = row.Cells["AdvancePayment"].Value?.ToString() ?? "";
                comContParTyp.Text = row.Cells["PaymentMethod"].Value?.ToString() ?? "";
                comContStatus.Text = row.Cells["ContractStatus"].Value?.ToString() ?? "";
                comContTyp.Text = row.Cells["ContractType"].Value?.ToString() ?? "";
                comEsStutus.Text = row.Cells["PropertyStatus"].Value?.ToString() ?? "";
                txtTitleES.Text = row.Cells["TitleEs"].Value?.ToString() ?? "";
                txtModat.Text = row.Cells["Modat"].Value?.ToString() ?? "";
                dtp_sabt.Value = Convert.ToDateTime(row.Cells["RegistrationDate"].Value?.ToString() ?? "");
                dtp_start.Value = Convert.ToDateTime(row.Cells["StartDate"].Value?.ToString() ?? "");
                comEsStutus.Text = row.Cells["PropertyStatus"].Value?.ToString() ?? "";
                currentContId = Convert.ToInt32(row.Cells["ContractID"].Value);



            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در بارگذاری اطلاعات: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private int GetPropertyId(string title, SqlConnection connection)
        {
            string query = $"SELECT PropertyID FROM Properties WHERE Title = '{title}'";
            SqlCommand cmd = new SqlCommand(query, connection);
            object result = cmd.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : -1;
        }
        private int GetCustomerId(string fullName, string nationalCode, SqlConnection connection)
        {
            string[] names = fullName.Split(' ');
            string firstName = names.Length > 0 ? names[0] : "";
            string lastName = names.Length > 1 ? names[1] : "";

            string query = $"SELECT CustomerID FROM Customers WHERE (FirstName = '{firstName}' AND LastName = '{lastName}') OR NationalCode = '{nationalCode}'";
            SqlCommand cmd = new SqlCommand(query, connection);
            object result = cmd.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : -1;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult Qo = MessageBox.Show("قبل از دخیر قرارداد\n حتمااااا باید فرم پرینت گرفته بشه\n و بعد امضای طرفین در اینجا ثبت بشه.\n\n آیا فرم پرینت گرفته شده و امضا شده؟", "هشدار", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (Qo == DialogResult.Yes)
            {
                if (string.IsNullOrEmpty(txtTitleES.Text) || string.IsNullOrEmpty(txtContOw.Text) ||
              string.IsNullOrEmpty(txtContOW2.Text) || string.IsNullOrEmpty(txtContPard.Text))
                {
                    MessageBox.Show("لطفاً فیلدهای ضروری را پر کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                    {
                        connection.Open();

                        // یافتن PropertyID بر اساس عنوان ملک
                        int propertyId = GetPropertyId(txtTitleES.Text, connection);
                        if (propertyId == -1)
                        {
                            MessageBox.Show("ملکی با این عنوان یافت نشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // یافتن OwnerID و CustomerID بر اساس نام و کد ملی
                        int ownerId = GetCustomerId(txtContOw.Text, txtContcod1.Text, connection);
                        int customerId = GetCustomerId(txtContOW2.Text, txtContCod2.Text, connection);

                        if (ownerId == -1 || customerId == -1)
                        {
                            MessageBox.Show("مشتری(های) وارد شده یافت نشدند.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        string query = $@"INSERT INTO Contracts 
                    (ContractType, PropertyID, OwnerID, CustomerID,
                     OwnerNationalCode, CustomerNationalCode, OwnerPhone, CustomerPhone,
                     TotalAmount, AdvancePayment, PaymentMethod, StartDate,
                     ContractStatus, Modat, Description, TitleES, PropertyStatus) 
                    VALUES 
                    ('{comContTyp.Text}', {propertyId}, {ownerId}, {customerId},
                     '{txtContcod1.Text}', '{txtContCod2.Text}', '{txtContOwtel1.Text}', '{txtContOwtel2.Text}',
                     {decimal.Parse(txtContPard.Text)}, {decimal.Parse(txtContPPard.Text)}, 
                     '{comContParTyp.Text}', '{dtp_start.Value:yyyy-MM-dd}',
                     '{comContStatus.Text}', {int.Parse(txtModat.Text)}, '{txtContDiscr.Text}', '{txtTitleES.Text}', '{comEsStutus.Text}')";

                        //string query = $"INSERT INTO Contracts (ContractType, PropertyID, OwnerID, CustomerID," +
                        //    $"OwnerNationalCode, CustomerNationalCode, OwnerPhone, CustomerPhone," +
                        //    $" TotalAmount, AdvancePayment, PaymentMethod, StartDate," +
                        //    $" ContractStatus, Modat, Description, TitleES, PropertyStatus) " +
                        //    $"VALUES ('{comContTyp.Text}', {propertyId}, {ownerId}, {customerId}," +
                        //    $" '{txtContcod1.Text}', '{txtContCod2.Text}', '{txtContOwtel1.Text}', '{txtContOwtel2.Text}'," +
                        //    $" {decimal.Parse(txtContPard.Text)}, {decimal.Parse(txtContPPard.Text)}, " +
                        //    $"'{comContParTyp.Text}', '{dtp_start.Value:yyyy-MM-dd}'," +
                        //    $" '{comContStatus.Text}', {int.Parse(txtModat.Text)}, '{txtContDiscr.Text}', '{txtTitleES.Text}', '{comEsStutus.Text}')";

                        SqlCommand cmd = new SqlCommand(query, connection);

                        

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("قرارداد با موفقیت ثبت شد.", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            SHOww();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطا در ثبت قرارداد: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("شرمنده از ذخیره اطلاعات معذوریم!", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnCLEAR_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void btnUP_Click(object sender, EventArgs e)
        {



            if (currentContId == -1)
            {
                MessageBox.Show("لطفاً ابتدا یک مشتری را انتخاب کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                {
                    connection.Open();
                    // یافتن PropertyID بر اساس عنوان ملک
                    int propertyId = GetPropertyId(txtTitleES.Text, connection);
                    if (propertyId == -1)
                    {
                        MessageBox.Show("ملکی با این عنوان یافت نشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // یافتن OwnerID و CustomerID بر اساس نام و کد ملی
                    int ownerId = GetCustomerId(txtContOw.Text, txtContcod1.Text, connection);
                    int customerId = GetCustomerId(txtContOW2.Text, txtContCod2.Text, connection);

                    if (ownerId == -1 || customerId == -1)
                    {
                        MessageBox.Show("مشتری(های) وارد شده یافت نشدند.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string query = $@"UPDATE Contracts SET 
                ContractType = '{comContTyp.Text}', 
                PropertyID = {propertyId}, 
                OwnerID = {ownerId}, 
                CustomerID = {customerId},
                OwnerNationalCode = '{txtContcod1.Text}', 
                CustomerNationalCode = '{txtContCod2.Text}', 
                OwnerPhone = '{txtContOwtel1.Text}', 
                CustomerPhone = '{txtContOwtel2.Text}',
                TotalAmount = {decimal.Parse(txtContPard.Text)}, 
                AdvancePayment = {decimal.Parse(txtContPPard.Text)},
                PaymentMethod = '{comContParTyp.Text}', 
                StartDate = '{dtp_start.Value:yyyy-MM-dd}',
                ContractStatus = '{comContStatus.Text}', 
                Modat = {int.Parse(txtModat.Text)}, 
                Description = '{txtContDiscr.Text}',
                TitleES = '{txtTitleES.Text}',
                PropertyStatus = '{comEsStutus.Text}'
                WHERE ContractID = {currentContId}";

                    SqlCommand cmd = new SqlCommand(query, connection);

                   
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("قرارداد با موفقیت ویرایش شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        SHOww();
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("خطا در بارگذاری داده‌ها: " + ex.Message, "خطا",MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void btnDEL_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
                {

                    string query = $"DELETE FROM Contracts WHERE " +
                        $"ContractID = {currentContId} AND ContractNumber='{txtContNum.Text}';";
                    SqlCommand cmd = new SqlCommand(query, connection);

                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("قرارداد با موفقیت حذف شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        SHOww();
                    }
                    else
                    {
                        MessageBox.Show("قرارداد با این مشخصات یافت نشد", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
}

