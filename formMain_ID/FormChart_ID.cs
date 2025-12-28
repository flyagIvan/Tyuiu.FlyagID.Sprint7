using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace formMain_ID
{
    public partial class FormChart_ID : Form
    {
        private readonly TableType_ID tableType;
        private readonly DataView view;

        public FormChart_ID(TableType_ID type, DataView data)
        {
            InitializeComponent();
            tableType = type;
            view = data;

            this.DoubleBuffered = true;
            this.Paint += FormChart_ID_Paint;
        }

        private void FormChart_ID_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.White);

            Rectangle area = new Rectangle(80, 50, Width - 140, Height - 120);

            DrawAxis(g, area);

            switch (tableType)
            {
                case TableType_ID.Cars:
                    DrawFuelDiagram(g, area);
                    break;

                case TableType_ID.Drivers:
                    DrawExperienceHistogram(g, area);
                    break;

                case TableType_ID.Trips:
                    DrawDistanceGraph(g, area);
                    break;
            }
        }

        // ================= ОСИ =================
        private void DrawAxis(Graphics g, Rectangle area)
        {
            using var axisPen = new Pen(Color.Black, 2);

            // Y
            g.DrawLine(axisPen, area.Left, area.Top, area.Left, area.Bottom);
            // X
            g.DrawLine(axisPen, area.Left, area.Bottom, area.Right, area.Bottom);
        }

        // ================= CARS =================
        // Диаграмма расхода топлива
        private void DrawFuelDiagram(Graphics g, Rectangle area)
        {
            var values = view
                .Cast<DataRowView>()
                .Select(r => Convert.ToDecimal(r["Расход топлива"]))
                .ToList();

            if (values.Count == 0) return;

            decimal max = values.Max();
            int barWidth = area.Width / values.Count;

            using var pen = new Pen(Color.DarkBlue, 2);
            using var brush = new SolidBrush(Color.LightBlue);

            for (int i = 0; i < values.Count; i++)
            {
                int height = (int)(area.Height * values[i] / max);

                Rectangle bar = new Rectangle(
                    area.Left + i * barWidth + 5,
                    area.Bottom - height,
                    barWidth - 10,
                    height);

                g.FillRectangle(brush, bar);
                g.DrawRectangle(pen, bar);

                // 🔢 подпись значения
                string text = values[i].ToString("0.0");
                SizeF size = g.MeasureString(text, Font);
                g.DrawString(
                    text,
                    Font,
                    Brushes.Black,
                    bar.Left + (bar.Width - size.Width) / 2,
                    bar.Top - size.Height - 2);
            }

            g.DrawString("Диаграмма расхода топлива",
                Font, Brushes.Black, 10, 10);
        }

        // ================= DRIVERS =================
        // Гистограмма стажа
        private void DrawExperienceHistogram(Graphics g, Rectangle area)
        {
            var groups = view
                .Cast<DataRowView>()
                .Select(r => Convert.ToInt32(r["Стаж"]))
                .GroupBy(x => x / 5 * 5)
                .OrderBy(gp => gp.Key)
                .ToList();

            if (groups.Count == 0) return;

            int maxCount = groups.Max(gp => gp.Count());
            int barWidth = area.Width / groups.Count;

            using var pen = new Pen(Color.DarkGreen, 2);
            using var brush = new SolidBrush(Color.LightGreen);

            for (int i = 0; i < groups.Count; i++)
            {
                int height = area.Height * groups[i].Count() / maxCount;

                Rectangle bar = new Rectangle(
                    area.Left + i * barWidth + 6,
                    area.Bottom - height,
                    barWidth - 12,
                    height);

                g.FillRectangle(brush, bar);
                g.DrawRectangle(pen, bar);

                // 🔢 количество над столбцом
                string countText = groups[i].Count().ToString();
                SizeF countSize = g.MeasureString(countText, Font);
                g.DrawString(
                    countText,
                    Font,
                    Brushes.Black,
                    bar.Left + (bar.Width - countSize.Width) / 2,
                    bar.Top - countSize.Height - 2);

                // 📌 диапазон снизу
                g.DrawString(
                    $"{groups[i].Key}–{groups[i].Key + 4}",
                    Font,
                    Brushes.Black,
                    bar.Left,
                    area.Bottom + 5);
            }

            g.DrawString("Гистограмма стажа водителей",
                Font, Brushes.Black, 10, 10);
        }

        // ================= TRIPS =================
        // Линейный график расстояния
        private void DrawDistanceGraph(Graphics g, Rectangle area)
        {
            var values = view
                .Cast<DataRowView>()
                .Select(r => Convert.ToDecimal(r["Расстояние"]))
                .ToList();

            if (values.Count < 2) return;

            decimal max = values.Max();
            int stepX = area.Width / (values.Count - 1);

            using var pen = new Pen(Color.Red, 2);
            using var pointBrush = new SolidBrush(Color.DarkRed);

            Point? prev = null;

            for (int i = 0; i < values.Count; i++)
            {
                int x = area.Left + i * stepX;
                int y = area.Bottom - (int)(area.Height * values[i] / max);

                Point p = new Point(x, y);

                if (prev != null)
                    g.DrawLine(pen, prev.Value, p);

                // ● точка
                g.FillEllipse(pointBrush, x - 3, y - 3, 6, 6);

                // 🔢 подпись значения
                g.DrawString(
                    values[i].ToString("0"),
                    Font,
                    Brushes.Black,
                    x - 10,
                    y - 20);

                prev = p;
            }

            g.DrawString("График расстояний поездок",
                Font, Brushes.Black, 10, 10);
        }
    }
}
