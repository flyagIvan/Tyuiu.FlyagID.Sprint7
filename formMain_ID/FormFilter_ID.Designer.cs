using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace formMain_ID
{
    partial class FormFilter_ID
    {
        private Panel panelCars, panelDrivers, panelTrips;
        private Button buttonApply, buttonReset;

        // ===== CARS =====
        private TextBox textCarNumber, textBrand;
        private CheckedListBox checkedState;
        private NumericUpDown numSpeedFrom, numSpeedTo;
        private NumericUpDown numLoadFrom, numLoadTo;
        private NumericUpDown numFuelFrom, numFuelTo;

        // ===== DRIVERS =====
        private NumericUpDown numDriverFrom, numDriverTo;
        private TextBox textLastName, textFirstName, textMiddleName;
        private DateTimePicker dateBirthFrom, dateBirthTo;
        private NumericUpDown numExpFrom, numExpTo;
        private NumericUpDown numSalaryFrom, numSalaryTo;

        // ===== TRIPS =====
        private NumericUpDown numTripFrom, numTripTo;
        private TextBox textCar, textRoute;
        private DateTimePicker dateStartFrom, dateEndTo;
        private NumericUpDown numDistFrom, numDistTo;
        private NumericUpDown numFuelTripFrom, numFuelTripTo;
        private NumericUpDown numWeightFrom, numWeightTo;

        private void InitializeComponent()
        {
            // ===== PANELS =====
            panelCars = new Panel { Dock = DockStyle.Top, Height = 300 };
            panelDrivers = new Panel { Dock = DockStyle.Top, Height = 320, Visible = false };
            panelTrips = new Panel { Dock = DockStyle.Top, Height = 320, Visible = false };

            // ===== BUTTONS =====
            buttonApply = new Button { Text = "Применить", Dock = DockStyle.Bottom, Height = 35 };
            buttonReset = new Button { Text = "Сбросить фильтр", Dock = DockStyle.Bottom, Height = 35 };

            buttonApply.Click += buttonApply_Click;
            buttonReset.Click += buttonReset_Click;

            // =========================================================
            // ========================= CARS ==========================
            // =========================================================

            panelCars.Controls.Add(new Label { Text = "Номер авто", Location = new Point(20, 5) });
            textCarNumber = new TextBox { Location = new Point(20, 25), Width = 200 };

            panelCars.Controls.Add(new Label { Text = "Марка", Location = new Point(20, 55) });
            textBrand = new TextBox { Location = new Point(20, 75), Width = 200 };

            panelCars.Controls.Add(new Label { Text = "Состояние", Location = new Point(20, 105) });
            checkedState = new CheckedListBox
            {
                Location = new Point(20, 125),
                Size = new Size(200, 70),
                CheckOnClick = true
            };

            panelCars.Controls.Add(new Label { Text = "Средняя скорость (от / до)", Location = new Point(250, 5) });
            numSpeedFrom = new NumericUpDown { Location = new Point(250, 25), Width = 80 };
            numSpeedTo = new NumericUpDown { Location = new Point(340, 25), Width = 80 };

            panelCars.Controls.Add(new Label { Text = "Грузоподъёмность (от / до)", Location = new Point(250, 55) });
            numLoadFrom = new NumericUpDown { Location = new Point(250, 75), Width = 80 };
            numLoadTo = new NumericUpDown { Location = new Point(340, 75), Width = 80 };

            panelCars.Controls.Add(new Label { Text = "Расход топлива (от / до)", Location = new Point(250, 105) });
            numFuelFrom = new NumericUpDown { Location = new Point(250, 125), Width = 80 };
            numFuelTo = new NumericUpDown { Location = new Point(340, 125), Width = 80 };

            panelCars.Controls.AddRange(new Control[]
            {
                textCarNumber, textBrand, checkedState,
                numSpeedFrom, numSpeedTo,
                numLoadFrom, numLoadTo,
                numFuelFrom, numFuelTo
            });

            // =========================================================
            // ======================== DRIVERS ========================
            // =========================================================

            panelDrivers.Controls.Add(new Label { Text = "Табельный номер (от / до)", Location = new Point(20, 5) });
            numDriverFrom = new NumericUpDown { Location = new Point(20, 25), Width = 80 };
            numDriverTo = new NumericUpDown { Location = new Point(110, 25), Width = 80 };

            panelDrivers.Controls.Add(new Label { Text = "Фамилия", Location = new Point(20, 55) });
            textLastName = new TextBox { Location = new Point(20, 75), Width = 200 };

            panelDrivers.Controls.Add(new Label { Text = "Имя", Location = new Point(20, 105) });
            textFirstName = new TextBox { Location = new Point(20, 125), Width = 200 };

            panelDrivers.Controls.Add(new Label { Text = "Отчество", Location = new Point(20, 155) });
            textMiddleName = new TextBox { Location = new Point(20, 175), Width = 200 };

            panelDrivers.Controls.Add(new Label { Text = "Дата рождения (от / до)", Location = new Point(250, 5) });
            dateBirthFrom = new DateTimePicker { Location = new Point(250, 25), Width = 140 };
            dateBirthTo = new DateTimePicker { Location = new Point(400, 25), Width = 140 };

            panelDrivers.Controls.Add(new Label { Text = "Стаж (от / до)", Location = new Point(250, 55) });
            numExpFrom = new NumericUpDown { Location = new Point(250, 75), Width = 80 };
            numExpTo = new NumericUpDown { Location = new Point(340, 75), Width = 80 };

            panelDrivers.Controls.Add(new Label { Text = "Оклад (от / до)", Location = new Point(250, 105) });
            numSalaryFrom = new NumericUpDown { Location = new Point(250, 125), Width = 80 };
            numSalaryTo = new NumericUpDown { Location = new Point(340, 125), Width = 80 };

            panelDrivers.Controls.AddRange(new Control[]
            {
                numDriverFrom, numDriverTo,
                textLastName, textFirstName, textMiddleName,
                dateBirthFrom, dateBirthTo,
                numExpFrom, numExpTo,
                numSalaryFrom, numSalaryTo
            });

            // =========================================================
            // ========================= TRIPS =========================
            // =========================================================

            panelTrips.Controls.Add(new Label { Text = "ID рейса (от / до)", Location = new Point(20, 5) });
            numTripFrom = new NumericUpDown { Location = new Point(20, 25), Width = 80 };
            numTripTo = new NumericUpDown { Location = new Point(110, 25), Width = 80 };

            panelTrips.Controls.Add(new Label { Text = "Номер авто", Location = new Point(20, 55) });
            textCar = new TextBox { Location = new Point(20, 75), Width = 200 };

            panelTrips.Controls.Add(new Label { Text = "Дата выезда / прибытия", Location = new Point(250, 5) });
            dateStartFrom = new DateTimePicker { Location = new Point(250, 25), Width = 140 };
            dateEndTo = new DateTimePicker { Location = new Point(400, 25), Width = 140 };

            panelTrips.Controls.Add(new Label { Text = "Маршрут", Location = new Point(20, 105) });
            textRoute = new TextBox { Location = new Point(20, 125), Width = 420 };

            panelTrips.Controls.Add(new Label { Text = "Расстояние (от / до)", Location = new Point(20, 155) });
            numDistFrom = new NumericUpDown { Location = new Point(20, 175), Width = 80 };
            numDistTo = new NumericUpDown { Location = new Point(110, 175), Width = 80 };

            panelTrips.Controls.Add(new Label { Text = "Расход топлива (от / до)", Location = new Point(250, 155) });
            numFuelTripFrom = new NumericUpDown { Location = new Point(250, 175), Width = 80 };
            numFuelTripTo = new NumericUpDown { Location = new Point(340, 175), Width = 80 };

            panelTrips.Controls.Add(new Label { Text = "Масса груза (от / до)", Location = new Point(250, 205) });
            numWeightFrom = new NumericUpDown { Location = new Point(250, 225), Width = 80 };
            numWeightTo = new NumericUpDown { Location = new Point(340, 225), Width = 80 };

            panelTrips.Controls.AddRange(new Control[]
            {
                numTripFrom, numTripTo,
                textCar, textRoute,
                dateStartFrom, dateEndTo,
                numDistFrom, numDistTo,
                numFuelTripFrom, numFuelTripTo,
                numWeightFrom, numWeightTo
            });

            // ===== FORM =====
            Controls.Add(panelTrips);
            Controls.Add(panelDrivers);
            Controls.Add(panelCars);
            Controls.Add(buttonReset);
            Controls.Add(buttonApply);

            ClientSize = new Size(650, 620);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Фильтр";
        }
    }
}
