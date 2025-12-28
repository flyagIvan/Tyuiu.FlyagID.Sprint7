namespace formMain_ID
{
    partial class FormEdit_ID
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelCars_ID;
        private Panel panelDrivers_ID;
        private Panel panelTrips_ID;

        private Button buttonSave_ID;
        private Button buttonCancel_ID;

        private Label labelCarId_ID;
        private TextBox textBoxBrand_ID;
        private TextBox textBoxLocation_ID;
        private CheckedListBox checkedListBoxState_ID;
        private NumericUpDown numericSpeed_ID;
        private NumericUpDown numericLoad_ID;
        private NumericUpDown numericFuel_ID;

        private Label labelDriverId_ID;
        private TextBox textBoxLastName_ID;
        private TextBox textBoxFirstName_ID;
        private TextBox textBoxMiddleName_ID;
        private DateTimePicker dateBirth_ID;
        private NumericUpDown numericExperience_ID;
        private NumericUpDown numericSalary_ID;

        private Label labelTripId_ID;
        private ComboBox comboCar_ID;
        private ComboBox comboDriver_ID;
        private DateTimePicker dateStart_ID;
        private DateTimePicker dateEnd_ID;
        private TextBox textBoxRoute_ID;
        private NumericUpDown numericDistance_ID;
        private NumericUpDown numericFuelTrip_ID;
        private NumericUpDown numericWeight_ID;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelCars_ID = new Panel { Dock = DockStyle.Top, Height = 250 };
            panelDrivers_ID = new Panel { Dock = DockStyle.Top, Height = 250 };
            panelTrips_ID = new Panel { Dock = DockStyle.Top, Height = 300 };

            panelCars_ID.Controls.AddRange(new Control[]
            {
                new Label{Text="Номер авто",Left=10,Top=10},
                labelCarId_ID = new Label{Left=120,Top=10,Width=200},

                new Label{Text="Марка",Left=10,Top=40},
                textBoxBrand_ID = new TextBox{Left=120,Top=40,Width=200},

                new Label{Text="Состояние",Left=10,Top=70},
                checkedListBoxState_ID = new CheckedListBox{Left=120,Top=70,Width=200,Height=85},

                new Label{Text="Местонахождение",Left=10,Top=150},
                textBoxLocation_ID = new TextBox{Left=120,Top=150,Width=200},

                new Label{Text="Средняя скорость",Left=350,Top=40},
                numericSpeed_ID = new NumericUpDown{Left=520,Top=40},

                new Label{Text="Грузоподъёмность",Left=350,Top=70},
                numericLoad_ID = new NumericUpDown{Left=520,Top=70},

                new Label{Text="Расход топлива",Left=350,Top=100},
                numericFuel_ID = new NumericUpDown{Left=520,Top=100}
            });

            panelDrivers_ID.Controls.AddRange(new Control[]
            {
                new Label{Text="Табельный номер",Left=10,Top=10},
                labelDriverId_ID = new Label{Left=150,Top=10},

                new Label{Text="Фамилия",Left=10,Top=40},
                textBoxLastName_ID = new TextBox{Left=150,Top=40},

                new Label{Text="Имя",Left=10,Top=70},
                textBoxFirstName_ID = new TextBox{Left=150,Top=70},

                new Label{Text="Отчество",Left=10,Top=100},
                textBoxMiddleName_ID = new TextBox{Left=150,Top=100},

                new Label{Text="Дата рождения",Left=350,Top=40},
                dateBirth_ID = new DateTimePicker{Left=500,Top=40},

                new Label{Text="Стаж",Left=350,Top=70},
                numericExperience_ID = new NumericUpDown{Left=500,Top=70},

                new Label{Text="Оклад",Left=350,Top=100},
                numericSalary_ID = new NumericUpDown{Left=500,Top=100}
            });

            panelTrips_ID.Controls.AddRange(new Control[]
            {
                new Label{Text="ID рейса",Left=5,Top=10},
                labelTripId_ID = new Label{Left=100,Top=10},

                new Label{Text="Авто",Left=0,Top=40},
                comboCar_ID = new ComboBox{Left=100,Top=40,Width=200,DropDownStyle=ComboBoxStyle.DropDownList},

                new Label{Text="Водитель",Left=0,Top=70},
                comboDriver_ID = new ComboBox{Left=100,Top=70,Width=200,DropDownStyle=ComboBoxStyle.DropDownList},

                new Label{Text="Дата выезда",Left=350,Top=40},
                dateStart_ID = new DateTimePicker{Left=480,Top=40},

                new Label{Text="Дата прибытия",Left=350,Top=70},
                dateEnd_ID = new DateTimePicker{Left=480,Top=70},

                new Label{Text="Маршрут",Left=0,Top=110},
                textBoxRoute_ID = new TextBox{Left=100,Top=110,Width=450},

                new Label{Text="Расстояние",Left=0,Top=150},
                numericDistance_ID = new NumericUpDown{Left=100,Top=150},

                new Label{Text="Расход",Left=230,Top=150},
                numericFuelTrip_ID = new NumericUpDown{Left=330,Top=150},

                new Label{Text="Масса груза",Left=450,Top=150},
                numericWeight_ID = new NumericUpDown{Left=570,Top=150}
            });

            buttonSave_ID = new Button { Text = "Сохранить", Dock = DockStyle.Bottom, Height = 35 };
            buttonCancel_ID = new Button { Text = "Отмена", Dock = DockStyle.Bottom, Height = 35 };

            buttonSave_ID.Click += buttonSave_ID_Click;
            buttonCancel_ID.Click += buttonCancel_ID_Click;

            Controls.Add(panelTrips_ID);
            Controls.Add(panelDrivers_ID);
            Controls.Add(panelCars_ID);
            Controls.Add(buttonCancel_ID);
            Controls.Add(buttonSave_ID);

            ClientSize = new System.Drawing.Size(720, 600);
            StartPosition = FormStartPosition.CenterParent;
        }
    }
}
