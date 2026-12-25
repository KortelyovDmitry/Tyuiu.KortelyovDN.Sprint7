using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.KortelyovDN.Sprint6.Task7.V14;
using Tyuiu.KortelyovDN.Sprint7.Project.V9.Lib;

namespace Tyuiu.KortelyovDN.Sprint7.Project.V9
{
    public partial class Form_KDN : Form
    {
        private readonly DataService ds_KDN = new DataService();
        private string[,] matrix_KDN = new string[0, 0];
        private string filePath_KDN = "";

        private Label? lblStatCount_KDN;
        private Label? lblStatSum_KDN;
        private Label? lblStatAvg_KDN;
        private Label? lblStatMin_KDN;
        private Label? lblStatMax_KDN;

        private readonly Dictionary<Control, Rectangle> initialBounds_KDN = new Dictionary<Control, Rectangle>();
        private readonly Dictionary<Control, float> initialFontSizes_KDN = new Dictionary<Control, float>();
        private Size initialClientSize_KDN;
        private bool layoutCaptured_KDN;
        private bool isScaling_KDN;

        private static readonly string[] DefaultColumns_KDN =
        {
            "Код", "Дата", "Длительность", "Тема", "Стоимость", "Актёр", "Амплуа"
        };

        public Form_KDN()
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.Dpi;
            MinimumSize = new Size(1180, 650);

            comboBoxSortirovka_KDN.Items.Clear();
            comboBoxSortirovka_KDN.Items.AddRange(DefaultColumns_KDN);
            comboBoxSortirovka_KDN.SelectedIndex = 4;

            dataGridViewTablica_KDN.ReadOnly = true;
            dataGridViewTablica_KDN.AllowUserToAddRows = false;
            dataGridViewTablica_KDN.AllowUserToDeleteRows = false;
            dataGridViewTablica_KDN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewTablica_KDN.RowHeadersVisible = true;
            dataGridViewTablica_KDN.RowHeadersWidth = 56;
            dataGridViewTablica_KDN.RowHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewTablica_KDN.RowsAdded += (_, __) => UpdateRowNumbers_KDN();
            dataGridViewTablica_KDN.RowsRemoved += (_, __) => UpdateRowNumbers_KDN();
            dataGridViewTablica_KDN.RowPostPaint += dataGridViewTablica_KDN_RowPostPaint;

            FillColumnFilter_KDN(DefaultColumns_KDN);
            InitStatsLabels_KDN();
            InitChart_KDN();
            InitToolTips_KDN();
            WireEvents_KDN();
            CaptureInitialLayout_KDN();
        }

        private void CaptureInitialLayout_KDN()
        {
            if (layoutCaptured_KDN) return;

            initialClientSize_KDN = ClientSize;
            initialBounds_KDN.Clear();
            initialFontSizes_KDN.Clear();

            CaptureControlsRecursive_KDN(this);
            layoutCaptured_KDN = true;
        }

