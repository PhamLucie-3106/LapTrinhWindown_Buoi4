using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test_form
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            Form6 frm6 = new Form6();
            if (frm6.ShowDialog() == DialogResult.OK)
            {
                dataGV.Rows.Add(frm6.MSNV, frm6.TENNV, frm6.LUONGCB);
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (dataGV.CurrentRow != null)
            {
                DataGridViewRow row = dataGV.CurrentRow;
                string msnv = row.Cells[0].Value?.ToString();
                string tenNV = row.Cells[1].Value?.ToString();
                string luongCB = row.Cells[2].Value?.ToString();

                Form6 frm6 = new Form6(msnv, tenNV, luongCB);
                if (frm6.ShowDialog() == DialogResult.OK)
                {
                    row.Cells[0].Value = frm6.MSNV;
                    row.Cells[1].Value = frm6.TENNV;
                    row.Cells[2].Value = frm6.LUONGCB;
                }
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dataGV.CurrentRow != null)
            {
                dataGV.Rows.Remove(dataGV.CurrentRow);
            }
        }

        private void btn_Dong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
