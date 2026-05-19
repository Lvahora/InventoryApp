using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace InventoryApp;

public partial class App : Application
{
    public static InventoryDbContext Db { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var conn = "Host=localhost;Database=inventory_db;Username=postgres;Password=sa";
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseNpgsql(conn)
            .Options;

        Db = new InventoryDbContext(options);
        Db.Database.EnsureCreated();
        SeedData(Db);

        new MainWindow().Show();
    }

    private static void SeedData(InventoryDbContext db)
    {
        if (db.InventoryItems.Any()) return;

        var rand = new Random();

        var lastNames = new[] { "Иванов", "Петров", "Сидоров", "Кузнецов", "Попов", "Васильев",
                               "Соколов", "Михайлов", "Новиков", "Федоров", "Морозов", "Волков",
                               "Алексеев", "Лебедев", "Семенов", "Егоров", "Павлов", "Козлов",
                               "Степанов", "Смирнов" };
        var firstNames = new[] { "Иван", "Александр", "Дмитрий", "Сергей", "Андрей", "Николай",
                                "Владимир", "Михаил", "Петр", "Роман", "Юрий", "Олег", "Максим",
                                "Артем", "Кирилл", "Антон", "Виктор", "Евгений", "Алексей", "Павел" };
        var patronymics = new[] { "Иванович", "Александрович", "Дмитриевич", "Сергеевич", "Андреевич",
                                 "Николаевич", "Владимирович", "Михайлович", "Петрович", "Романович",
                                 "Юрьевич", "Олегович", "Максимович", "Артемович", "Кириллович",
                                 "Антонович", "Викторович", "Евгеньевич", "Алексеевич", "Павлович" };

        var types = new[] { "Компьютер", "Монитор", "Принтер", "Клавиатура", "Мышь", "Колонки",
                           "Сервер", "МФУ", "Роутер", "Телефон", "Проектор", "ИБП", "Ноутбук",
                           "Планшет", "Сканер", "Веб-камера", "Наушники", "Источник питания" };

        var streets = new[] { "ул. Ленина", "ул. Строителей", "ул. Мира", "пр. Гагарина",
                             "ул. Пушкина", "бул. Победы", "ул. Советская", "ул. Молодежная",
                             "ул. Труда", "пр. Ленина" };

        var usedNumbers = new HashSet<string>();
        var items = new List<InventoryItem>(200);

        for (int i = 0; i < 200; i++)
        {
            string invNumber;
            do
            {
                invNumber = $"INV-{rand.Next(10000, 99999)}-{rand.Next(100, 999)}";
            } while (usedNumbers.Contains(invNumber));
            usedNumbers.Add(invNumber);

            items.Add(new InventoryItem
            {
                LastName = lastNames[rand.Next(lastNames.Length)],
                FirstName = firstNames[rand.Next(firstNames.Length)],
                Patronymic = patronymics[rand.Next(patronymics.Length)],
                InventoryNumber = invNumber,
                EquipmentType = types[rand.Next(types.Length)],
                Cost = Math.Round((decimal)(rand.Next(1000, 200000) + rand.NextDouble() * 100), 2),
                Location = $"{streets[rand.Next(streets.Length)]}, офис {rand.Next(1, 30)}, каб. {rand.Next(1, 50)}"
            });
        }

        db.InventoryItems.AddRange(items);
        db.SaveChanges();
    }
}