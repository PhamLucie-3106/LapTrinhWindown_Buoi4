namespace test_form
{
    partial class Form5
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
            btn_Them = new Button();
            btn_Sua = new Button();
            btn_Xoa = new Button();
            btn_Dong = new Button();
            dataGV = new DataGridView();
            txt_msnv = new DataGridViewTextBoxColumn();
            txt_tennv = new DataGridViewTextBoxColumn();
            txt_luongcb = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGV).BeginInit();
            SuspendLayout();
            // 
            // btn_Them
            // 
            btn_Them.Location = new Point(449, 11);
            btn_Them.Name = "btn_Them";
            btn_Them.Size = new Size(196, 29);
            btn_Them.TabIndex = 1;
            btn_Them.Text = "Thêm";
            btn_Them.UseVisualStyleBackColor = true;
            btn_Them.Click += btn_Them_Click;
            // 
            // btn_Sua
            // 
            btn_Sua.Location = new Point(449, 46);
            btn_Sua.Name = "btn_Sua";
            btn_Sua.Size = new Size(196, 29);
            btn_Sua.TabIndex = 2;
            btn_Sua.Text = "Sửa";
            btn_Sua.UseVisualStyleBackColor = true;
            btn_Sua.Click += btn_Sua_Click;
            // 
            // btn_Xoa
            // 
            btn_Xoa.Location = new Point(449, 81);
            btn_Xoa.Name = "btn_Xoa";
            btn_Xoa.Size = new Size(196, 29);
            btn_Xoa.TabIndex = 3;
            btn_Xoa.Text = "Xoá";
            btn_Xoa.UseVisualStyleBackColor = true;
            btn_Xoa.Click += btn_Xoa_Click;
            // 
            // btn_Dong
            // 
            btn_Dong.Location = new Point(449, 116);
            btn_Dong.Name = "btn_Dong";
            btn_Dong.Size = new Size(196, 29);
            btn_Dong.TabIndex = 4;
            btn_Dong.Text = "Đóng";
            btn_Dong.UseVisualStyleBackColor = true;
            btn_Dong.Click += btn_Dong_Click;
            // 
            // dataGV
            // 
            dataGV.BackgroundColor = SystemColors.ButtonHighlight;
            dataGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGV.Columns.AddRange(new DataGridViewColumn[] { txt_msnv, txt_tennv, txt_luongcb });
            dataGV.Location = new Point(16, 12);
            dataGV.Name = "dataGV";
            dataGV.RowHeadersWidth = 51;
            dataGV.Size = new Size(427, 426);
            dataGV.TabIndex = 5;
            // 
            // txt_msnv
            // 
            txt_msnv.HeaderText = "MSNV";
            txt_msnv.MinimumWidth = 6;
            txt_msnv.Name = "txt_msnv";
            txt_msnv.Width = 125;
            // 
            // txt_tennv
            // 
            txt_tennv.HeaderText = "Tên NV";
            txt_tennv.MinimumWidth = 6;
            txt_tennv.Name = "txt_tennv";
            txt_tennv.Width = 125;
            // 
            // txt_luongcb
            // 
            txt_luongcb.HeaderText = "Lương CB";
            txt_luongcb.MinimumWidth = 6;
            txt_luongcb.Name = "txt_luongcb";
            txt_luongcb.Width = 125;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(653, 450);
            Controls.Add(dataGV);
            Controls.Add(btn_Dong);
            Controls.Add(btn_Xoa);
            Controls.Add(btn_Sua);
            Controls.Add(btn_Them);
            Name = "Form5";
            Text = "List View";
            ((System.ComponentModel.ISupportInitialize)dataGV).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button btn_Them;
        private Button btn_Sua;
        private Button btn_Xoa;
        private Button btn_Dong;
        private DataGridView dataGV;
        private DataGridViewTextBoxColumn txt_msnv;
        private DataGridViewTextBoxColumn txt_tennv;
        private DataGridViewTextBoxColumn txt_luongcb;
    }
}