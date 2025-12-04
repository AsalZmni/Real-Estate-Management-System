using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AmlakKoosar
{
    public partial class Main_menu_Agent : Form
    {
        public Main_menu_Agent()
        {
            InitializeComponent();
        }

        private void Form2_Resize(object sender, EventArgs e)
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
       
        
        

        private void خروجToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DialogResult qo = MessageBox.Show("ایا از خروج اطمینان دارید؟", "سوال", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (qo == DialogResult.OK)
            {
                Application.Exit();
            }
            else
            { 
                this.Show();
            }
        }

        private void Main_menu_FormClosing(object sender, FormClosingEventArgs e)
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
        
        private void مدیریتمشتریانToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Clients_Form clients_Form = new Clients_Form();
            clients_Form.Show();
            clients_Form.MdiParent = this;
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
