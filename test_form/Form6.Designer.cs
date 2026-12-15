namespace test_form
{
    partial class Form6
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txt_MSNV = new TextBox();
            txt_TENNV = new TextBox();
            txt_LUONGCB = new TextBox();
            btn_DongY = new Button();
            btn_BoQua = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(52, 31);
            label1.Name = "label1";
            label1.Size = new Size(53, 20);
            label1.TabIndex = 0;
            label1.Text = "MSNV:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(52, 70);
            label2.Name = "label2";
            label2.Size = new Size(102, 20);
            label2.TabIndex = 1;
            label2.Text = "Tên nhân viên:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(52, 108);
            label3.Name = "label3";
            label3.Size = new Size(110, 20);
            label3.TabIndex = 2;
            label3.Text = "Lương căn bản:";
            // 
            // txt_MSNV
            // 
            txt_MSNV.Location = new Point(160, 24);
            txt_MSNV.Name = "txt_MSNV";
            txt_MSNV.Size = new Size(214, 27);
            txt_MSNV.TabIndex = 3;
            // 
            // txt_TENNV
            // 
            txt_TENNV.Location = new Point(160, 63);
            txt_TENNV.Name = "txt_TENNV";
            txt_TENNV.Size = new Size(214, 27);
            txt_TENNV.TabIndex = 4;
            // 
            // txt_LUONGCB
            // 
            txt_LUONGCB.Location = new Point(160, 105);
            txt_LUONGCB.Name = "txt_LUONGCB";
            txt_LUONGCB.Size = new Size(214, 27);
            txt_LUONGCB.TabIndex = 5;
            // 
            // btn_DongY
            // 
            btn_DongY.Location = new Point(52, 157);
            btn_DongY.Name = "btn_DongY";
            btn_DongY.Size = new Size(94, 29);
            btn_DongY.TabIndex = 6;
            btn_DongY.Text = "Đồng ý";
            btn_DongY.UseVisualStyleBackColor = true;
            btn_DongY.Click += btn_DongY_Click;
            // 
            // btn_BoQua
            // 
            btn_BoQua.Location = new Point(280, 157);
            btn_BoQua.Name = "btn_BoQua";
            btn_BoQua.Size = new Size(94, 29);
            btn_BoQua.TabIndex = 7;
            btn_BoQua.Text = "Bỏ qua";
            btn_BoQua.UseVisualStyleBackColor = true;
            btn_BoQua.Click += btn_BoQua_Click;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(436, 228);
            Controls.Add(btn_BoQua);
            Controls.Add(btn_DongY);
            Controls.Add(txt_LUONGCB);
            Controls.Add(txt_TENNV);
            Controls.Add(txt_MSNV);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form6";
            Text = "Nhân viên";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txt_MSNV;
        private TextBox txt_TENNV;
        private TextBox txt_LUONGCB;
        private Button btn_DongY;
        private Button btn_BoQua;
    }
}