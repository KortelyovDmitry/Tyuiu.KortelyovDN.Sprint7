using Tyuiu.KortelyovDN.Sprint7.Project.V9.Lib;

namespace Tyuiu.KortelyovDN.Sprint7.Project.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckSaveAndLoadCsv_KDN()
        {
            DataService ds = new DataService();
            string path = Path.Combine(Path.GetTempPath(), "ClipsCatalog_Test_KDN.csv");

            string[,] source = new string[,]
            {
                { "Код", "Дата", "Длительность", "Тема", "Стоимость", "Актёр", "Амплуа" },
                { "VC-001", "2025-01-05", "184", "Фрагмент фильма", "145000", "Иванов Алексей Сергеевич", "Главный герой" },
                { "VC-002", "2025-01-09", "212", "Ток-шоу", "230000", "Смирнова Елена Викторовна", "Ведущая" },
                { "VC-003", "2025-01-14", "165", "Научпоп", "195000", "Кузнецов Дмитрий Олегович", "Эксперт" },
                { "VC-004", "2025-01-19", "248", "Детективное видео", "280000", "Попова Анна Андреевна", "Следователь" }
            };

            ds.SaveCsv(path, source);
            string[,] loaded = ds.LoadCsv(path);

            Assert.AreEqual(5, loaded.GetLength(0));
            Assert.AreEqual(7, loaded.GetLength(1));
            Assert.AreEqual("VC-004", loaded[4, 0]);
            Assert.AreEqual("Детективное видео", loaded[4, 3]);
            Assert.AreEqual("280000", loaded[4, 4]);
            Assert.AreEqual("Следователь", loaded[4, 6]);

            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void CheckSearchAndFilter_KDN()
        {
            DataService ds = new DataService();
            string[,] table = new string[,]
            {
                { "Код", "Дата", "Длительность", "Тема", "Стоимость", "Актёр", "Амплуа" },
                { "VC-001", "2025-01-05", "184", "Фрагмент фильма", "145000", "Иванов Алексей Сергеевич", "Главный герой" },
                { "VC-002", "2025-01-09", "212", "Ток-шоу", "230000", "Смирнова Елена Викторовна", "Ведущая" },
                { "VC-003", "2025-01-14", "165", "Научпоп", "195000", "Кузнецов Дмитрий Олегович", "Эксперт" },
                { "VC-011", "2025-02-20", "259", "Фрагмент фильма", "265000", "Фёдоров Кирилл Евгеньевич", "Главный герой" }
            };

            string[,] found = ds.SearchMatrix(table, "Научпоп", true);
            Assert.AreEqual(2, found.GetLength(0));
            Assert.AreEqual("VC-003", found[1, 0]);

            string[,] filtered = ds.FilterByColumn(table, 3, "Фрагмент фильма", true);
            Assert.AreEqual(3, filtered.GetLength(0));
            Assert.AreEqual("VC-001", filtered[1, 0]);
            Assert.AreEqual("VC-011", filtered[2, 0]);
        }

        [TestMethod]
        public void CheckSortAndStats_KDN()
        {
            DataService ds = new DataService();
            string[,] table = new string[,]
            {
                { "Код", "Дата", "Длительность", "Тема", "Стоимость", "Актёр", "Амплуа" },
                { "VC-002", "2025-01-09", "212", "Ток-шоу", "230000", "Смирнова Елена Викторовна", "Ведущая" },
                { "VC-001", "2025-01-05", "184", "Фрагмент фильма", "145000", "Иванов Алексей Сергеевич", "Главный герой" },
                { "VC-004", "2025-01-19", "248", "Детективное видео", "280000", "Попова Анна Андреевна", "Следователь" }
            };

            string[,] sorted = ds.SortByColumn(table, 4, false, true);
            Assert.AreEqual("145000", sorted[1, 4]);
            Assert.AreEqual("230000", sorted[2, 4]);
            Assert.AreEqual("280000", sorted[3, 4]);

            double[] costs = new double[] { 145000, 230000, 280000 };
            Assert.AreEqual(3, ds.GetCount(costs));
            Assert.AreEqual(655000, ds.GetSum(costs));
            Assert.AreEqual(218333.33, Math.Round(ds.GetAverage(costs), 2));
            Assert.AreEqual(145000, ds.GetMin(costs));
            Assert.AreEqual(280000, ds.GetMax(costs));
        }
    }
}