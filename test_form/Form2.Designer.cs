namespace test_form
{
    partial class Form2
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
            txt_Nhan1Den2 = new Label();
            SuspendLayout();
            // 
            // txt_Nhan1Den2
            // 
            txt_Nhan1Den2.AutoSize = true;
            txt_Nhan1Den2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 163);
            txt_Nhan1Den2.ForeColor = SystemColors.MenuHighlight;
            txt_Nhan1Den2.Location = new Point(312, 177);
            txt_Nhan1Den2.Name = "txt_Nhan1Den2";
            txt_Nhan1Den2.Size = new Size(160, 46);
            txt_Nhan1Den2.TabIndex = 0;
            txt_Nhan1Den2.Text = "Tin nhắn";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txt_Nhan1Den2);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txt_Nhan1Den2;
    }
}