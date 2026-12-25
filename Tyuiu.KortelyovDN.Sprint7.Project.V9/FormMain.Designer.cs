namespace Tyuiu.KortelyovDN.Sprint7.Project.V9
{
    partial class Form_KDN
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_KDN));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            buttonSpravka_KDN = new Button();
            buttonOpen_KDN = new Button();
            groupBox1 = new GroupBox();
            buttonRuk_KDN = new Button();
            buttonSave_KDN = new Button();
            buttonGraphic_KDN = new Button();
            groupBox2 = new GroupBox();
            buttonData_KDN = new Button();
            textBoxStatistika_KDN = new TextBox();
            buttonEdit_KDN = new Button();
            textBoxEdit_KDN = new TextBox();
            checkedListBoxFilter_KDN = new CheckedListBox();
            textBoxFilter_KDN = new TextBox();
            comboBoxSortirovka_KDN = new ComboBox();
            buttonSortirovkaUp_KDN = new Button();
            buttonSortirovkaDown_KDN = new Button();
            textBoxSoritovka_KDN = new TextBox();
            buttonPoisk_KDN = new Button();
            textBoxPoisk1_KDN = new TextBox();
            textBoxPoisk_KDN = new TextBox();
            groupBoxStatistika_KDN = new GroupBox();
            chartGraphic_KDN = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dataGridViewTablica_KDN = new DataGridView();
            openFileDialog_KDN = new OpenFileDialog();
            saveFileDialog_KDN = new SaveFileDialog();
            toolTip_KDN = new ToolTip(components);
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBoxStatistika_KDN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartGraphic_KDN).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTablica_KDN).BeginInit();
            SuspendLayout();
            // 
            // buttonSpravka_KDN
            // 
            buttonSpravka_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            buttonSpravka_KDN.Location = new Point(6, 16);
            buttonSpravka_KDN.Name = "buttonSpravka_KDN";
            buttonSpravka_KDN.Size = new Size(104, 35);
            buttonSpravka_KDN.TabIndex = 0;
            buttonSpravka_KDN.Text = "Справка";
            buttonSpravka_KDN.UseVisualStyleBackColor = true;
            buttonSpravka_KDN.Click += buttonSpravka_KDN_Click;
            // 
            // buttonOpen_KDN
            // 
            buttonOpen_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            buttonOpen_KDN.BackColor = SystemColors.Control;
            buttonOpen_KDN.ForeColor = SystemColors.ControlText;
            buttonOpen_KDN.Image = (Image)resources.GetObject("buttonOpen_KDN.Image");
            buttonOpen_KDN.ImageAlign = ContentAlignment.MiddleLeft;
            buttonOpen_KDN.Location = new Point(6, 57);
            buttonOpen_KDN.Name = "buttonOpen_KDN";
            buttonOpen_KDN.Size = new Size(104, 39);
            buttonOpen_KDN.TabIndex = 1;
            buttonOpen_KDN.Text = "Открыть";
            buttonOpen_KDN.TextAlign = ContentAlignment.MiddleRight;
            buttonOpen_KDN.UseVisualStyleBackColor = false;
            buttonOpen_KDN.Click += buttonOpen_KDN_Click;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(buttonRuk_KDN);
            groupBox1.Controls.Add(buttonSave_KDN);
            groupBox1.Controls.Add(buttonSpravka_KDN);
            groupBox1.Controls.Add(buttonOpen_KDN);
            groupBox1.Location = new Point(12, -4);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1878, 103);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            // 
            // buttonRuk_KDN
            // 
            buttonRuk_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            buttonRuk_KDN.Location = new Point(116, 16);
            buttonRuk_KDN.Name = "buttonRuk_KDN";
            buttonRuk_KDN.Size = new Size(120, 35);
            buttonRuk_KDN.TabIndex = 3;
            buttonRuk_KDN.Text = "Помощь";
            buttonRuk_KDN.UseVisualStyleBackColor = true;
            // 
            // buttonSave_KDN
            // 
            buttonSave_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            buttonSave_KDN.BackColor = SystemColors.Control;
            buttonSave_KDN.ForeColor = SystemColors.ControlText;
            buttonSave_KDN.Image = (Image)resources.GetObject("buttonSave_KDN.Image");
            buttonSave_KDN.ImageAlign = ContentAlignment.MiddleLeft;
            buttonSave_KDN.Location = new Point(116, 57);
            buttonSave_KDN.Name = "buttonSave_KDN";
            buttonSave_KDN.Size = new Size(120, 39);
            buttonSave_KDN.TabIndex = 2;
            buttonSave_KDN.Text = "Сохранить";
            buttonSave_KDN.TextAlign = ContentAlignment.MiddleRight;
            buttonSave_KDN.UseVisualStyleBackColor = false;
            buttonSave_KDN.Click += buttonSave_KDN_Click;
            // 
            // buttonGraphic_KDN
            // 
            buttonGraphic_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonGraphic_KDN.BackColor = SystemColors.Control;
            buttonGraphic_KDN.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonGraphic_KDN.ForeColor = SystemColors.ControlText;
            buttonGraphic_KDN.Image = (Image)resources.GetObject("buttonGraphic_KDN.Image");
            buttonGraphic_KDN.ImageAlign = ContentAlignment.MiddleLeft;
            buttonGraphic_KDN.Location = new Point(1055, 54);
            buttonGraphic_KDN.Name = "buttonGraphic_KDN";
            buttonGraphic_KDN.Size = new Size(117, 62);
            buttonGraphic_KDN.TabIndex = 3;
            buttonGraphic_KDN.Text = "График";
            buttonGraphic_KDN.TextAlign = ContentAlignment.MiddleRight;
            buttonGraphic_KDN.UseVisualStyleBackColor = false;
            buttonGraphic_KDN.Click += buttonGraphic_KDN_Click;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(buttonData_KDN);
            groupBox2.Controls.Add(textBoxStatistika_KDN);
            groupBox2.Controls.Add(buttonGraphic_KDN);
            groupBox2.Controls.Add(buttonEdit_KDN);
            groupBox2.Controls.Add(textBoxEdit_KDN);
            groupBox2.Controls.Add(checkedListBoxFilter_KDN);
            groupBox2.Controls.Add(textBoxFilter_KDN);
            groupBox2.Controls.Add(comboBoxSortirovka_KDN);
            groupBox2.Controls.Add(buttonSortirovkaUp_KDN);
            groupBox2.Controls.Add(buttonSortirovkaDown_KDN);
            groupBox2.Controls.Add(textBoxSoritovka_KDN);
            groupBox2.Controls.Add(buttonPoisk_KDN);
            groupBox2.Controls.Add(textBoxPoisk1_KDN);
            groupBox2.Controls.Add(textBoxPoisk_KDN);
            groupBox2.Location = new Point(12, 98);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1318, 152);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            // 
            // buttonData_KDN
            // 
            buttonData_KDN.BackColor = SystemColors.Control;
            buttonData_KDN.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonData_KDN.ForeColor = SystemColors.ControlText;
            buttonData_KDN.Image = (Image)resources.GetObject("buttonData_KDN.Image");
            buttonData_KDN.ImageAlign = ContentAlignment.MiddleLeft;
            buttonData_KDN.Location = new Point(1178, 54);
            buttonData_KDN.Name = "buttonData_KDN";
            buttonData_KDN.Size = new Size(131, 62);
            buttonData_KDN.TabIndex = 14;
            buttonData_KDN.Text = "Данные";
            buttonData_KDN.TextAlign = ContentAlignment.MiddleRight;
            buttonData_KDN.UseVisualStyleBackColor = false;
            buttonData_KDN.Click += buttonData_KDN_Click;
            // 
            // textBoxStatistika_KDN
            // 
            textBoxStatistika_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxStatistika_KDN.BorderStyle = BorderStyle.None;
            textBoxStatistika_KDN.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxStatistika_KDN.Location = new Point(1055, 26);
            textBoxStatistika_KDN.Multiline = true;
            textBoxStatistika_KDN.Name = "textBoxStatistika_KDN";
            textBoxStatistika_KDN.ReadOnly = true;
            textBoxStatistika_KDN.Size = new Size(162, 30);
            textBoxStatistika_KDN.TabIndex = 13;
            textBoxStatistika_KDN.Text = "Статистика:";
            // 
            // buttonEdit_KDN
            // 
            buttonEdit_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonEdit_KDN.BackColor = SystemColors.Control;
            buttonEdit_KDN.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonEdit_KDN.ForeColor = SystemColors.ControlText;
            buttonEdit_KDN.Image = (Image)resources.GetObject("buttonEdit_KDN.Image");
            buttonEdit_KDN.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEdit_KDN.Location = new Point(840, 54);
            buttonEdit_KDN.Name = "buttonEdit_KDN";
            buttonEdit_KDN.Size = new Size(170, 64);
            buttonEdit_KDN.TabIndex = 12;
            buttonEdit_KDN.Text = "Редактировать";
            buttonEdit_KDN.TextAlign = ContentAlignment.MiddleRight;
            buttonEdit_KDN.UseVisualStyleBackColor = false;
            buttonEdit_KDN.Click += buttonEdit_KDN_Click;
            // 
            // textBoxEdit_KDN
            // 
            textBoxEdit_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxEdit_KDN.BorderStyle = BorderStyle.None;
            textBoxEdit_KDN.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxEdit_KDN.Location = new Point(840, 26);
            textBoxEdit_KDN.Multiline = true;
            textBoxEdit_KDN.Name = "textBoxEdit_KDN";
            textBoxEdit_KDN.ReadOnly = true;
            textBoxEdit_KDN.Size = new Size(162, 31);
            textBoxEdit_KDN.TabIndex = 11;
            textBoxEdit_KDN.Text = "Форматирование:";
            // 
            // checkedListBoxFilter_KDN
            // 
            checkedListBoxFilter_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            checkedListBoxFilter_KDN.FormattingEnabled = true;
            checkedListBoxFilter_KDN.Items.AddRange(new object[] { "Код", "Дата", "Длительность", "Тема", "Стоимость", "Актёр", "Амплуа" });
            checkedListBoxFilter_KDN.Location = new Point(584, 26);
            checkedListBoxFilter_KDN.Name = "checkedListBoxFilter_KDN";
            checkedListBoxFilter_KDN.Size = new Size(221, 92);
            checkedListBoxFilter_KDN.TabIndex = 10;
            // 
            // textBoxFilter_KDN
            // 
            textBoxFilter_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxFilter_KDN.BorderStyle = BorderStyle.None;
            textBoxFilter_KDN.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxFilter_KDN.Location = new Point(504, 29);
            textBoxFilter_KDN.Multiline = true;
            textBoxFilter_KDN.Name = "textBoxFilter_KDN";
            textBoxFilter_KDN.ReadOnly = true;
            textBoxFilter_KDN.Size = new Size(74, 30);
            textBoxFilter_KDN.TabIndex = 9;
            textBoxFilter_KDN.Text = "Фильтр:";
            // 
            // comboBoxSortirovka_KDN
            // 
            comboBoxSortirovka_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxSortirovka_KDN.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 204);
            comboBoxSortirovka_KDN.FormattingEnabled = true;
            comboBoxSortirovka_KDN.Location = new Point(122, 77);
            comboBoxSortirovka_KDN.Name = "comboBoxSortirovka_KDN";
            comboBoxSortirovka_KDN.Size = new Size(220, 43);
            comboBoxSortirovka_KDN.TabIndex = 5;
            // 
            // buttonSortirovkaUp_KDN
            // 
            buttonSortirovkaUp_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            buttonSortirovkaUp_KDN.BackColor = SystemColors.Control;
            buttonSortirovkaUp_KDN.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSortirovkaUp_KDN.ForeColor = SystemColors.ControlText;
            buttonSortirovkaUp_KDN.ImageAlign = ContentAlignment.MiddleLeft;
            buttonSortirovkaUp_KDN.Location = new Point(405, 77);
            buttonSortirovkaUp_KDN.Name = "buttonSortirovkaUp_KDN";
            buttonSortirovkaUp_KDN.Size = new Size(51, 43);
            buttonSortirovkaUp_KDN.TabIndex = 8;
            buttonSortirovkaUp_KDN.Text = "По возр.";
            buttonSortirovkaUp_KDN.UseVisualStyleBackColor = false;
            buttonSortirovkaUp_KDN.Click += buttonSortirovkaUp_KDN_Click;
            // 
            // buttonSortirovkaDown_KDN
            // 
            buttonSortirovkaDown_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            buttonSortirovkaDown_KDN.BackColor = SystemColors.Control;
            buttonSortirovkaDown_KDN.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSortirovkaDown_KDN.ForeColor = SystemColors.ControlText;
            buttonSortirovkaDown_KDN.ImageAlign = ContentAlignment.MiddleLeft;
            buttonSortirovkaDown_KDN.Location = new Point(348, 77);
            buttonSortirovkaDown_KDN.Name = "buttonSortirovkaDown_KDN";
            buttonSortirovkaDown_KDN.Size = new Size(51, 43);
            buttonSortirovkaDown_KDN.TabIndex = 7;
            buttonSortirovkaDown_KDN.Text = "По убыв.";
            buttonSortirovkaDown_KDN.UseVisualStyleBackColor = false;
            buttonSortirovkaDown_KDN.Click += buttonSortirovkaDown_KDN_Click;
            // 
            // textBoxSoritovka_KDN
            // 
            textBoxSoritovka_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxSoritovka_KDN.BorderStyle = BorderStyle.None;
            textBoxSoritovka_KDN.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxSoritovka_KDN.Location = new Point(8, 88);
            textBoxSoritovka_KDN.Multiline = true;
            textBoxSoritovka_KDN.Name = "textBoxSoritovka_KDN";
            textBoxSoritovka_KDN.ReadOnly = true;
            textBoxSoritovka_KDN.Size = new Size(108, 41);
            textBoxSoritovka_KDN.TabIndex = 5;
            textBoxSoritovka_KDN.Text = "Сортировка:";
            // 
            // buttonPoisk_KDN
            // 
            buttonPoisk_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            buttonPoisk_KDN.BackColor = SystemColors.Control;
            buttonPoisk_KDN.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonPoisk_KDN.ForeColor = SystemColors.ControlText;
            buttonPoisk_KDN.Image = (Image)resources.GetObject("buttonPoisk_KDN.Image");
            buttonPoisk_KDN.ImageAlign = ContentAlignment.MiddleLeft;
            buttonPoisk_KDN.Location = new Point(348, 26);
            buttonPoisk_KDN.Name = "buttonPoisk_KDN";
            buttonPoisk_KDN.Size = new Size(108, 42);
            buttonPoisk_KDN.TabIndex = 4;
            buttonPoisk_KDN.Text = "Искать";
            buttonPoisk_KDN.TextAlign = ContentAlignment.MiddleRight;
            buttonPoisk_KDN.UseVisualStyleBackColor = false;
            buttonPoisk_KDN.Click += buttonPoisk_KDN_Click;
            // 
            // textBoxPoisk1_KDN
            // 
            textBoxPoisk1_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxPoisk1_KDN.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxPoisk1_KDN.Location = new Point(79, 26);
            textBoxPoisk1_KDN.Multiline = true;
            textBoxPoisk1_KDN.Name = "textBoxPoisk1_KDN";
            textBoxPoisk1_KDN.Size = new Size(263, 42);
            textBoxPoisk1_KDN.TabIndex = 1;
            // 
            // textBoxPoisk_KDN
            // 
            textBoxPoisk_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxPoisk_KDN.BorderStyle = BorderStyle.None;
            textBoxPoisk_KDN.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxPoisk_KDN.Location = new Point(8, 36);
            textBoxPoisk_KDN.Multiline = true;
            textBoxPoisk_KDN.Name = "textBoxPoisk_KDN";
            textBoxPoisk_KDN.ReadOnly = true;
            textBoxPoisk_KDN.Size = new Size(65, 30);
            textBoxPoisk_KDN.TabIndex = 0;
            textBoxPoisk_KDN.Text = "Поиск:";
            // 
            // groupBoxStatistika_KDN
            // 
            groupBoxStatistika_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBoxStatistika_KDN.Controls.Add(chartGraphic_KDN);
            groupBoxStatistika_KDN.Location = new Point(1336, 98);
            groupBoxStatistika_KDN.Name = "groupBoxStatistika_KDN";
            groupBoxStatistika_KDN.Size = new Size(554, 923);
            groupBoxStatistika_KDN.TabIndex = 5;
            groupBoxStatistika_KDN.TabStop = false;
            groupBoxStatistika_KDN.Text = "Статистика";
            // 
            // chartGraphic_KDN
            // 
            chartGraphic_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chartArea1.Name = "ChartArea1";
            chartGraphic_KDN.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartGraphic_KDN.Legends.Add(legend1);
            chartGraphic_KDN.Location = new Point(6, 376);
            chartGraphic_KDN.Name = "chartGraphic_KDN";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartGraphic_KDN.Series.Add(series1);
            chartGraphic_KDN.Size = new Size(542, 541);
            chartGraphic_KDN.TabIndex = 6;
            chartGraphic_KDN.Text = "chart1";
            // 
            // dataGridViewTablica_KDN
            // 
            dataGridViewTablica_KDN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewTablica_KDN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTablica_KDN.Location = new Point(12, 256);
            dataGridViewTablica_KDN.Name = "dataGridViewTablica_KDN";
            dataGridViewTablica_KDN.RowHeadersWidth = 51;
            dataGridViewTablica_KDN.Size = new Size(1318, 765);
            dataGridViewTablica_KDN.TabIndex = 6;
            // 
            // openFileDialog_KDN
            // 
            openFileDialog_KDN.FileName = "openFileDialog1";
            // 
            // Form_KDN
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1902, 1033);
            Controls.Add(dataGridViewTablica_KDN);
            Controls.Add(groupBoxStatistika_KDN);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            MinimumSize = new Size(920, 520);
            Name = "Form_KDN";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Каталог видеоклипов | Кортелёв Д.Н.";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBoxStatistika_KDN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartGraphic_KDN).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTablica_KDN).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonSpravka_KDN;
        private Button buttonOpen_KDN;
        private GroupBox groupBox1;
        private Button buttonSave_KDN;
        private Button buttonGraphic_KDN;
        private GroupBox groupBox2;
        private TextBox textBoxPoisk_KDN;
        private Button buttonPoisk_KDN;
        private TextBox textBoxPoisk1_KDN;
        private TextBox textBoxSoritovka_KDN;
        private Button buttonSortirovkaUp_KDN;
        private Button buttonSortirovkaDown_KDN;
        private ComboBox comboBoxSortirovka_KDN;
        private CheckedListBox checkedListBoxFilter_KDN;
        private TextBox textBoxFilter_KDN;
        private Button buttonEdit_KDN;
        private TextBox textBoxEdit_KDN;
        private Button buttonData_KDN;
        private TextBox textBoxStatistika_KDN;
        private GroupBox groupBoxStatistika_KDN;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartGraphic_KDN;
        private DataGridView dataGridViewTablica_KDN;
        private OpenFileDialog openFileDialog_KDN;
        private SaveFileDialog saveFileDialog_KDN;
        private Button buttonRuk_KDN;
        private ToolTip toolTip_KDN;
    }
}
