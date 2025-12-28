using System;
using System.Data;
using System.IO;
using System.Text;

namespace formMain_ID_Lib
{
    public class DataService
    {
        public DataTable LoadCsv(string path, string[] columns)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Файл не найден: {path}");

            DataTable table = new DataTable();

            foreach (var col in columns)
                table.Columns.Add(col);

            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] values = line.Split(',');

                if (values.Length != columns.Length)
                    throw new FormatException("Количество столбцов не совпадает");

                table.Rows.Add(values);
            }

            return table;
        }

        // ===== СОХРАНЕНИЕ CSV =====
        public void SaveCsv(string path, DataTable table)
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            StringBuilder sb = new StringBuilder();

            foreach (DataRow row in table.Rows)
            {
                string line = string.Join(",", row.ItemArray);
                sb.AppendLine(line);
            }

            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }
    }
}