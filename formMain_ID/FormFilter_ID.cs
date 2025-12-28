using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace formMain_ID
{
    public partial class FormFilter_ID : Form
    {
        private readonly TableType_ID tableType;

        public string ResultFilter { get; private set; }

        public FormFilter_ID(TableType_ID type)
        {
            InitializeComponent();

            tableType = type;

            InitForm();
            LoadSavedFilter();
            LoadControlsState(); // ⭐ ВОССТАНОВЛЕНИЕ
        }

        // ================= INIT =================

        private void InitForm()
        {
            panelCars.Visible = false;
            panelDrivers.Visible = false;
            panelTrips.Visible = false;

            switch (tableType)
            {
                case TableType_ID.Cars:
                    panelCars.Visible = true;
                    InitCars();
                    break;

                case TableType_ID.Drivers:
                    panelDrivers.Visible = true;
                    InitDrivers();
                    break;

                case TableType_ID.Trips:
                    panelTrips.Visible = true;
                    InitTrips();
                    break;
            }
        }

        private void LoadSavedFilter()
        {
            ResultFilter = tableType switch
            {
                TableType_ID.Cars => FilterState_ID.CarsFilter,
                TableType_ID.Drivers => FilterState_ID.DriversFilter,
                _ => FilterState_ID.TripsFilter
            };
        }

        // ================= LOAD CONTROLS =================

        private void LoadControlsState()
        {
            if (tableType == TableType_ID.Cars)
            {
                textCarNumber.Text = FilterState_ID.CarNumber;
                textBrand.Text = FilterState_ID.Brand;

                for (int i = 0; i < checkedState.Items.Count; i++)
                    checkedState.SetItemChecked(i, FilterState_ID.CarStates[i]);

                numSpeedFrom.Value = FilterState_ID.SpeedFrom;
                numSpeedTo.Value = FilterState_ID.SpeedTo;
                numLoadFrom.Value = FilterState_ID.LoadFrom;
                numLoadTo.Value = FilterState_ID.LoadTo;
                numFuelFrom.Value = FilterState_ID.FuelFrom;
                numFuelTo.Value = FilterState_ID.FuelTo;
            }
            else if (tableType == TableType_ID.Drivers)
            {
                numDriverFrom.Value = FilterState_ID.DriverFrom;
                numDriverTo.Value = FilterState_ID.DriverTo;
                textLastName.Text = FilterState_ID.LastName;
                textFirstName.Text = FilterState_ID.FirstName;
                textMiddleName.Text = FilterState_ID.MiddleName;

                if (FilterState_ID.BirthFrom.HasValue)
                    dateBirthFrom.Value = FilterState_ID.BirthFrom.Value;
                if (FilterState_ID.BirthTo.HasValue)
                    dateBirthTo.Value = FilterState_ID.BirthTo.Value;

                numExpFrom.Value = FilterState_ID.ExpFrom;
                numExpTo.Value = FilterState_ID.ExpTo;
                numSalaryFrom.Value = FilterState_ID.SalaryFrom;
                numSalaryTo.Value = FilterState_ID.SalaryTo;
            }
            else
            {
                numTripFrom.Value = FilterState_ID.TripFrom;
                numTripTo.Value = FilterState_ID.TripTo;
                textCar.Text = FilterState_ID.TripCar;
                textRoute.Text = FilterState_ID.Route;

                if (FilterState_ID.StartFrom.HasValue)
                    dateStartFrom.Value = FilterState_ID.StartFrom.Value;
                if (FilterState_ID.EndTo.HasValue)
                    dateEndTo.Value = FilterState_ID.EndTo.Value;

                numDistFrom.Value = FilterState_ID.DistFrom;
                numDistTo.Value = FilterState_ID.DistTo;
                numFuelTripFrom.Value = FilterState_ID.FuelTripFrom;
                numFuelTripTo.Value = FilterState_ID.FuelTripTo;
                numWeightFrom.Value = FilterState_ID.WeightFrom;
                numWeightTo.Value = FilterState_ID.WeightTo;
            }
        }

        // ================= CARS =================

        private void InitCars()
        {
            checkedState.Items.Clear();
            checkedState.Items.AddRange(new object[] { "Исправен", "Требует ТО", "Требует ремонта" });
        }

        private void InitDrivers() { }
        private void InitTrips() { }

        // ================= APPLY =================

        private void buttonApply_Click(object sender, EventArgs e)
        {
            SaveControlsState(); // ⭐ СОХРАНЕНИЕ

            ResultFilter = tableType switch
            {
                TableType_ID.Cars => BuildCarsFilter(),
                TableType_ID.Drivers => BuildDriversFilter(),
                _ => BuildTripsFilter()
            };

            SaveFilter();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void SaveControlsState()
        {
            if (tableType == TableType_ID.Cars)
            {
                FilterState_ID.CarNumber = textCarNumber.Text;
                FilterState_ID.Brand = textBrand.Text;

                for (int i = 0; i < checkedState.Items.Count; i++)
                    FilterState_ID.CarStates[i] = checkedState.GetItemChecked(i);

                FilterState_ID.SpeedFrom = numSpeedFrom.Value;
                FilterState_ID.SpeedTo = numSpeedTo.Value;
                FilterState_ID.LoadFrom = numLoadFrom.Value;
                FilterState_ID.LoadTo = numLoadTo.Value;
                FilterState_ID.FuelFrom = numFuelFrom.Value;
                FilterState_ID.FuelTo = numFuelTo.Value;
            }
            else if (tableType == TableType_ID.Drivers)
            {
                FilterState_ID.DriverFrom = numDriverFrom.Value;
                FilterState_ID.DriverTo = numDriverTo.Value;
                FilterState_ID.LastName = textLastName.Text;
                FilterState_ID.FirstName = textFirstName.Text;
                FilterState_ID.MiddleName = textMiddleName.Text;
                FilterState_ID.BirthFrom = dateBirthFrom.Value;
                FilterState_ID.BirthTo = dateBirthTo.Value;
                FilterState_ID.ExpFrom = numExpFrom.Value;
                FilterState_ID.ExpTo = numExpTo.Value;
                FilterState_ID.SalaryFrom = numSalaryFrom.Value;
                FilterState_ID.SalaryTo = numSalaryTo.Value;
            }
            else
            {
                FilterState_ID.TripFrom = numTripFrom.Value;
                FilterState_ID.TripTo = numTripTo.Value;
                FilterState_ID.TripCar = textCar.Text;
                FilterState_ID.Route = textRoute.Text;
                FilterState_ID.StartFrom = dateStartFrom.Value;
                FilterState_ID.EndTo = dateEndTo.Value;
                FilterState_ID.DistFrom = numDistFrom.Value;
                FilterState_ID.DistTo = numDistTo.Value;
                FilterState_ID.FuelTripFrom = numFuelTripFrom.Value;
                FilterState_ID.FuelTripTo = numFuelTripTo.Value;
                FilterState_ID.WeightFrom = numWeightFrom.Value;
                FilterState_ID.WeightTo = numWeightTo.Value;
            }
        }

        // ================= RESET =================

        private void buttonReset_Click(object sender, EventArgs e)
        {
            if (tableType == TableType_ID.Cars)
                FilterState_ID.ClearCars();
            else if (tableType == TableType_ID.Drivers)
                FilterState_ID.ClearDrivers();
            else
                FilterState_ID.ClearTrips();

            ResultFilter = string.Empty;

            DialogResult = DialogResult.OK;
            Close();
        }

        private string BuildCarsFilter()
        {
            var sb = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(textCarNumber.Text))
                sb.Append($"Номер LIKE '%{textCarNumber.Text}%' AND ");

            if (!string.IsNullOrWhiteSpace(textBrand.Text))
                sb.Append($"Марка LIKE '%{textBrand.Text}%' AND ");

            if (checkedState != null && checkedState.CheckedItems.Count > 0)
            {
                var states = checkedState.CheckedItems
                    .Cast<string>()
                    .Select(s => $"Состояние = '{s}'");

                sb.Append("(" + string.Join(" OR ", states) + ") AND ");
            }

            if (numSpeedFrom.Value > 0 || numSpeedTo.Value > 0)
            {
                decimal from = numSpeedFrom.Value;
                decimal to = numSpeedTo.Value == 0 ? decimal.MaxValue : numSpeedTo.Value;

                sb.Append($"CONVERT([Средняя скорость], 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT([Средняя скорость], 'System.Decimal') <= {to} AND ");
            }

            if (numLoadFrom.Value > 0 || numLoadTo.Value > 0)
            {
                decimal from = numLoadFrom.Value;
                decimal to = numLoadTo.Value == 0 ? decimal.MaxValue : numLoadTo.Value;

                sb.Append($"CONVERT([Грузоподъёмность], 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT([Грузоподъёмность], 'System.Decimal') <= {to} AND ");
            }

            if (numFuelFrom.Value > 0 || numFuelTo.Value > 0)
            {
                decimal from = numFuelFrom.Value;
                decimal to = numFuelTo.Value == 0 ? decimal.MaxValue : numFuelTo.Value;

                sb.Append($"CONVERT([Расход топлива], 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT([Расход топлива], 'System.Decimal') <= {to} AND ");
            }

            return TrimAnd(sb);
        }

        private string BuildDriversFilter()
        {
            var sb = new StringBuilder();

            if (numDriverFrom.Value > 0 || numDriverTo.Value > 0)
            {
                decimal from = numDriverFrom.Value;
                decimal to = numDriverTo.Value == 0 ? decimal.MaxValue : numDriverTo.Value;

                sb.Append($"CONVERT([Табельный номер], 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT([Табельный номер], 'System.Decimal') <= {to} AND ");
            }

            if (!string.IsNullOrWhiteSpace(textLastName.Text))
                sb.Append($"Фамилия LIKE '%{textLastName.Text}%' AND ");

            if (!string.IsNullOrWhiteSpace(textFirstName.Text))
                sb.Append($"Имя LIKE '%{textFirstName.Text}%' AND ");

            if (!string.IsNullOrWhiteSpace(textMiddleName.Text))
                sb.Append($"Отчество LIKE '%{textMiddleName.Text}%' AND ");

            if (dateBirthFrom.Value.Date != DateTime.Today ||
                dateBirthTo.Value.Date != DateTime.Today)
            {
                sb.Append($"[Дата рождения] >= #{dateBirthFrom.Value:yyyy-MM-dd}# AND ");
                sb.Append($"[Дата рождения] <= #{dateBirthTo.Value:yyyy-MM-dd}# AND ");
            }

            if (numExpFrom.Value > 0 || numExpTo.Value > 0)
            {
                decimal from = numExpFrom.Value;
                decimal to = numExpTo.Value == 0 ? decimal.MaxValue : numExpTo.Value;

                sb.Append($"CONVERT(Стаж, 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT(Стаж, 'System.Decimal') <= {to} AND ");
            }

            if (numSalaryFrom.Value > 0 || numSalaryTo.Value > 0)
            {
                decimal from = numSalaryFrom.Value;
                decimal to = numSalaryTo.Value == 0 ? decimal.MaxValue : numSalaryTo.Value;

                sb.Append($"CONVERT(Оклад, 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT(Оклад, 'System.Decimal') <= {to} AND ");
            }

            return TrimAnd(sb);
        }

        private string BuildTripsFilter()
        {
            var sb = new StringBuilder();

            if (numTripFrom.Value > 0 || numTripTo.Value > 0)
            {
                decimal from = numTripFrom.Value;
                decimal to = numTripTo.Value == 0 ? decimal.MaxValue : numTripTo.Value;

                sb.Append($"CONVERT(ID, 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT(ID, 'System.Decimal') <= {to} AND ");
            }

            if (!string.IsNullOrWhiteSpace(textCar.Text))
                sb.Append($"[Номер авто] LIKE '%{textCar.Text}%' AND ");

            if (dateStartFrom.Value.Date != DateTime.Today ||
                dateEndTo.Value.Date != DateTime.Today)
            {
                sb.Append($"[Дата выезда] >= #{dateStartFrom.Value:yyyy-MM-dd}# AND ");
                sb.Append($"[Дата прибытия] <= #{dateEndTo.Value:yyyy-MM-dd}# AND ");
            }

            if (!string.IsNullOrWhiteSpace(textRoute.Text))
                sb.Append($"Маршрут LIKE '%{textRoute.Text}%' AND ");

            if (numDistFrom.Value > 0 || numDistTo.Value > 0)
            {
                decimal from = numDistFrom.Value;
                decimal to = numDistTo.Value == 0 ? decimal.MaxValue : numDistTo.Value;

                sb.Append($"CONVERT(Расстояние, 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT(Расстояние, 'System.Decimal') <= {to} AND ");
            }

            if (numFuelTripFrom.Value > 0 || numFuelTripTo.Value > 0)
            {
                decimal from = numFuelTripFrom.Value;
                decimal to = numFuelTripTo.Value == 0 ? decimal.MaxValue : numFuelTripTo.Value;

                sb.Append($"CONVERT([Расход топлива], 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT([Расход топлива], 'System.Decimal') <= {to} AND ");
            }

            if (numWeightFrom.Value > 0 || numWeightTo.Value > 0)
            {
                decimal from = numWeightFrom.Value;
                decimal to = numWeightTo.Value == 0 ? decimal.MaxValue : numWeightTo.Value;

                sb.Append($"CONVERT([Масса груза], 'System.Decimal') >= {from} AND ");
                sb.Append($"CONVERT([Масса груза], 'System.Decimal') <= {to} AND ");
            }

            return TrimAnd(sb);
        }

        private void SaveFilter()
        {
            switch (tableType)
            {
                case TableType_ID.Cars:
                    FilterState_ID.CarsFilter = ResultFilter;
                    break;

                case TableType_ID.Drivers:
                    FilterState_ID.DriversFilter = ResultFilter;
                    break;

                case TableType_ID.Trips:
                    FilterState_ID.TripsFilter = ResultFilter;
                    break;
            }
        }

        private static string TrimAnd(StringBuilder sb)
        {
            return sb.Length > 5
                ? sb.ToString(0, sb.Length - 5)
                : string.Empty;
        }
    }
}
