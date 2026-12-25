namespace Tyuiu.KortelyovDN.Sprint6.Task7.V14
{
    partial class FormAbout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            pictureBoxAva_KDN = new PictureBox();
            textBox_KDN = new TextBox();
            buttonOK_KDN = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAva_KDN).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxAva_KDN
            // 
            pictureBoxAva_KDN.Image = (Image)resources.GetObject("pictureBoxAva_KDN.Image");
            pictureBoxAva_KDN.Location = new Point(12, 46);
            pictureBoxAva_KDN.Name = "pictureBoxAva_KDN";
            pictureBoxAva_KDN.Size = new Size(139, 190);
            pictureBoxAva_KDN.TabIndex = 1;
            pictureBoxAva_KDN.TabStop = false;
            // 
            // textBox_KDN
            // 
            textBox_KDN.BackColor = Color.WhiteSmoke;
            textBox_KDN.BorderStyle = BorderStyle.None;
            textBox_KDN.Location = new Point(200, 47);
            textBox_KDN.Multiline = true;
            textBox_KDN.Name = "textBox_KDN";
            textBox_KDN.ReadOnly = true;
            textBox_KDN.Size = new Size(341, 189);
            textBox_KDN.TabIndex = 2;
            textBox_KDN.Text = "Разработчик: Кортелёв Д.Н.\r\nгруппа ПИНб-26-1\r\n\r\nПрограмма разработана в рамках изучения \r\nязыка С#\r\n\r\nТюменский индустриальный университет (с) 2026\r\nИнститут математики и цифровых технологий\r\n\r\n";
            // 
            // buttonOK_KDN
            // 
            buttonOK_KDN.BackColor = SystemColors.ControlLight;
            buttonOK_KDN.Font = new Font("Constantia", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonOK_KDN.Location = new Point(447, 254);
            buttonOK_KDN.Name = "buttonOK_KDN";
            buttonOK_KDN.Size = new Size(94, 29);
            buttonOK_KDN.TabIndex = 3;
            buttonOK_KDN.Text = "OK";
            buttonOK_KDN.UseVisualStyleBackColor = false;
            buttonOK_KDN.Click += buttonOK_KDN_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(575, 295);
            Controls.Add(buttonOK_KDN);
            Controls.Add(textBox_KDN);
            Controls.Add(pictureBoxAva_KDN);
            Name = "FormAbout";
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxAva_KDN).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxAva_KDN;
        private TextBox textBox_KDN;
        private Button buttonOK_KDN;
    }
}