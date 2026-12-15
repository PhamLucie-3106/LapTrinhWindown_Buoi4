namespace test_form
{
    public partial class Form1 : Form
    {
        public delegate void delPassData(TextBox text);
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Gui1Den2_Click(object sender, System.EventArgs e)
        {
            Form2 form2 = new Form2();
            delPassData del = new delPassData(form2.funData);
            del(this.txt_Gui1Den2);
            form2.Show();
        }
    }
}
