
using System.Data;

namespace formMain_ID
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        // ===== MENU =====
        private MenuStrip menuStripMain_ID;
        private ToolStripMenuItem menuItemMain_ID;
        private ToolStripMenuItem menuItemCars_ID;
        private ToolStripMenuItem menuItemDrivers_ID;
        private ToolStripMenuItem menuItemTrips_ID;
        private ToolStripMenuItem menuItemStatistics_ID;
        private ToolStripMenuItem menuItemChart_ID;

        private ToolStripMenuItem menuItemTools_ID;
        private ToolStripMenuItem menuItemAdd_ID;
        private ToolStripMenuItem menuItemEdit_ID;
        private ToolStripMenuItem menuItemDelete_ID;

        private ToolStripMenuItem menuItemFilter_ID;

        private ToolStripMenuItem menuItemAbout_ID;
        private ToolStripMenuItem menuItemExit_ID;
        private ToolStripMenuItem menuItemExportCsv_ID;
        private ToolStripMenuItem menuUserGuide_ID;
        private ToolStripMenuItem menuHelp_ID;


        // ===== TOP PANEL =====
        private Panel panelTop_ID;
        private FlowLayoutPanel flowSearch_ID;
        private Label labelCurrentTable_ID;
        private Label labelSearch_ID;
        private TextBox textBoxSearch_ID;
        private Button buttonResetSearch_ID;

        // ===== GRID =====
        private DataGridView dataGridViewMain_ID;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            // ================= MENU =================
            menuStripMain_ID = new MenuStrip();

            menuItemMain_ID = new ToolStripMenuItem("Главная");
            menuItemCars_ID = new ToolStripMenuItem("Cars", null, menuItemCars_ID_Click) { Checked = true };
            menuItemDrivers_ID = new ToolStripMenuItem("Drivers", null, menuItemDrivers_ID_Click);
            menuItemTrips_ID = new ToolStripMenuItem("Trips", null, menuItemTrips_ID_Click);

            // === Tools ===
            menuItemTools_ID = new ToolStripMenuItem("Инструменты");
            menuItemAdd_ID = new ToolStripMenuItem("Добавить", null, menuItemAdd_ID_Click);
            menuItemEdit_ID = new ToolStripMenuItem("Изменить", null, menuItemEdit_ID_Click);
            menuItemDelete_ID = new ToolStripMenuItem("Удалить запись", null, menuItemDelete_ID_Click);
            menuItemFilter_ID = new ToolStripMenuItem("Фильтр", null, menuFilter_Click);
            menuItemStatistics_ID =
                new ToolStripMenuItem("Статистика", null, menuItemStatistics_ID_Click);
            menuItemExportCsv_ID =
    new ToolStripMenuItem("Экспорт в CSV", null, menuItemExportCsv_ID_Click);
            menuItemChart_ID =
    new ToolStripMenuItem("График", null, menuItemChart_ID_Click);


            menuItemTools_ID.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuItemAdd_ID,
                menuItemEdit_ID,
                menuItemDelete_ID,
                menuItemStatistics_ID,
                    menuItemChart_ID,

                    menuItemExportCsv_ID,
                new ToolStripSeparator(),

                menuItemFilter_ID
            });

            menuItemAbout_ID = new ToolStripMenuItem("О программе", null, menuItemAbout_ID_Click);

            menuHelp_ID = new ToolStripMenuItem("Справка");

            menuUserGuide_ID = new ToolStripMenuItem("Руководство пользователя");

            menuHelp_ID.DropDownItems.Add(menuUserGuide_ID);
            menuStripMain_ID.Items.Add(menuHelp_ID);

            menuUserGuide_ID.Click += menuUserGuide_ID_Click;

            menuItemExit_ID = new ToolStripMenuItem("Выход", null, menuItemExit_ID_Click);

            // === DropDown Главная ===
            menuItemMain_ID.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuItemCars_ID,
                menuItemDrivers_ID,
                menuItemTrips_ID
            });

            // === Главное меню ===
            menuStripMain_ID.Items.AddRange(new ToolStripItem[]
            {
                menuItemMain_ID,
                menuItemTools_ID, menuHelp_ID,
                menuItemAbout_ID,
                menuItemExit_ID
            });

            menuStripMain_ID.Dock = DockStyle.Top;

            // ================= TOP PANEL =================
            panelTop_ID = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45,
                Padding = new Padding(10, 8, 10, 8)
            };

            flowSearch_ID = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = false
            };

            labelCurrentTable_ID = new Label
            {
                AutoSize = true,
                Text = "Текущая таблица: Cars | Поиск по полю: Марка",
                Margin = new Padding(0, 6, 20, 0)
            };

            labelSearch_ID = new Label
            {
                AutoSize = true,
                Text = "Поиск:",
                Margin = new Padding(0, 6, 5, 0)
            };

            textBoxSearch_ID = new TextBox { Width = 220 };
            textBoxSearch_ID.TextChanged += textBoxSearch_ID_TextChanged;

            buttonResetSearch_ID = new Button
            {
                Text = "Сброс",
                Width = 100,
                Height = 30,
                Margin = new Padding(10, 0, 0, 0)
            };
            buttonResetSearch_ID.Click += buttonResetSearch_ID_Click;

            flowSearch_ID.Controls.Add(labelCurrentTable_ID);
            flowSearch_ID.Controls.Add(labelSearch_ID);
            flowSearch_ID.Controls.Add(textBoxSearch_ID);
            flowSearch_ID.Controls.Add(buttonResetSearch_ID);

            panelTop_ID.Controls.Add(flowSearch_ID);

            // ================= DATAGRIDVIEW =================
            dataGridViewMain_ID = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            // ================= FORM =================
            Controls.Add(dataGridViewMain_ID);
            Controls.Add(panelTop_ID);
            Controls.Add(menuStripMain_ID);

            MainMenuStrip = menuStripMain_ID;
            ClientSize = new System.Drawing.Size(1100, 650);
            Text = "Автотранспортное предприятие";
        }

        private void menuItemStatistics_ID_Click(object sender, EventArgs e)
        {
            if (currentTable_ID == null || currentTable_ID.DefaultView.Count == 0)
            {
                MessageBox.Show("Нет данных для статистики");
                return;
            }

            string statText;
            string tableName;

            var view = currentTable_ID.DefaultView;

            if (menuItemCars_ID.Checked)
            {
                tableName = "Cars";

                int count = view.Count;

                string popularBrand = view.ToTable()
                    .AsEnumerable()
                    .GroupBy(r => r["Марка"].ToString())
                    .OrderByDescending(g => g.Count())
                    .First().Key;

                string popularLocation = view.ToTable()
                    .AsEnumerable()
                    .GroupBy(r => r["Местонахождение"].ToString())
                    .OrderByDescending(g => g.Count())
                    .First().Key;

                decimal maxSpeed = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDecimal(r["Средняя скорость"]));

                decimal minSpeed = view.ToTable().AsEnumerable()
                    .Min(r => Convert.ToDecimal(r["Средняя скорость"]));

                decimal maxFuel = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDecimal(r["Расход топлива"]));

                statText =
        $@"Статистика по таблице Cars

