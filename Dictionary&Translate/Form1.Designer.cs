namespace Dictionary_Translate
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btn_translate = new Button();
            rchtext_output = new RichTextBox();
            txt_input = new TextBox();
            cmb_output = new ComboBox();
            tabPage2 = new TabPage();
            rchtext_dicoutput = new RichTextBox();
            btn_search = new Button();
            txt_wordinput = new TextBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 450);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btn_translate);
            tabPage1.Controls.Add(rchtext_output);
            tabPage1.Controls.Add(txt_input);
            tabPage1.Controls.Add(cmb_output);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(792, 417);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Translate";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // btn_translate
            // 
            btn_translate.Location = new Point(239, 322);
            btn_translate.Name = "btn_translate";
            btn_translate.Size = new Size(94, 29);
            btn_translate.TabIndex = 4;
            btn_translate.Text = "Translate";
            btn_translate.UseVisualStyleBackColor = true;
            btn_translate.Click += btn_translate_Click;
            // 
            // rchtext_output
            // 
            rchtext_output.Location = new Point(348, 104);
            rchtext_output.Name = "rchtext_output";
            rchtext_output.ReadOnly = true;
            rchtext_output.Size = new Size(223, 192);
            rchtext_output.TabIndex = 3;
            rchtext_output.Text = "";
            // 
            // txt_input
            // 
            txt_input.Location = new Point(43, 104);
            txt_input.Multiline = true;
            txt_input.Name = "txt_input";
            txt_input.Size = new Size(204, 192);
            txt_input.TabIndex = 2;
            // 
            // cmb_output
            // 
            cmb_output.FormattingEnabled = true;
            cmb_output.Items.AddRange(new object[] { "İngilizce", "Türkçe", "Fransızca", "Almanca", "İtalyanca", "İspanyolca" });
            cmb_output.Location = new Point(196, 33);
            cmb_output.Name = "cmb_output";
            cmb_output.Size = new Size(233, 28);
            cmb_output.TabIndex = 1;
            cmb_output.Text = "Please Select Your Language";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(rchtext_dicoutput);
            tabPage2.Controls.Add(btn_search);
            tabPage2.Controls.Add(txt_wordinput);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 417);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Dictionary";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // rchtext_dicoutput
            // 
            rchtext_dicoutput.Location = new Point(66, 117);
            rchtext_dicoutput.Name = "rchtext_dicoutput";
            rchtext_dicoutput.ReadOnly = true;
            rchtext_dicoutput.Size = new Size(486, 175);
            rchtext_dicoutput.TabIndex = 2;
            rchtext_dicoutput.Text = "";
            // 
            // btn_search
            // 
            btn_search.Location = new Point(443, 43);
            btn_search.Name = "btn_search";
            btn_search.Size = new Size(109, 29);
            btn_search.TabIndex = 1;
            btn_search.Text = "Search";
            btn_search.UseVisualStyleBackColor = true;
            btn_search.Click += btn_search_Click;
            // 
            // txt_wordinput
            // 
            txt_wordinput.Location = new Point(66, 45);
            txt_wordinput.Name = "txt_wordinput";
            txt_wordinput.Size = new Size(329, 27);
            txt_wordinput.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Button btn_translate;
        private RichTextBox rchtext_output;
        private TextBox txt_input;
        private ComboBox cmb_output;
        private RichTextBox rchtext_dicoutput;
        private Button btn_search;
        private TextBox txt_wordinput;
    }
}
