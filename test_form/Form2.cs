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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        public void funData(TextBox txt_Gui1Den2)
        {
            txt_Nhan1Den2.Text = txt_Gui1Den2.Text;
        }
    }
}