Количество записей: {count}
Популярная марка: {popularBrand}
Популярное местонахождение: {popularLocation}
Максимальная средняя скорость: {maxSpeed}
Минимальная средняя скорость: {minSpeed}
Максимальный расход топлива: {maxFuel}";
            }
            else if (menuItemDrivers_ID.Checked)
            {
                tableName = "Drivers";

                int count = view.Count;

                decimal minExp = view.ToTable().AsEnumerable()
                    .Min(r => Convert.ToDecimal(r["Стаж"]));

                decimal maxExp = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDecimal(r["Стаж"]));

                decimal avgExp = view.ToTable().AsEnumerable()
                    .Average(r => Convert.ToDecimal(r["Стаж"]));

                decimal minSalary = view.ToTable().AsEnumerable()
                    .Min(r => Convert.ToDecimal(r["Оклад"]));

                decimal maxSalary = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDecimal(r["Оклад"]));

                decimal avgSalary = view.ToTable().AsEnumerable()
                    .Average(r => Convert.ToDecimal(r["Оклад"]));

                statText =
        $@"Статистика по таблице Drivers

Количество записей: {count}
Минимальный стаж: {minExp}
Максимальный стаж: {maxExp}
Средний стаж: {avgExp:F2}

Минимальный оклад: {minSalary}
Максимальный оклад: {maxSalary}
Средний оклад: {avgSalary:F2}";
            }
            else
            {
                tableName = "Trips";

                int count = view.Count;

                DateTime lastArrival = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDateTime(r["Дата прибытия"]));

                string popularRoute = view.ToTable().AsEnumerable()
                    .GroupBy(r => r["Маршрут"].ToString())
                    .OrderByDescending(g => g.Count())
                    .First().Key;

                decimal minDist = view.ToTable().AsEnumerable()
                    .Min(r => Convert.ToDecimal(r["Расстояние"]));

                decimal maxDist = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDecimal(r["Расстояние"]));

                decimal maxFuel = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDecimal(r["Расход топлива"]));

                decimal minWeight = view.ToTable().AsEnumerable()
                    .Min(r => Convert.ToDecimal(r["Масса груза"]));

                decimal maxWeight = view.ToTable().AsEnumerable()
                    .Max(r => Convert.ToDecimal(r["Масса груза"]));

                statText =
        $@"Статистика по таблице Trips

Количество записей: {count}
Последняя дата прибытия: {lastArrival:dd.MM.yyyy}
Популярный маршрут: {popularRoute}

Минимальное расстояние: {minDist}
Максимальное расстояние: {maxDist}
Максимальный расход топлива: {maxFuel}

Минимальная масса груза: {minWeight}
Максимальная масса груза: {maxWeight}";
            }

            var result = MessageBox.Show(
                statText + "\n\nСохранить статистику?",
                "Статистика",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                using SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Текстовые файлы (*.txt)|*.txt",
                    FileName = $"Статистика_{tableName}_{DateTime.Now:yyyyMMdd}.txt"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(sfd.FileName, statText);
                }
            }
        }

        private void menuItemExportCsv_ID_Click(object sender, EventArgs e)
        {
            if (currentTable_ID == null)
            {
                MessageBox.Show("Нет данных для экспорта");
                return;
            }

            string tableName =
                menuItemCars_ID.Checked ? "Cars" :
                menuItemDrivers_ID.Checked ? "Drivers" :
                "Trips";

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv",
                Title = "Экспорт таблицы в CSV",
                FileName = $"Export_{tableName}_{DateTime.Now:yyyy-MM-dd}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                ExportViewToCsv(currentTable_ID.DefaultView, sfd.FileName);

                MessageBox.Show(
                    "Экспорт успешно выполнен",
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка экспорта:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ExportViewToCsv(DataView view, string path)
        {
            using var writer = new System.IO.StreamWriter(path, false, System.Text.Encoding.UTF8);

            // ===== Заголовки =====
            var headers = view.Table.Columns
                .Cast<DataColumn>()
                .Select(c => c.ColumnName);

            writer.WriteLine(string.Join(";", headers));

            // ===== Данные (с учётом фильтра!) =====
            foreach (DataRowView rowView in view)
            {
                var values = rowView.Row.ItemArray
                    .Select(v => v.ToString());

                writer.WriteLine(string.Join(";", values));
            }
        }
    }
}