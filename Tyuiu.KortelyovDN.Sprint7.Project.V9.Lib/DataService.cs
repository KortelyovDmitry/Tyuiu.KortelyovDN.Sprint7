using System.Text;
namespace Tyuiu.KortelyovDN.Sprint7.Project.V9.Lib
{
    public class DataService
    {
        // 1. чтение таблиуы csv 
        public string[,] LoadCsv(string path)
        {
            string fileData = File.ReadAllText(path, Encoding.UTF8);
            fileData = fileData.Replace("\r\n", "\n").Replace('\r', '\n');
            string[] lines = fileData.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;
            string[,] matrix = new string[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                string[] parts = lines[r].Split(';');
                for (int c = 0; c < cols; c++)
                {
                    matrix[r, c] = c < parts.Length ? parts[c].Trim() : string.Empty;
                }
            }

            return matrix;
        }

        // сохранение массива в csv
        public void SaveCsv(string path, string[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            StringBuilder sb = new StringBuilder();

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    sb.Append(matrix[r, c]);
                    if (c != cols - 1)
                    {
                        sb.Append(';');
                    }
                }
                sb.AppendLine();
            }

            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        // ищет строки с подстрокой
        public string[,] SearchMatrix(string[,] matrix, string query, bool hasHeader = true)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (string.IsNullOrWhiteSpace(query))
            {
                return matrix;
            }

            string q = query.Trim().ToLower();
            int startRow = hasHeader ? 1 : 0;
            bool[] keep = new bool[rows];
            int matchCount = hasHeader ? 1 : 0;

            if (hasHeader)
            {
                keep[0] = true;
            }

            for (int r = startRow; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    string cell = matrix[r, c] ?? string.Empty;
                    if (cell.ToLower().Contains(q))
                    {
                        keep[r] = true;
                        matchCount++;
                        break;
                    }
                }
            }

            string[,] result = new string[matchCount, cols];
            int outRow = 0;

            for (int r = 0; r < rows; r++)
            {
                if (!keep[r])
                {
                    continue;
                }

                for (int c = 0; c < cols; c++)
                {
                    result[outRow, c] = matrix[r, c];
                }
                outRow++;
            }

            return result;
        }

        // фильтрация
        public string[,] FilterByColumn(string[,] matrix, int colIndex, string filterValue, bool hasHeader = true)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (string.IsNullOrWhiteSpace(filterValue) || filterValue == "Все")
            {
                return matrix;
            }

            int startRow = hasHeader ? 1 : 0;
            bool[] keep = new bool[rows];
            int count = hasHeader ? 1 : 0;

            if (hasHeader)
            {
                keep[0] = true;
            }

            for (int r = startRow; r < rows; r++)
            {
                if (string.Equals(matrix[r, colIndex], filterValue, StringComparison.OrdinalIgnoreCase))
                {
                    keep[r] = true;
                    count++;
                }
            }

            string[,] result = new string[count, cols];
            int outRow = 0;

            for (int r = 0; r < rows; r++)
            {
                if (!keep[r])
                {
                    continue;
                }

                for (int c = 0; c < cols; c++)
                {
                    result[outRow, c] = matrix[r, c];
                }
                outRow++;
            }

            return result;
        }

        // сортировка по столбцу
        public string[,] SortByColumn(string[,] matrix, int colIndex, bool descending = false, bool hasHeader = true)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            string[,] copy = (string[,])matrix.Clone();

            int startRow = hasHeader ? 1 : 0;

            for (int i = startRow; i < rows - 1; i++)
            {
                for (int j = startRow; j < rows - 1 - (i - startRow); j++)
                {
                    string a = copy[j, colIndex] ?? string.Empty;
                    string b = copy[j + 1, colIndex] ?? string.Empty;

                    int cmp;
                    if (double.TryParse(a, out double numA) && double.TryParse(b, out double numB))
                    {
                        cmp = numA.CompareTo(numB);
                    }
                    else
                    {
                        cmp = string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
                    }

                    bool needSwap = descending ? cmp < 0 : cmp > 0;
                    if (needSwap)
                    {
                        for (int c = 0; c < cols; c++)
                        {
                            string temp = copy[j, c];
                            copy[j, c] = copy[j + 1, c];
                            copy[j + 1, c] = temp;
                        }
                    }
                }
            }

            return copy;
        }

        // статистика по массиву
        public int GetCount(double[] values)
        {
            return values == null ? 0 : values.Length;
        }

        public double GetSum(double[] values)
        {
            if (values == null || values.Length == 0) return 0;
            double sum = 0;
            for (int i = 0; i < values.Length; i++)
            {
                sum += values[i];
            }
            return sum;
        }

        public double GetAverage(double[] values)
        {
            if (values == null || values.Length == 0) return 0;
            return GetSum(values) / values.Length;
        }

        public double GetMin(double[] values)
        {
            if (values == null || values.Length == 0) return 0;
            double min = values[0];
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] < min) min = values[i];
            }
            return min;
        }

        public double GetMax(double[] values)
        {
            if (values == null || values.Length == 0) return 0;
            double max = values[0];
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] > max) max = values[i];
            }
            return max;
        }
    }
}