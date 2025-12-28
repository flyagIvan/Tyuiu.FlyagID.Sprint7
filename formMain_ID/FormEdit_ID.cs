using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace formMain_ID
{
    public enum TableType_ID { Cars, Drivers, Trips }
    public enum EditMode_ID { Add, Edit }

    public partial class FormEdit_ID : Form
    {
        private readonly TableType_ID tableType;
        private readonly EditMode_ID editMode;

        private readonly DataTable carsTable;
        private readonly DataTable driversTable;
        private readonly DataTable tripsTable;
        private readonly DataRow editRow;

        public FormEdit_ID(
            TableType_ID tableType,
            EditMode_ID mode,
            DataTable cars,
            DataTable drivers,
            DataTable trips,
            DataRow row = null)
        {
            InitializeComponent();

            this.tableType = tableType;
            editMode = mode;

            carsTable = cars;
            driversTable = drivers;
            tripsTable = trips;
            editRow = row;

            InitLimits();
            InitDates();
            InitForm();
        }

        // ================= INIT =================

        private void InitLimits()
        {
            numericSpeed_ID.Maximum = 300;
            numericLoad_ID.Maximum = 100000;
            numericFuel_ID.Maximum = 100;

            numericExperience_ID.Maximum = 80;
            numericSalary_ID.Maximum = 1_000_000;

            numericDistance_ID.Maximum = 100000;
            numericFuelTrip_ID.Maximum = 1000;
            numericWeight_ID.Maximum = 100000;
        }

        private void InitDates()
        {
            dateBirth_ID.CustomFormat = "yyyy-MM-dd";
            dateBirth_ID.Format = DateTimePickerFormat.Custom;

            dateStart_ID.CustomFormat = "yyyy-MM-dd";
            dateStart_ID.Format = DateTimePickerFormat.Custom;

            dateEnd_ID.CustomFormat = "yyyy-MM-dd";
            dateEnd_ID.Format = DateTimePickerFormat.Custom;
        }

        private void InitForm()
        {
            panelCars_ID.Visible = false;
            panelDrivers_ID.Visible = false;
            panelTrips_ID.Visible = false;

            if (tableType == TableType_ID.Cars)
            {
                panelCars_ID.Visible = true;
                InitCars();
            }
            else if (tableType == TableType_ID.Drivers)
            {
                panelDrivers_ID.Visible = true;
                InitDrivers();
            }
            else
            {
                panelTrips_ID.Visible = true;
                InitTrips();
            }
        }

        // ================= CARS =================

        private void InitCars()
        {
            checkedListBoxState_ID.Items.AddRange(
                new[] { "Исправен", "Требует ТО", "Требует ремонта" });

            checkedListBoxState_ID.ItemCheck += (s, e) =>
            {
                for (int i = 0; i < checkedListBoxState_ID.Items.Count; i++)
                    if (i != e.Index)
                        checkedListBoxState_ID.SetItemChecked(i, false);
            };

            if (editMode == EditMode_ID.Add)
            {
                labelCarId_ID.Text = GenerateCarNumber();
                checkedListBoxState_ID.SetItemChecked(0, true);
            }
            else
            {
                labelCarId_ID.Text = editRow["Номер"].ToString();
                textBoxBrand_ID.Text = editRow["Марка"].ToString();
                textBoxLocation_ID.Text = editRow["Местонахождение"].ToString();

                numericSpeed_ID.Value = Convert.ToDecimal(editRow["Средняя скорость"]);
                numericLoad_ID.Value = Convert.ToDecimal(editRow["Грузоподъёмность"]);
                numericFuel_ID.Value = Convert.ToDecimal(editRow["Расход топлива"]);

                string state = editRow["Состояние"].ToString();
                for (int i = 0; i < checkedListBoxState_ID.Items.Count; i++)
                    if (checkedListBoxState_ID.Items[i].ToString() == state)
                        checkedListBoxState_ID.SetItemChecked(i, true);
            }
        }

        private string GenerateCarNumber()
        {
            const string letters = "ABEKMHOPCTYX";
            Random r = new Random();
            return $"{letters[r.Next(letters.Length)]}{r.Next(100, 999)}{letters[r.Next(letters.Length)]}{letters[r.Next(letters.Length)]}72";
        }

        // ================= DRIVERS =================

        private void InitDrivers()
        {
            labelDriverId_ID.Text = editMode == EditMode_ID.Add
                ? (driversTable.AsEnumerable().Max(r => Convert.ToInt32(r["Табельный номер"])) + 1).ToString()
                : editRow["Табельный номер"].ToString();

            if (editMode == EditMode_ID.Edit)
            {
                textBoxLastName_ID.Text = editRow["Фамилия"].ToString();
                textBoxFirstName_ID.Text = editRow["Имя"].ToString();
                textBoxMiddleName_ID.Text = editRow["Отчество"].ToString();
                dateBirth_ID.Value = Convert.ToDateTime(editRow["Дата рождения"]);
                numericExperience_ID.Value = Convert.ToDecimal(editRow["Стаж"]);
                numericSalary_ID.Value = Convert.ToDecimal(editRow["Оклад"]);
            }
        }

        // ================= TRIPS =================

        private void InitTrips()
        {
            labelTripId_ID.Text = editMode == EditMode_ID.Add
                ? (tripsTable.AsEnumerable().Max(r => Convert.ToInt32(r["ID"])) + 1).ToString()
                : editRow["ID"].ToString();

            comboCar_ID.Items.AddRange(
                carsTable.AsEnumerable().Select(r => r["Номер"].ToString()).ToArray());

            comboDriver_ID.Items.AddRange(
                driversTable.AsEnumerable().Select(r => r["Табельный номер"].ToString()).ToArray());

            if (editMode == EditMode_ID.Edit)
            {
                comboCar_ID.Text = editRow["Номер авто"].ToString();
                comboDriver_ID.Text = editRow["Табельный номер водителя"].ToString();
                dateStart_ID.Value = Convert.ToDateTime(editRow["Дата выезда"]);
                dateEnd_ID.Value = Convert.ToDateTime(editRow["Дата прибытия"]);
                textBoxRoute_ID.Text = editRow["Маршрут"].ToString();
                numericDistance_ID.Value = Convert.ToDecimal(editRow["Расстояние"]);
                numericFuelTrip_ID.Value = Convert.ToDecimal(editRow["Расход топлива"]);
                numericWeight_ID.Value = Convert.ToDecimal(editRow["Масса груза"]);
            }
        }

        // ================= SAVE =================

        private void buttonSave_ID_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
            {
                MessageBox.Show("Заполните все обязательные поля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable table = tableType switch
            {
                TableType_ID.Cars => carsTable,
                TableType_ID.Drivers => driversTable,
                _ => tripsTable
            };

            DataRow row = editMode == EditMode_ID.Add ? table.NewRow() : editRow;

            if (tableType == TableType_ID.Cars)
            {
                row["Номер"] = labelCarId_ID.Text;
                row["Марка"] = textBoxBrand_ID.Text;
                row["Состояние"] = checkedListBoxState_ID.CheckedItems[0].ToString();
                row["Местонахождение"] = textBoxLocation_ID.Text;
                row["Средняя скорость"] = numericSpeed_ID.Value;
                row["Грузоподъёмность"] = numericLoad_ID.Value;
                row["Расход топлива"] = numericFuel_ID.Value;
            }
            else if (tableType == TableType_ID.Drivers)
            {
                row["Табельный номер"] = labelDriverId_ID.Text;
                row["Фамилия"] = textBoxLastName_ID.Text;
                row["Имя"] = textBoxFirstName_ID.Text;
                row["Отчество"] = textBoxMiddleName_ID.Text;
                row["Дата рождения"] = dateBirth_ID.Value.ToString("yyyy-MM-dd");
                row["Стаж"] = numericExperience_ID.Value;
                row["Оклад"] = numericSalary_ID.Value;
            }
            else
            {
                row["ID"] = labelTripId_ID.Text;
                row["Номер авто"] = comboCar_ID.Text;
                row["Табельный номер водителя"] = comboDriver_ID.Text;
                row["Дата выезда"] = dateStart_ID.Value.ToString("yyyy-MM-dd");
                row["Дата прибытия"] = dateEnd_ID.Value.ToString("yyyy-MM-dd");
                row["Маршрут"] = textBoxRoute_ID.Text;
                row["Расстояние"] = numericDistance_ID.Value;
                row["Расход топлива"] = numericFuelTrip_ID.Value;
                row["Масса груза"] = numericWeight_ID.Value;
            }

            if (editMode == EditMode_ID.Add)
                table.Rows.Add(row);

            DialogResult = DialogResult.OK;
            Close();
        }

        private bool ValidateFields()
        {
            if (tableType == TableType_ID.Cars)
                return !string.IsNullOrWhiteSpace(textBoxBrand_ID.Text)
                    && !string.IsNullOrWhiteSpace(textBoxLocation_ID.Text)
                    && checkedListBoxState_ID.CheckedItems.Count == 1;

            if (tableType == TableType_ID.Drivers)
                return !string.IsNullOrWhiteSpace(textBoxLastName_ID.Text)
                    && !string.IsNullOrWhiteSpace(textBoxFirstName_ID.Text)
                    && !string.IsNullOrWhiteSpace(textBoxMiddleName_ID.Text);

            return comboCar_ID.SelectedIndex >= 0
                && comboDriver_ID.SelectedIndex >= 0
                && !string.IsNullOrWhiteSpace(textBoxRoute_ID.Text);
        }

        private void buttonCancel_ID_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
