using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AmlakKoosar._admin_form;

namespace AmlakKoosar
{
    public partial class Main_menu_admin : Form
    {
        public Main_menu_admin()
        {
            InitializeComponent();
        }

        private void Main_menu_admin_FormClosing(object sender, FormClosingEventArgs e)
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

        private void بازکردنصفحهToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
        }

        private void خروجToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Main_menu_admin_Resize(object sender, EventArgs e)
        {
            if (FormWindowState.Minimized == this.WindowState)
            {
                Hide();
            }
        }
       
        private void مدیریتکاربرانToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UsersForm usersForm = new UsersForm();
            usersForm.Show();
            usersForm.MdiParent = this;
        }
       
        private void مدیریتاملاکToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EstateForm estateForm = new EstateForm();
            estateForm.Show();
            estateForm.MdiParent = this;
        }
       
        private void مدیریتقراردادهاToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Contract contract_form = new Contract();
            contract_form.Show();
            contract_form.MdiParent = this;
        }

        
        private void گزارشاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReportForm ReportForm = new ReportForm();
            ReportForm.Show();
            ReportForm.MdiParent = this;
        }
    }
}
