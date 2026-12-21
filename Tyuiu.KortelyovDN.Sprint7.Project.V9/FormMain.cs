using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Tyuiu.KortelyovDN.Sprint7.Project.V9.Lib;

namespace Tyuiu.KortelyovDN.Sprint7.Project.V9
{
    public partial class Form_KDN : Form
    {
        private readonly DataService ds_KDN = new DataService();
        private string[,] matrix_KDN = new string[0, 0];
        private string filePath_KDN = "";

        public Form_KDN()
        {
            InitializeComponent();

            comboBoxSortirovka_KDN.Items.Clear();
            comboBoxSortirovka_KDN.Items.AddRange(new object[]
            {
                "Код", "Дата", "Длительность", "Тема", "Стоимость", "Актёр", "Амплуа"
            });
            comboBoxSortirovka_KDN.SelectedIndex = 4;

            dataGridViewTablica_KDN.ReadOnly = true;
            dataGridViewTablica_KDN.AllowUserToAddRows = false;
            dataGridViewTablica_KDN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            WireEvents_KDN();
        }

        private void WireEvents_KDN()
        {
            buttonOpen_KDN.Click -= buttonOpen_KDN_Click;
            buttonOpen_KDN.Click += buttonOpen_KDN_Click;

            buttonSave_KDN.Click -= buttonSave_KDN_Click;
            buttonSave_KDN.Click += buttonSave_KDN_Click;

            buttonSpravka_KDN.Click -= buttonSpravka_KDN_Click;
            buttonSpravka_KDN.Click += buttonSpravka_KDN_Click;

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
                FillTopics_KDN(matrix_KDN);
                ShowMatrix_KDN(matrix_KDN);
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
            MessageBox.Show(
                "Каталог видеоклипов — Вариант 9\nКортелёв Д.Н., ПИНб-26-1",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void buttonPoisk_KDN_Click(object? sender, EventArgs e)
        {
            ApplyFilterSearchSort_KDN(descending: null);
        }

        private void buttonSortirovkaUp_KDN_Click(object? sender, EventArgs e)
        {
            ApplyFilterSearchSort_KDN(descending: false);
        }

        private void buttonSortirovkaDown_KDN_Click(object? sender, EventArgs e)
        {
            ApplyFilterSearchSort_KDN(descending: true);
        }

        private void checkedListBoxFilter_KDN_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            BeginInvoke(new Action(() => ApplyFilterSearchSort_KDN(descending: null)));
        }

        private void buttonEdit_KDN_Click(object? sender, EventArgs e)
        {
            dataGridViewTablica_KDN.ReadOnly = !dataGridViewTablica_KDN.ReadOnly;
            dataGridViewTablica_KDN.AllowUserToAddRows = !dataGridViewTablica_KDN.ReadOnly;
            buttonEdit_KDN.Text = dataGridViewTablica_KDN.ReadOnly ? "Редактировать" : "Готово";

            if (dataGridViewTablica_KDN.ReadOnly && dataGridViewTablica_KDN.Columns.Count > 0)
            {
                matrix_KDN = ReadGrid_KDN();
                FillTopics_KDN(matrix_KDN);
            }
        }

        private void buttonData_KDN_Click(object? sender, EventArgs e)
        {
            int rows = dataGridViewTablica_KDN.Rows.Count;
            if (dataGridViewTablica_KDN.AllowUserToAddRows && rows > 0) rows--;

            if (dataGridViewTablica_KDN.Columns.Count <= 4 || rows == 0) return;

            double[] vals = new double[rows];
            int n = 0;

            for (int r = 0; r < rows; r++)
            {
                string s = (Convert.ToString(dataGridViewTablica_KDN.Rows[r].Cells[4].Value) ?? "")
                    .Replace("₽", "").Replace("\u00A0", "").Replace(" ", "").Trim();
                if (TryParseNumber_KDN(s, out double v))
                {
                    vals[n++] = v;
                }
            }

            double[] costs = new double[n];
            Array.Copy(vals, costs, n);

            int count = ds_KDN.GetCount(costs);
            double sum = ds_KDN.GetSum(costs);
            double avg = ds_KDN.GetAverage(costs);
            double min = ds_KDN.GetMin(costs);
            double max = ds_KDN.GetMax(costs);

            groupBoxStatistika_KDN.Text =
                $"Кол-во: {count} | Сумма: {sum:N0} ₽ | Среднее: {avg:N0} ₽ | Min: {min:N0} ₽ | Max: {max:N0} ₽";
        }

        private void buttonGraphic_KDN_Click(object? sender, EventArgs e)
        {
            string[,] data = ReadGrid_KDN();
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            if (rows <= 1 || cols <= 4) return;

            chartGraphic_KDN.Series[0].Points.Clear();

            string[] topics = new string[rows];
            double[] sums = new double[rows];
            int tCount = 0;

            for (int r = 1; r < rows; r++)
            {
                string topic = data[r, 3] ?? "";
                if (!TryParseNumber_KDN(data[r, 4] ?? "", out double cost)) continue;

                int idx = -1;
                for (int i = 0; i < tCount; i++)
                {
                    if (topics[i] == topic) { idx = i; break; }
                }

                if (idx == -1)
                {
                    topics[tCount] = topic;
                    sums[tCount] = cost;
                    tCount++;
                }
                else
                {
                    sums[idx] += cost;
                }
            }

            for (int i = 0; i < tCount; i++)
            {
                chartGraphic_KDN.Series[0].Points.AddXY(topics[i], sums[i]);
            }
        }

        private void ApplyFilterSearchSort_KDN(bool? descending)
        {
            int rows = matrix_KDN.GetLength(0);
            int cols = matrix_KDN.GetLength(1);
            if (rows <= 1 || cols == 0) return;

            string query = (textBoxPoisk1_KDN.Text ?? "").Trim().ToLowerInvariant();

            var activeTopics = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < checkedListBoxFilter_KDN.Items.Count; i++)
            {
                if (!checkedListBoxFilter_KDN.GetItemChecked(i)) continue;
                string? topic = checkedListBoxFilter_KDN.Items[i]?.ToString()?.Trim();
                if (!string.IsNullOrEmpty(topic))
                {
                    activeTopics.Add(topic);
                }
            }

            var matchedRows = new List<int>();
            for (int r = 1; r < rows; r++)
            {
                string topic = cols > 3 ? (matrix_KDN[r, 3] ?? "").Trim() : "";
                if (activeTopics.Count > 0 && !activeTopics.Contains(topic))
                    continue;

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
        }

        private bool TryParseNumber_KDN(string raw, out double value)
        {
            string clean = raw.Replace("₽", "").Replace("\u00A0", "").Replace(" ", "").Replace(',', '.').Trim();
            return double.TryParse(clean, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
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
                object[] row = new object[cols];
                for (int c = 0; c < cols; c++) row[c] = data[r, c] ?? "";
                dataGridViewTablica_KDN.Rows.Add(row);
            }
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

        private void FillTopics_KDN(string[,] data)
        {
            checkedListBoxFilter_KDN.Items.Clear();
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            if (rows <= 1 || cols <= 3) return;

            for (int r = 1; r < rows; r++)
            {
                string topic = (data[r, 3] ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(topic) && !checkedListBoxFilter_KDN.Items.Contains(topic))
                {
                    checkedListBoxFilter_KDN.Items.Add(topic);
                }
            }
        }
    }
}