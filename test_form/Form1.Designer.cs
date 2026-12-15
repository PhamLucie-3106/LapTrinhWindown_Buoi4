namespace test_form
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txt_Gui1Den2 = new TextBox();
            btn_Gui1Den2 = new Button();
            SuspendLayout();
            // 
            // txt_Gui1Den2
            // 
            txt_Gui1Den2.Location = new Point(201, 151);
            txt_Gui1Den2.Name = "txt_Gui1Den2";
            txt_Gui1Den2.Size = new Size(369, 27);
            txt_Gui1Den2.TabIndex = 0;
            // 
            // btn_Gui1Den2
            // 
            btn_Gui1Den2.Location = new Point(316, 238);
            btn_Gui1Den2.Name = "btn_Gui1Den2";
            btn_Gui1Den2.Size = new Size(153, 29);
            btn_Gui1Den2.TabIndex = 1;
            btn_Gui1Den2.Text = "Gửi sang Form2";
            btn_Gui1Den2.UseVisualStyleBackColor = true;
            btn_Gui1Den2.Click += btn_Gui1Den2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_Gui1Den2);
            Controls.Add(txt_Gui1Den2);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_Gui1Den2;
        private Button btn_Gui1Den2;
    }
}
