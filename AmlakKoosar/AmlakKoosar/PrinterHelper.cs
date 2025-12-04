using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AmlakKoosar
{
    public static class PrinterHelper
    {
        public static void PrintDataGridView(DataGridView dgv)
        {
           
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (sender, e) =>
            {
                // ایجاد تصویر از گریدویو
                Bitmap bmp = new Bitmap(dgv.Width, dgv.Height);
                dgv.DrawToBitmap(bmp, new Rectangle(0, 0, dgv.Width, dgv.Height));

                // محاسبه اندازه مناسب برای چاپ
                float scale = Math.Min(
                    e.MarginBounds.Width / bmp.Width,
                    e.MarginBounds.Height / bmp.Height
                );

                // رسم تصویر
                e.Graphics.DrawImage(bmp,
                    e.MarginBounds.Left,
                    e.MarginBounds.Top,
                    bmp.Width * scale,
                    bmp.Height * scale);
            };

            PrintPreviewDialog ppd = new PrintPreviewDialog();
            ppd.Document = pd;
            ppd.ShowDialog();
        }

        public static void PrintGroupBox(GroupBox gb)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (sender, e) =>
            {
                Font titleFont = new Font("Tahoma", 14, FontStyle.Bold);
                Font contentFont = new Font("Tahoma", 12);

                float yPos = e.MarginBounds.Top;

                // چاپ عنوان گروه‌باکس
                e.Graphics.DrawString(gb.Text, titleFont, Brushes.Black,
                    e.MarginBounds.Right, yPos);
                yPos += 40;

                // چاپ محتوای کنترل‌ها
                foreach (Control control in gb.Controls)
                {
                    string text = $"{control.Name}: {control.Text}";
                    e.Graphics.DrawString(text, contentFont, Brushes.Black,
                        e.MarginBounds.Right, yPos);
                    yPos += 30;
                }
            };

            PrintPreviewDialog ppd = new PrintPreviewDialog();
            ppd.Document = pd;
            ppd.ShowDialog();
        }
    }
}
