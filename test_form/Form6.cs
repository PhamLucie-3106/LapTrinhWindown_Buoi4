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
    public partial class Form6 : Form
    {
        public string MSNV { get; set; }
        public string TENNV { get; set; }
        public string LUONGCB { get; set; }


        public Form6(string msnv, string tennv, string luongcb) : this()
        {
            txt_MSNV.Text = msnv;
            txt_TENNV.Text = tennv;
            txt_LUONGCB.Text = luongcb;
        }


        public Form6()
        {
            InitializeComponent();
        }

        private void btn_DongY_Click(object sender, EventArgs e)
        {
            MSNV = txt_MSNV.Text;
            TENNV = txt_TENNV.Text;
            LUONGCB = txt_LUONGCB.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btn_BoQua_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
