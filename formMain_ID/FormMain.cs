using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using formMain_ID_Lib;

namespace formMain_ID
{
    public partial class FormMain : Form
    {
        private readonly DataService dataService_ID = new DataService();

        private DataTable currentTable_ID;
        private string currentSearchColumn_ID = string.Empty;

        private DataTable carsTable_ID;
        private DataTable driversTable_ID;
        private DataTable tripsTable_ID;

        private const string CarsPath_ID =
            @"C:\flyagIvan\Tyuiu.FlyagID.Sprint7\files\csv\Cars.csv";
        private const string DriversPath_ID =
            @"C:\flyagIvan\Tyuiu.FlyagID.Sprint7\files\csv\Drivers.csv";
        private const string TripsPath_ID =
            @"C:\flyagIvan\Tyuiu.FlyagID.Sprint7\files\csv\Trips.csv";

        public FormMain()
        {
            InitializeComponent();
            Text = "Автотранспортное предприятие";

            LoadAllTables_ID();
            ShowCars_ID();
        }

        private void menuUserGuide_ID_Click(object sender, EventArgs e)
        {
            using var guide = new FormUserGuide_ID();
            guide.ShowDialog(this);
        }

        // ================= ЗАГРУЗКА ВСЕХ ТАБЛИЦ =================

        private void LoadAllTables_ID()
        {
            carsTable_ID = dataService_ID.LoadCsv(
                CarsPath_ID,
                new[]
                {
                    "Номер", "Марка", "Состояние",
                    "Местонахождение", "Средняя скорость",
                    "Грузоподъёмность", "Расход топлива"
                });

            driversTable_ID = dataService_ID.LoadCsv(
                DriversPath_ID,
                new[]
                {
                    "Табельный номер", "Фамилия", "Имя",
                    "Отчество", "Дата рождения",
                    "Стаж", "Оклад"
                });

            tripsTable_ID = dataService_ID.LoadCsv(
                TripsPath_ID,
                new[]
                {
                    "ID", "Номер авто", "Табельный номер водителя",
                    "Дата выезда", "Дата прибытия",
                    "Маршрут", "Расстояние",
                    "Расход топлива", "Масса груза"
                });
        }

        // ================= ПОКАЗ ТАБЛИЦ =================

        private void ShowCars_ID()
        {
            currentTable_ID = carsTable_ID;
            dataGridViewMain_ID.DataSource = currentTable_ID;

            currentSearchColumn_ID = "Марка";
            labelCurrentTable_ID.Text = "Текущая таблица: Cars | Поиск по полю: Марка";
            SetMenuChecked_ID(menuItemCars_ID);
        }
        private void SetMenuChecked_ID(ToolStripMenuItem selected)
        {
            menuItemCars_ID.Checked = false;
            menuItemDrivers_ID.Checked = false;
            menuItemTrips_ID.Checked = false;
            selected.Checked = true;
        }
        private void ShowDrivers_ID()
        {
            currentTable_ID = driversTable_ID;
            dataGridViewMain_ID.DataSource = currentTable_ID;

            currentSearchColumn_ID = "Фамилия";
            labelCurrentTable_ID.Text = "Текущая таблица: Drivers | Поиск по полю: Фамилия";
            SetMenuChecked_ID(menuItemDrivers_ID);
        }

        private void ShowTrips_ID()
        {
            currentTable_ID = tripsTable_ID;
            dataGridViewMain_ID.DataSource = currentTable_ID;

            currentSearchColumn_ID = "Маршрут";
            labelCurrentTable_ID.Text = "Текущая таблица: Trips | Поиск по полю: Маршрут";
            SetMenuChecked_ID(menuItemTrips_ID);
        }

        // ================= CRUD =================

        private TableType_ID GetCurrentTableType_ID()
        {
            if (menuItemCars_ID.Checked) return TableType_ID.Cars;
            if (menuItemDrivers_ID.Checked) return TableType_ID.Drivers;
            return TableType_ID.Trips;
        }

