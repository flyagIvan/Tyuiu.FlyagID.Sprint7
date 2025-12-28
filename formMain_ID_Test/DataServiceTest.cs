using Microsoft.VisualStudio.TestTools.UnitTesting;
using formMain_ID_Lib;
using System;

namespace formMain_ID_Test
{
    [TestClass]
    public sealed class DataServiceTest_ID
    {
        [TestMethod]
        public void LoadCsv_FileExists_ReturnsDataTable()
        {
            DataService_ID ds = new DataService_ID();

            string path = @"C:\flyagIvan\Tyuiu.FlyagID.Sprint7\files\csv\Cars.csv";

            string[] columns =
            {
                "Номер", "Марка", "Состояние", "Местоположение",
                "СрСкорость", "Грузоподъёмность", "Расход"
            };

            var table = ds.LoadCsv(path, columns);

            Assert.IsTrue(table.Rows.Count > 0);
        }
    }
}
