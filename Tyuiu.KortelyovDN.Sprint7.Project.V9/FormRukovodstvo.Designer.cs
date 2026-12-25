namespace Tyuiu.KortelyovDN.Sprint7.Project.V9
{
    partial class FormRukovodstvo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRukovodstvo));
            textBoxRukovodstvo_KDN = new TextBox();
            pictureBoxZnakVoprosa_KDN = new PictureBox();
            buttonRukovodstvoOk_KDN = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxZnakVoprosa_KDN).BeginInit();
            SuspendLayout();
            // 
            // textBoxRukovodstvo_KDN
            // 
            textBoxRukovodstvo_KDN.BorderStyle = BorderStyle.None;
            textBoxRukovodstvo_KDN.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxRukovodstvo_KDN.Location = new Point(12, 59);
            textBoxRukovodstvo_KDN.Multiline = true;
            textBoxRukovodstvo_KDN.Name = "textBoxRukovodstvo_KDN";
            textBoxRukovodstvo_KDN.ReadOnly = true;
            textBoxRukovodstvo_KDN.Size = new Size(646, 300);
            textBoxRukovodstvo_KDN.TabIndex = 0;
            textBoxRukovodstvo_KDN.Text = resources.GetString("textBoxRukovodstvo_KDN.Text");
            // 
            // pictureBoxZnakVoprosa_KDN
            // 
            pictureBoxZnakVoprosa_KDN.Image = (Image)resources.GetObject("pictureBoxZnakVoprosa_KDN.Image");
            pictureBoxZnakVoprosa_KDN.Location = new Point(12, 11);
            pictureBoxZnakVoprosa_KDN.Name = "pictureBoxZnakVoprosa_KDN";
            pictureBoxZnakVoprosa_KDN.Size = new Size(51, 52);
            pictureBoxZnakVoprosa_KDN.TabIndex = 1;
            pictureBoxZnakVoprosa_KDN.TabStop = false;
            // 
            // buttonRukovodstvoOk_KDN
            // 
            buttonRukovodstvoOk_KDN.Location = new Point(548, 375);
            buttonRukovodstvoOk_KDN.Name = "buttonRukovodstvoOk_KDN";
            buttonRukovodstvoOk_KDN.Size = new Size(94, 29);
            buttonRukovodstvoOk_KDN.TabIndex = 2;
            buttonRukovodstvoOk_KDN.Text = "ОК";
            buttonRukovodstvoOk_KDN.UseVisualStyleBackColor = true;
            buttonRukovodstvoOk_KDN.Click += buttonRukovodstvoOk_KDN_Click;
            // 
            // FormRukovodstvo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(687, 428);
            Controls.Add(buttonRukovodstvoOk_KDN);
            Controls.Add(pictureBoxZnakVoprosa_KDN);
            Controls.Add(textBoxRukovodstvo_KDN);
            Name = "FormRukovodstvo";
            Text = "Руководство пользователя";
            ((System.ComponentModel.ISupportInitialize)pictureBoxZnakVoprosa_KDN).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxRukovodstvo_KDN;
        private PictureBox pictureBoxZnakVoprosa_KDN;
        private Button buttonRukovodstvoOk_KDN;
    }
}