        private void menuItemAdd_ID_Click(object sender, EventArgs e)
        {
            using var form = new FormEdit_ID(
                GetCurrentTableType_ID(),
                EditMode_ID.Add,
                carsTable_ID,
                driversTable_ID,
                tripsTable_ID);

            if (form.ShowDialog() == DialogResult.OK)
            {
                dataGridViewMain_ID.Refresh();
                SaveCurrentTableToCsv_ID();
            }
        }
        private void menuFilter_Click(object sender, EventArgs e)
        {
            if (currentTable_ID == null)
                return;

            using var filterForm =
                new FormFilter_ID(GetCurrentTableType_ID());

            if (filterForm.ShowDialog() == DialogResult.OK)
            {
                DataView view = currentTable_ID.DefaultView;

                if (string.IsNullOrWhiteSpace(filterForm.ResultFilter))
                {
                    // 🔄 Сброс фильтра
                    view.RowFilter = string.Empty;
                }
                else
                {
                    // ✅ Применение фильтра
                    view.RowFilter = filterForm.ResultFilter;
                }
            }
        }

        private void menuItemEdit_ID_Click(object sender, EventArgs e)
        {
            if (dataGridViewMain_ID.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для изменения");
                return;
            }

            DataRow row =
                ((DataRowView)dataGridViewMain_ID.CurrentRow.DataBoundItem).Row;

            using var form = new FormEdit_ID(
                GetCurrentTableType_ID(),
                EditMode_ID.Edit,
                carsTable_ID,
                driversTable_ID,
                tripsTable_ID,
                row);

            if (form.ShowDialog() == DialogResult.OK)
            {
                dataGridViewMain_ID.Refresh();
                SaveCurrentTableToCsv_ID();
            }
        }

        private void menuItemAbout_ID_Click(object sender, EventArgs e)
        {
            using FormAbout about = new FormAbout();
            about.ShowDialog(this);
        }

        private void menuItemDelete_ID_Click(object sender, EventArgs e)
        {
            if (dataGridViewMain_ID.CurrentRow == null) return;

            int index = dataGridViewMain_ID.CurrentRow.Index;
            currentTable_ID.Rows.RemoveAt(index);

            SaveCurrentTableToCsv_ID();
        }

        private void menuItemChart_ID_Click(object sender, EventArgs e)
        {
            if (currentTable_ID == null)
            {
                MessageBox.Show("Нет данных для построения графика");
                return;
            }

            using var form = new FormChart_ID(
                GetCurrentTableType_ID(),
                currentTable_ID.DefaultView);

            form.ShowDialog(this);
        }

        // ================= CSV =================

        private void SaveCurrentTableToCsv_ID()
        {
            if (menuItemCars_ID.Checked)
                dataService_ID.SaveCsv(CarsPath_ID, carsTable_ID);
            else if (menuItemDrivers_ID.Checked)
                dataService_ID.SaveCsv(DriversPath_ID, driversTable_ID);
            else
                dataService_ID.SaveCsv(TripsPath_ID, tripsTable_ID);
        }

        // ================= ПОИСК =================

        private void textBoxSearch_ID_TextChanged(object sender, EventArgs e)
        {
            if (currentTable_ID == null) return;

            currentTable_ID.DefaultView.RowFilter =
                $"[{currentSearchColumn_ID}] LIKE '%{textBoxSearch_ID.Text}%'";
        }

        private void buttonResetSearch_ID_Click(object sender, EventArgs e)
        {
            textBoxSearch_ID.Clear();
            currentTable_ID.DefaultView.RowFilter = string.Empty;
        }

        // ================= МЕНЮ =================

        private void menuItemCars_ID_Click(object sender, EventArgs e) => ShowCars_ID();
        private void menuItemDrivers_ID_Click(object sender, EventArgs e) => ShowDrivers_ID();
        private void menuItemTrips_ID_Click(object sender, EventArgs e) => ShowTrips_ID();
        private void menuItemExit_ID_Click(object sender, EventArgs e) => Close();
        private void menuFilter_ID_Click(object sender, EventArgs e)
        {
            if (currentTable_ID == null)
                return;

            using var filterForm =
                new FormFilter_ID(GetCurrentTableType_ID());

            if (filterForm.ShowDialog() == DialogResult.OK)
            {
                DataView view = currentTable_ID.DefaultView;

                if (string.IsNullOrWhiteSpace(filterForm.ResultFilter))
                {
                    // 🔄 Сброс фильтра
                    view.RowFilter = string.Empty;
                }
                else
                {
                    // ✅ Применение фильтра
                    view.RowFilter = filterForm.ResultFilter;
                }
            }
        }
    }
}
