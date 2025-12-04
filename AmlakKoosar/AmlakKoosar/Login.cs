using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using DataLayer;



namespace AmlakKoosar
{
    public partial class Login : Form
    {
       
        public Login()
        {
            InitializeComponent();

           
            helpProvider1.SetHelpString(txtUsername ,"Enter your UserName:" );
            helpProvider1.SetHelpString(txtPassword,"Enter your password:" );
           
        }
        //متد برای کد تراری برای هر سه نقش
        void ShowMassageLogin()
        {

            DialogResult Q = MessageBox.Show("ورود با موفقیت انجام شد \n\t خوش امدید ", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Hide();
        }

      
        private void button1_Click(object sender, EventArgs e)
        {
            //بررسی پر بودن فیلدها
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("لطفاً نام کاربری و رمز عبور را وارد کنید");
                return;
            }

            using (SqlConnection connection = new SqlConnection(DataBaseCounstant.connectionString))
            {
                try
                {
                    connection.Open();

                    string query = $"SELECT Role FROM UsersLog WHERE Username= '{txtUsername.Text}' AND Password= '{txtPassword.Text}'";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {

                        //بررسی نتیجه
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {

                            // دریافت نقش کاربر
                            string role = result.ToString();
                            switch (role)
                            {
                                case "Agent":
                                    Main_menu_Agent Safe_ASLI = new Main_menu_Agent();
                                    Safe_ASLI.Show();
                                    ShowMassageLogin();
                                    break;
                                case "Admin":
                                   
                                    Main_menu_admin admin_formm = new Main_menu_admin();
                                    admin_formm.Show();
                                    ShowMassageLogin();
                                    break;
                                case"Operator":
                                    Main_menu_Op opr_formm = new Main_menu_Op();
                                    opr_formm.Show();
                                    ShowMassageLogin();
                                    break;
                                default:
                                    MessageBox.Show("نقش کاربر نامشخص است", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    break;
                            }


                        }
                        else
                            MessageBox.Show("نام کاربری یا رمز عبور اشتباه است", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطا در ارتباط با سیستم: " + ex.Message);
                }

            }


            //SqlConnection connection = new SqlConnection(SQL.get_connection());

                //connection.Open();

                //SqlCommand cmd = new SqlCommand();
                //cmd.Connection = connection;
                //cmd.CommandText = "select * from tbl_user where userName ='" + textBox1.Text + "' and pass = '" + textBox2.Text + "'";
                //SqlDataReader datareader = cmd.ExecuteReader();

                //Main_menu Safe_ASLI = new Main_menu();

                //if (datareader.HasRows)
                //{
                //    DialogResult Q = MessageBox.Show("ورود با موفقیت انجام شد \n\t خوش امدید ", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    Safe_ASLI.Show();
                //    this.Hide();
                //}
                //else
                //    MessageBox.Show("ورود با مشکل مواجه شد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);


                //connection.Close();
        }
    }
}