        private void CaptureControlsRecursive_KDN(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                initialBounds_KDN[ctrl] = ctrl.Bounds;
                initialFontSizes_KDN[ctrl] = ctrl.Font.Size;

                if (ctrl.HasChildren)
                    CaptureControlsRecursive_KDN(ctrl);
            }
        }

        private void ApplyAutoScale_KDN()
        {
            if (!layoutCaptured_KDN || isScaling_KDN) return;
            if (initialClientSize_KDN.Width <= 0 || initialClientSize_KDN.Height <= 0) return;

            isScaling_KDN = true;
            try
            {
                float scaleX = (float)ClientSize.Width / initialClientSize_KDN.Width;
                float scaleY = (float)ClientSize.Height / initialClientSize_KDN.Height;
                float fontScale = Math.Max(0.85F, Math.Min(scaleX, scaleY));

                SuspendLayout();
                foreach (var pair in initialBounds_KDN)
                {
                    Control ctrl = pair.Key;
                    if (ctrl.IsDisposed) continue;

                    Rectangle baseRect = pair.Value;
                    int x = (int)Math.Round(baseRect.X * scaleX);
                    int y = (int)Math.Round(baseRect.Y * scaleY);
                    int w = Math.Max(24, (int)Math.Round(baseRect.Width * scaleX));
                    int h = Math.Max(20, (int)Math.Round(baseRect.Height * scaleY));

                    ctrl.Bounds = new Rectangle(x, y, w, h);

                    if (initialFontSizes_KDN.TryGetValue(ctrl, out float baseFontSize))
                    {
                        float newSize = Math.Max(7.5F, baseFontSize * fontScale);
                        if (Math.Abs(ctrl.Font.Size - newSize) > 0.25F)
                            ctrl.Font = new Font(ctrl.Font.FontFamily, newSize, ctrl.Font.Style);
                    }
                }
                ResumeLayout(true);
                UpdateRowNumbers_KDN();
            }
            finally
            {
                isScaling_KDN = false;
            }
        }

        private void InitToolTips_KDN()
        {
            toolTip_KDN.AutoPopDelay = 8000;
            toolTip_KDN.InitialDelay = 400;
            toolTip_KDN.ReshowDelay = 150;
            toolTip_KDN.ShowAlways = true;

            toolTip_KDN.SetToolTip(buttonOpen_KDN, "Открыть CSV-файл каталога видеоклипов");
            toolTip_KDN.SetToolTip(buttonSave_KDN, "Сохранить текущую таблицу в CSV-файл");
            toolTip_KDN.SetToolTip(buttonSpravka_KDN, "О программе (FormAbout)");
            toolTip_KDN.SetToolTip(buttonRuk_KDN, "Краткое руководство пользователя (FormRukovodstvo)");
            toolTip_KDN.SetToolTip(buttonPoisk_KDN, "Найти записи по тексту из поля поиска");
            toolTip_KDN.SetToolTip(buttonSortirovkaUp_KDN, "Сортировать по возрастанию выбранного столбца");
            toolTip_KDN.SetToolTip(buttonSortirovkaDown_KDN, "Сортировать по убыванию выбранного столбца");
            toolTip_KDN.SetToolTip(buttonEdit_KDN, "Переключить режим редактирования таблицы");
            toolTip_KDN.SetToolTip(buttonData_KDN, "Рассчитать статистику по столбцу «Стоимость»");
            toolTip_KDN.SetToolTip(buttonGraphic_KDN, "Построить график количества клипов по темам");
        }

        private void InitChart_KDN()
        {
            chartGraphic_KDN.Legends.Clear();
            if (chartGraphic_KDN.ChartAreas.Count == 0)
                chartGraphic_KDN.ChartAreas.Add(new ChartArea("Area1"));

            ChartArea area = chartGraphic_KDN.ChartAreas[0];
            area.AxisX.CustomLabels.Clear();
            area.AxisX.Interval = 1;
            area.AxisX.IsMarginVisible = true;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.LabelStyle.Enabled = true;
            area.AxisX.LabelStyle.Interval = 1;
            area.AxisX.LabelStyle.IsStaggered = true;
            area.AxisX.LabelStyle.Angle = 0;

            area.AxisY.MajorGrid.Enabled = true;
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            area.AxisY.Minimum = 0;

            if (chartGraphic_KDN.Series.Count == 0)
                chartGraphic_KDN.Series.Add(new Series("Genres"));

            Series s = chartGraphic_KDN.Series[0];
            s.ChartType = SeriesChartType.Column;
            s.IsValueShownAsLabel = true;
            s.LabelFormat = "0";
        }

        private void InitStatsLabels_KDN()
        {
            groupBoxStatistika_KDN.Text = "Статистика по стоимости";

            lblStatCount_KDN = CreateStatLabel_KDN("lblStatCount_KDN", 28, "Кол-во: —");
            lblStatSum_KDN = CreateStatLabel_KDN("lblStatSum_KDN", 58, "Сумма: —");
            lblStatAvg_KDN = CreateStatLabel_KDN("lblStatAvg_KDN", 88, "Среднее: —");
            lblStatMin_KDN = CreateStatLabel_KDN("lblStatMin_KDN", 118, "Min: —");
            lblStatMax_KDN = CreateStatLabel_KDN("lblStatMax_KDN", 148, "Max: —");
        }

        private Label CreateStatLabel_KDN(string name, int top, string text)
        {
            Control? existing = groupBoxStatistika_KDN.Controls[name];
            if (existing is Label lbl)
            {
                lbl.Text = text;
                return lbl;
            }

            Label created = new Label
            {
                Name = name,
                Text = text,
                Location = new Point(16, top),
                AutoSize = true,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Regular)
            };
            groupBoxStatistika_KDN.Controls.Add(created);
            return created;
        }

        private void WireEvents_KDN()
        {
            buttonOpen_KDN.Click -= buttonOpen_KDN_Click;
            buttonOpen_KDN.Click += buttonOpen_KDN_Click;

            buttonSave_KDN.Click -= buttonSave_KDN_Click;
            buttonSave_KDN.Click += buttonSave_KDN_Click;

            buttonSpravka_KDN.Click -= buttonSpravka_KDN_Click;
            buttonSpravka_KDN.Click += buttonSpravka_KDN_Click;

            buttonRuk_KDN.Click -= buttonRuk_KDN_Click;
            buttonRuk_KDN.Click += buttonRuk_KDN_Click;

            buttonPoisk_KDN.Click -= buttonPoisk_KDN_Click;
            buttonPoisk_KDN.Click += buttonPoisk_KDN_Click;

            buttonSortirovkaUp_KDN.Click -= buttonSortirovkaUp_KDN_Click;
            buttonSortirovkaUp_KDN.Click += buttonSortirovkaUp_KDN_Click;

            buttonSortirovkaDown_KDN.Click -= buttonSortirovkaDown_KDN_Click;
            buttonSortirovkaDown_KDN.Click += buttonSortirovkaDown_KDN_Click;

            checkedListBoxFilter_KDN.ItemCheck -= checkedListBoxFilter_KDN_ItemCheck;
            checkedListBoxFilter_KDN.ItemCheck += checkedListBoxFilter_KDN_ItemCheck;

            buttonEdit_KDN.Click -= buttonEdit_KDN_Click;
            buttonEdit_KDN.Click += buttonEdit_KDN_Click;

            buttonData_KDN.Click -= buttonData_KDN_Click;
            buttonData_KDN.Click += buttonData_KDN_Click;

            buttonGraphic_KDN.Click -= buttonGraphic_KDN_Click;
            buttonGraphic_KDN.Click += buttonGraphic_KDN_Click;

            Load -= Form_KDN_Load;
            Load += Form_KDN_Load;

            Resize -= Form_KDN_Resize;
            Resize += Form_KDN_Resize;
        }

        private void Form_KDN_Load(object? sender, EventArgs e)
        {
            CaptureInitialLayout_KDN();
        }

        private void Form_KDN_Resize(object? sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized) return;
            ApplyAutoScale_KDN();
        }

        private void buttonOpen_KDN_Click(object? sender, EventArgs e)
        {
            openFileDialog_KDN.Filter = "CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
            openFileDialog_KDN.Title = "Открыть каталог видеоклипов";
            if (openFileDialog_KDN.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                filePath_KDN = openFileDialog_KDN.FileName;
                matrix_KDN = ds_KDN.LoadCsv(filePath_KDN);
                ShowMatrix_KDN(matrix_KDN);
                FillColumnFilterFromGrid_KDN();
                ResetStatsLabels_KDN();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка открытия файла: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_KDN_Click(object? sender, EventArgs e)
        {
            if (dataGridViewTablica_KDN.Columns.Count == 0) return;

            saveFileDialog_KDN.Filter = "CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialog_KDN.DefaultExt = "csv";
            saveFileDialog_KDN.AddExtension = true;
            saveFileDialog_KDN.FileName = string.IsNullOrEmpty(filePath_KDN)
                ? "catalog_KDN.csv"
                : Path.GetFileName(filePath_KDN);

            if (saveFileDialog_KDN.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                string[,] data = ReadGrid_KDN();
                ds_KDN.SaveCsv(saveFileDialog_KDN.FileName, data);
                filePath_KDN = saveFileDialog_KDN.FileName;
                MessageBox.Show("Сохранено", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения файла: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSpravka_KDN_Click(object? sender, EventArgs e)
        {
            using var formAbout = new FormAbout();
            formAbout.ShowDialog(this);
        }

        private void buttonRuk_KDN_Click(object? sender, EventArgs e)
        {
            using var formRukovodstvo = new FormRukovodstvo();
            formRukovodstvo.ShowDialog(this);
        }

        private void buttonPoisk_KDN_Click(object? sender, EventArgs e)
        {
            ApplySearchAndSort_KDN(descending: null);
        }

        private void buttonSortirovkaUp_KDN_Click(object? sender, EventArgs e)
        {
            ApplySearchAndSort_KDN(descending: false);
        }

        private void buttonSortirovkaDown_KDN_Click(object? sender, EventArgs e)
        {
            ApplySearchAndSort_KDN(descending: true);
        }

        private void checkedListBoxFilter_KDN_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            BeginInvoke(new Action(() => ApplyColumnVisibility_KDN()));
        }

        private void ApplyColumnVisibility_KDN()
        {
            if (dataGridViewTablica_KDN.Columns.Count == 0) return;

            int checkedCount = 0;
            for (int i = 0; i < checkedListBoxFilter_KDN.Items.Count; i++)
            {
                if (checkedListBoxFilter_KDN.GetItemChecked(i)) checkedCount++;
            }

            for (int c = 0; c < dataGridViewTablica_KDN.Columns.Count; c++)
            {
                if (checkedCount == 0)
                {
                    dataGridViewTablica_KDN.Columns[c].Visible = true;
                }
                else
                {
                    bool visible = c < checkedListBoxFilter_KDN.Items.Count &&
                                   checkedListBoxFilter_KDN.GetItemChecked(c);
                    dataGridViewTablica_KDN.Columns[c].Visible = visible;
                }
            }
        }

        private void buttonEdit_KDN_Click(object? sender, EventArgs e)
        {
            bool enterEditMode = dataGridViewTablica_KDN.ReadOnly;

            dataGridViewTablica_KDN.ReadOnly = !enterEditMode;
            dataGridViewTablica_KDN.AllowUserToAddRows = enterEditMode;
            dataGridViewTablica_KDN.AllowUserToDeleteRows = enterEditMode;
            buttonEdit_KDN.Text = enterEditMode ? "Готово" : "Редактировать";

            if (enterEditMode)
            {
                if (dataGridViewTablica_KDN.Columns.Count == 0)
                {
                    foreach (string col in DefaultColumns_KDN)
                        dataGridViewTablica_KDN.Columns.Add("c" + dataGridViewTablica_KDN.Columns.Count, col);
                }
                UpdateRowNumbers_KDN();
                dataGridViewTablica_KDN.Focus();
            }
            else if (dataGridViewTablica_KDN.Columns.Count > 0)
            {
                matrix_KDN = ReadGrid_KDN();
                FillColumnFilterFromGrid_KDN();
                UpdateRowNumbers_KDN();
            }
        }

        private void buttonData_KDN_Click(object? sender, EventArgs e)
        {
            int rows = dataGridViewTablica_KDN.Rows.Count;
            if (dataGridViewTablica_KDN.AllowUserToAddRows && rows > 0) rows--;

            int costCol = FindColumnIndex_KDN("Стоимость", 4);
            if (dataGridViewTablica_KDN.Columns.Count <= costCol || rows == 0)
            {
                ResetStatsLabels_KDN();
                return;
            }

            double[] vals = new double[rows];
            int n = 0;

            for (int r = 0; r < rows; r++)
            {
                string s = Convert.ToString(dataGridViewTablica_KDN.Rows[r].Cells[costCol].Value) ?? "";
                if (TryParseNumber_KDN(s, out double v))
                {
                    vals[n++] = v;
                }
            }

            if (n == 0)
            {
                ResetStatsLabels_KDN();
                return;
            }

            double[] costs = new double[n];
            Array.Copy(vals, costs, n);

            int count = ds_KDN.GetCount(costs);
            double sum = ds_KDN.GetSum(costs);
            double avg = ds_KDN.GetAverage(costs);
            double min = ds_KDN.GetMin(costs);
            double max = ds_KDN.GetMax(costs);

            InitStatsLabels_KDN();
            lblStatCount_KDN!.Text = $"Кол-во:   {count}";
            lblStatSum_KDN!.Text = $"Сумма:    {FormatRub_KDN(sum)}";
            lblStatAvg_KDN!.Text = $"Среднее: {FormatRub_KDN(avg)}";
            lblStatMin_KDN!.Text = $"Min:         {FormatRub_KDN(min)}";
            lblStatMax_KDN!.Text = $"Max:        {FormatRub_KDN(max)}";
        }

        private void buttonGraphic_KDN_Click(object? sender, EventArgs e)
        {
            int rows = dataGridViewTablica_KDN.Rows.Count;
            if (dataGridViewTablica_KDN.AllowUserToAddRows && rows > 0) rows--;
            if (dataGridViewTablica_KDN.Columns.Count <= 3 || rows == 0) return;

            int genreCol = FindColumnIndex_KDN("Тема", 3);
            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (int r = 0; r < rows; r++)
            {
                string genre = (Convert.ToString(dataGridViewTablica_KDN.Rows[r].Cells[genreCol].Value) ?? "").Trim();
                if (string.IsNullOrEmpty(genre)) continue;
                counts[genre] = counts.TryGetValue(genre, out int n) ? n + 1 : 1;
            }

            InitChart_KDN();
            Series series = chartGraphic_KDN.Series[0];
            series.Points.Clear();

            var ordered = new List<KeyValuePair<string, int>>(counts);
            ordered.Sort((a, b) => b.Value.CompareTo(a.Value));

            for (int i = 0; i < ordered.Count; i++)
            {
                int idx = series.Points.AddXY(i + 1, ordered[i].Value);
                series.Points[idx].AxisLabel = ordered[i].Key;
            }

            ChartArea area = chartGraphic_KDN.ChartAreas[0];
            area.AxisX.Minimum = 0;
            area.AxisX.Maximum = ordered.Count + 1;
            area.AxisX.LabelStyle.IsStaggered = ordered.Count <= 8;
            area.AxisX.LabelStyle.Angle = ordered.Count > 8 ? -35 : 0;

            chartGraphic_KDN.Visible = true;
            chartGraphic_KDN.BringToFront();
            chartGraphic_KDN.Refresh();
        }

        private int FindColumnIndex_KDN(string headerName, int fallback)
        {
            for (int c = 0; c < dataGridViewTablica_KDN.Columns.Count; c++)
            {
                if (string.Equals(dataGridViewTablica_KDN.Columns[c].HeaderText?.Trim(), headerName, StringComparison.OrdinalIgnoreCase))
                    return c;
            }
            return fallback;
        }

        private string FormatRub_KDN(double value)
        {
            string formatted = Math.Round(value).ToString("N0", CultureInfo.GetCultureInfo("ru-RU"))
                .Replace('\u00A0', ' ');
            return formatted + " ₽";
        }

        private void ResetStatsLabels_KDN()
        {
            InitStatsLabels_KDN();
            lblStatCount_KDN!.Text = "Кол-во: —";
            lblStatSum_KDN!.Text = "Сумма: —";
            lblStatAvg_KDN!.Text = "Среднее: —";
            lblStatMin_KDN!.Text = "Min: —";
            lblStatMax_KDN!.Text = "Max: —";
        }

        private void ApplySearchAndSort_KDN(bool? descending)
        {
            int rows = matrix_KDN.GetLength(0);
            int cols = matrix_KDN.GetLength(1);
            if (rows <= 1 || cols == 0) return;

            string query = (textBoxPoisk1_KDN.Text ?? "").Trim().ToLowerInvariant();
            var matchedRows = new List<int>();

            for (int r = 1; r < rows; r++)
            {
                if (!string.IsNullOrEmpty(query))
                {
                    bool found = false;
                    for (int c = 0; c < cols; c++)
                    {
                        string cell = (matrix_KDN[r, c] ?? "").ToLowerInvariant();
                        if (cell.Contains(query))
                        {
                            found = true;
                            break;
                        }
                    }
                    if (!found) continue;
                }

                matchedRows.Add(r);
            }

            if (descending.HasValue)
            {
                int col = comboBoxSortirovka_KDN.SelectedIndex;
                if (col < 0 || col >= cols) col = 4;
                bool desc = descending.Value;

                matchedRows.Sort((a, b) =>
                {
                    string sa = (matrix_KDN[a, col] ?? "").Trim();
                    string sb = (matrix_KDN[b, col] ?? "").Trim();

                    int cmp;
                    if (TryParseNumber_KDN(sa, out double da) && TryParseNumber_KDN(sb, out double db))
                        cmp = da.CompareTo(db);
                    else
                        cmp = string.Compare(sa, sb, StringComparison.CurrentCultureIgnoreCase);

                    return desc ? -cmp : cmp;
                });
            }

            string[,] result = new string[matchedRows.Count + 1, cols];
            for (int c = 0; c < cols; c++)
                result[0, c] = matrix_KDN[0, c];

            for (int i = 0; i < matchedRows.Count; i++)
            {
                int srcRow = matchedRows[i];
                for (int c = 0; c < cols; c++)
                    result[i + 1, c] = matrix_KDN[srcRow, c];
            }

            ShowMatrix_KDN(result);
            ApplyColumnVisibility_KDN();
        }

        private bool TryParseNumber_KDN(string raw, out double value)
        {
            string clean = raw.Replace("₽", "").Replace("\u00A0", "").Replace(" ", "").Replace(',', '.').Trim();
            return double.TryParse(clean, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        private void dataGridViewTablica_KDN_RowPostPaint(object? sender, DataGridViewRowPostPaintEventArgs e)
        {
            int lastDataRow = dataGridViewTablica_KDN.AllowUserToAddRows
                ? dataGridViewTablica_KDN.Rows.Count - 1
                : dataGridViewTablica_KDN.Rows.Count;

            string label = e.RowIndex < lastDataRow ? (e.RowIndex + 1).ToString() : "*";
            dataGridViewTablica_KDN.Rows[e.RowIndex].HeaderCell.Value = string.Empty;

            Rectangle bounds = new Rectangle(
                e.RowBounds.Left + 2,
                e.RowBounds.Top,
                dataGridViewTablica_KDN.RowHeadersWidth - 6,
                e.RowBounds.Height);

            TextRenderer.DrawText(
                e.Graphics,
                label,
                dataGridViewTablica_KDN.Font,
                bounds,
                dataGridViewTablica_KDN.RowHeadersDefaultCellStyle.ForeColor,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        private void UpdateRowNumbers_KDN()
        {
            int count = dataGridViewTablica_KDN.Rows.Count;
            int digits = Math.Max(1, count.ToString().Length);
            int neededWidth = Math.Max(52, digits * 10 + 22);

            if (dataGridViewTablica_KDN.RowHeadersWidth != neededWidth)
                dataGridViewTablica_KDN.RowHeadersWidth = neededWidth;

            if (dataGridViewTablica_KDN.IsHandleCreated)
            {
                dataGridViewTablica_KDN.Invalidate(new Rectangle(
                    0,
                    0,
                    dataGridViewTablica_KDN.RowHeadersWidth,
                    dataGridViewTablica_KDN.Height));
            }
        }

        private void ShowMatrix_KDN(string[,] data)
        {
            dataGridViewTablica_KDN.Columns.Clear();
            dataGridViewTablica_KDN.Rows.Clear();

            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            if (rows == 0 || cols == 0) return;

            for (int c = 0; c < cols; c++)
            {
                dataGridViewTablica_KDN.Columns.Add("c" + c, data[0, c] ?? "");
            }

            for (int r = 1; r < rows; r++)
            {
                bool allEmpty = true;
                object[] row = new object[cols];
                for (int c = 0; c < cols; c++)
                {
                    string val = data[r, c] ?? "";
                    if (!string.IsNullOrWhiteSpace(val)) allEmpty = false;
                    row[c] = val;
                }
                if (!allEmpty)
                    dataGridViewTablica_KDN.Rows.Add(row);
            }

            UpdateRowNumbers_KDN();
        }

        private string[,] ReadGrid_KDN()
        {
            int cols = dataGridViewTablica_KDN.Columns.Count;
            int rows = dataGridViewTablica_KDN.Rows.Count;
            if (dataGridViewTablica_KDN.AllowUserToAddRows && rows > 0) rows--;

            string[,] data = new string[rows + 1, cols];
            for (int c = 0; c < cols; c++)
                data[0, c] = dataGridViewTablica_KDN.Columns[c].HeaderText ?? "";

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    data[r + 1, c] = Convert.ToString(dataGridViewTablica_KDN.Rows[r].Cells[c].Value) ?? "";
                }
            }
            return data;
        }

        private void FillColumnFilter_KDN(string[] columns)
        {
            checkedListBoxFilter_KDN.Items.Clear();
            foreach (string col in columns)
            {
                if (!string.IsNullOrWhiteSpace(col))
                    checkedListBoxFilter_KDN.Items.Add(col, false);
            }
        }

        private void FillColumnFilterFromGrid_KDN()
        {
            int cols = dataGridViewTablica_KDN.Columns.Count;
            if (cols == 0) return;

            string[] headers = new string[cols];
            for (int c = 0; c < cols; c++)
                headers[c] = dataGridViewTablica_KDN.Columns[c].HeaderText ?? ("Столбец " + (c + 1));

            FillColumnFilter_KDN(headers);
        }
    }
}