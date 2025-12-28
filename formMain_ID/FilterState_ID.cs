namespace formMain_ID
{
    public static class FilterState_ID
    {
        public static string CarsFilter;
        public static string DriversFilter;
        public static string TripsFilter;

        // ===== CARS =====
        public static string CarNumber;
        public static string Brand;
        public static bool[] CarStates = new bool[3];
        public static decimal SpeedFrom, SpeedTo;
        public static decimal LoadFrom, LoadTo;
        public static decimal FuelFrom, FuelTo;

        // ===== DRIVERS =====
        public static decimal DriverFrom, DriverTo;
        public static string LastName, FirstName, MiddleName;
        public static DateTime? BirthFrom, BirthTo;
        public static decimal ExpFrom, ExpTo;
        public static decimal SalaryFrom, SalaryTo;

        // ===== TRIPS =====
        public static decimal TripFrom, TripTo;
        public static string TripCar, Route;
        public static DateTime? StartFrom, EndTo;
        public static decimal DistFrom, DistTo;
        public static decimal FuelTripFrom, FuelTripTo;
        public static decimal WeightFrom, WeightTo;

        public static void ClearCars()
        {
            CarsFilter = null;
            CarNumber = Brand = null;
            CarStates = new bool[3];
            SpeedFrom = SpeedTo = LoadFrom = LoadTo = FuelFrom = FuelTo = 0;
        }

        public static void ClearDrivers()
        {
            DriversFilter = null;
            LastName = FirstName = MiddleName = null;
            DriverFrom = DriverTo = ExpFrom = ExpTo = SalaryFrom = SalaryTo = 0;
            BirthFrom = BirthTo = null;
        }

        public static void ClearTrips()
        {
            TripsFilter = null;
            TripCar = Route = null;
            TripFrom = TripTo = DistFrom = DistTo =
            FuelTripFrom = FuelTripTo = WeightFrom = WeightTo = 0;
            StartFrom = EndTo = null;
        }
    }
}
