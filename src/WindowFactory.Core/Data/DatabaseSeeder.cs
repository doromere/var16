using Microsoft.EntityFrameworkCore;
using WindowFactory.Core.Models;

namespace WindowFactory.Core.Data;

/// <summary>
/// Автоматическая инициализация и наполнение SQLite БД демо-данными из database/window_factory.sql.
/// </summary>
public static class DatabaseSeeder
{
    public static void EnsureCreatedAndSeed(AppDbContext db)
    {
        db.Database.EnsureCreated();
        if (db.Roles.Any()) return;

        using var tx = db.Database.BeginTransaction();

        db.Roles.AddRange(
            new Role { Id = 1, Name = RoleNames.Technologist },
            new Role { Id = 2, Name = RoleNames.Manager }
        );
        db.SaveChanges();

        db.Users.AddRange(
            new User { Id = 1, RoleId = 1, Login = "technolog", PasswordHash = "697757fb8a332c6a930349dbf7b563ce9cc36f6c973272326628b495a7cad7a7", FullName = "Воронцов Игорь Сергеевич" },
            new User { Id = 2, RoleId = 1, Login = "technolog2", PasswordHash = "697757fb8a332c6a930349dbf7b563ce9cc36f6c973272326628b495a7cad7a7", FullName = "Левченко Марина Андреевна" },
            new User { Id = 3, RoleId = 2, Login = "manager", PasswordHash = "7b6ce31ec7047c4bd0e3406b3f0310f6a6c0f89c4455c6e5b2d296626427222a", FullName = "Смирнова Анна Павловна" },
            new User { Id = 4, RoleId = 2, Login = "manager2", PasswordHash = "7b6ce31ec7047c4bd0e3406b3f0310f6a6c0f89c4455c6e5b2d296626427222a", FullName = "Кузнецов Дмитрий Олегович" },
            new User { Id = 5, RoleId = 2, Login = "manager3", PasswordHash = "7b6ce31ec7047c4bd0e3406b3f0310f6a6c0f89c4455c6e5b2d296626427222a", FullName = "Фёдорова Елена Викторовна" },
            new User { Id = 6, RoleId = 2, Login = "manager4", PasswordHash = "7b6ce31ec7047c4bd0e3406b3f0310f6a6c0f89c4455c6e5b2d296626427222a", FullName = "Назаров Артём Ильич" }
        );
        db.SaveChanges();

        db.ProfileSystems.AddRange(
            new ProfileSystem { Id = 1, BrandTitle = "Rehau Blitz 60", ChambersCount = 3, FrameDepthMm = 60, PricePerMeter = 540m },
            new ProfileSystem { Id = 2, BrandTitle = "Rehau Delight Design 70", ChambersCount = 5, FrameDepthMm = 70, PricePerMeter = 690m },
            new ProfileSystem { Id = 3, BrandTitle = "Rehau Grazio 70", ChambersCount = 6, FrameDepthMm = 70, PricePerMeter = 780m },
            new ProfileSystem { Id = 4, BrandTitle = "Veka Euroline 58", ChambersCount = 3, FrameDepthMm = 58, PricePerMeter = 520m },
            new ProfileSystem { Id = 5, BrandTitle = "Veka Softline 70", ChambersCount = 5, FrameDepthMm = 70, PricePerMeter = 720m },
            new ProfileSystem { Id = 6, BrandTitle = "Veka Softline 82", ChambersCount = 6, FrameDepthMm = 82, PricePerMeter = 880m },
            new ProfileSystem { Id = 7, BrandTitle = "Provedal C640 (алюминий)", ChambersCount = 3, FrameDepthMm = 64, PricePerMeter = 1150m }
        );
        db.SaveChanges();

        db.GlazingTypes.AddRange(
            new GlazingType { Id = 1, GlazingName = "Однокамерный 24 мм", ThicknessMm = 24, EnergySaving = false, PricePerM2 = 1450m },
            new GlazingType { Id = 2, GlazingName = "Однокамерный энергосберегающий 24 мм", ThicknessMm = 24, EnergySaving = true, PricePerM2 = 1750m },
            new GlazingType { Id = 3, GlazingName = "Двухкамерный 32 мм", ThicknessMm = 32, EnergySaving = false, PricePerM2 = 2100m },
            new GlazingType { Id = 4, GlazingName = "Двухкамерный энергосберегающий 32 мм", ThicknessMm = 32, EnergySaving = true, PricePerM2 = 2550m },
            new GlazingType { Id = 5, GlazingName = "Двухкамерный энергосберегающий 40 мм", ThicknessMm = 40, EnergySaving = true, PricePerM2 = 2900m },
            new GlazingType { Id = 6, GlazingName = "Трёхкамерный 44 мм", ThicknessMm = 44, EnergySaving = true, PricePerM2 = 3300m }
        );
        db.SaveChanges();

        db.Homeowners.AddRange(
            new Homeowner { Id = 1, FullName = "Иванов Пётр Алексеевич", DeliveryAddress = "г. Москва, ул. Ленина, д. 12, кв. 15", FloorNumber = 3, HasElevator = false, Phone = "+7 (916) 123-45-67" },
            new Homeowner { Id = 2, FullName = "Петрова Ольга Николаевна", DeliveryAddress = "г. Москва, ул. Садовая, д. 8, кв. 54", FloorNumber = 9, HasElevator = false, Phone = "+7 (903) 222-33-44" },
            new Homeowner { Id = 3, FullName = "Сидоров Андрей Викторович", DeliveryAddress = "г. Химки, ул. Мира, д. 3, кв. 71", FloorNumber = 7, HasElevator = true, Phone = "+7 (925) 555-12-34" },
            new Homeowner { Id = 4, FullName = "Морозова Татьяна Игоревна", DeliveryAddress = "г. Балашиха, пр. Ленина, д. 25, кв. 120", FloorNumber = 12, HasElevator = false, Phone = "+7 (977) 810-20-30" },
            new Homeowner { Id = 5, FullName = "Волков Сергей Михайлович", DeliveryAddress = "г. Мытищи, ул. Колпакова, д. 41, кв. 6", FloorNumber = 2, HasElevator = false, Phone = "8 (905) 444-55-66" },
            new Homeowner { Id = 6, FullName = "Лебедева Ирина Павловна", DeliveryAddress = "г. Москва, Каширское ш., д. 61, кв. 88", FloorNumber = 8, HasElevator = false, Phone = "+7 (999) 100-20-30" },
            new Homeowner { Id = 7, FullName = "Кузьмин Алексей Романович", DeliveryAddress = "г. Королёв, ул. Гагарина, д. 5, кв. 2", FloorNumber = 1, HasElevator = false, Phone = "+7 (915) 777-88-99" },
            new Homeowner { Id = 8, FullName = "Орлова Наталья Сергеевна", DeliveryAddress = "г. Люберцы, ул. Победы, д. 19, кв. 33", FloorNumber = 6, HasElevator = false, Phone = "+7 (926) 300-40-50" }
        );
        db.SaveChanges();

        db.WindowOrders.AddRange(
            new WindowOrder { Id = 1, OrderNum = "ПР23-ОКН-2023-00001", UserId = 3, HomeownerId = 1, OrderDate = new DateTime(2023, 9, 12, 10, 15, 0), HasInstallation = true, TotalPrice = 27652.80m, Status = OrderStatuses.Installed, CancelReason = null, CompletedAt = new DateTime(2023, 10, 5, 14, 0, 0) },
            new WindowOrder { Id = 2, OrderNum = "ПР23-ОКН-2023-00002", UserId = 4, HomeownerId = 2, OrderDate = new DateTime(2023, 11, 1, 11, 30, 0), HasInstallation = true, TotalPrice = 27898.80m, Status = OrderStatuses.Installed, CancelReason = null, CompletedAt = new DateTime(2023, 12, 1, 16, 30, 0) },
            new WindowOrder { Id = 3, OrderNum = "ПР23-ОКН-2025-00001", UserId = 3, HomeownerId = 3, OrderDate = new DateTime(2025, 2, 20, 9, 45, 0), HasInstallation = true, TotalPrice = 30064.80m, Status = OrderStatuses.Installed, CancelReason = null, CompletedAt = new DateTime(2025, 3, 10, 13, 0, 0) },
            new WindowOrder { Id = 4, OrderNum = "ПР23-ОКН-2025-00002", UserId = 5, HomeownerId = 4, OrderDate = new DateTime(2025, 6, 15, 12, 0, 0), HasInstallation = true, TotalPrice = 52968.00m, Status = OrderStatuses.Claim, CancelReason = "Трещина в стеклопакете при монтаже, требуется замена", CompletedAt = new DateTime(2025, 7, 20, 15, 0, 0) },
            new WindowOrder { Id = 5, OrderNum = "ПР23-ОКН-2026-00001", UserId = 4, HomeownerId = 5, OrderDate = new DateTime(2026, 9, 2, 10, 0, 0), HasInstallation = false, TotalPrice = 13873.00m, Status = OrderStatuses.Manufactured, CancelReason = null, CompletedAt = null },
            new WindowOrder { Id = 6, OrderNum = "ПР23-ОКН-2026-00002", UserId = 3, HomeownerId = 6, OrderDate = new DateTime(2026, 10, 10, 14, 20, 0), HasInstallation = true, TotalPrice = 44823.60m, Status = OrderStatuses.SentToWorkshop, CancelReason = null, CompletedAt = null },
            new WindowOrder { Id = 7, OrderNum = "ПР23-ОКН-2026-00003", UserId = 6, HomeownerId = 7, OrderDate = new DateTime(2026, 10, 28, 9, 10, 0), HasInstallation = false, TotalPrice = 18232.00m, Status = OrderStatuses.Measured, CancelReason = null, CompletedAt = null },
            new WindowOrder { Id = 8, OrderNum = "ПР23-ОКН-2026-00004", UserId = 5, HomeownerId = 8, OrderDate = new DateTime(2026, 11, 5, 17, 40, 0), HasInstallation = true, TotalPrice = 43590.30m, Status = OrderStatuses.Measured, CancelReason = null, CompletedAt = null }
        );
        db.SaveChanges();

        db.WindowOrderUnits.AddRange(
            new WindowOrderUnit { Id = 1, OrderId = 1, ProfileSystemId = 1, GlazingTypeId = 3, WidthMm = 1300, HeightMm = 1400, SashesCount = 2, UnitCalculatedCost = 11738.00m },
            new WindowOrderUnit { Id = 2, OrderId = 1, ProfileSystemId = 1, GlazingTypeId = 3, WidthMm = 900, HeightMm = 1200, SashesCount = 1, UnitCalculatedCost = 7036.00m },
            new WindowOrderUnit { Id = 3, OrderId = 1, ProfileSystemId = 4, GlazingTypeId = 1, WidthMm = 600, HeightMm = 600, SashesCount = 1, UnitCalculatedCost = 4270.00m },
            new WindowOrderUnit { Id = 4, OrderId = 2, ProfileSystemId = 2, GlazingTypeId = 4, WidthMm = 1400, HeightMm = 1500, SashesCount = 2, UnitCalculatedCost = 14357.00m },
            new WindowOrderUnit { Id = 5, OrderId = 2, ProfileSystemId = 2, GlazingTypeId = 4, WidthMm = 800, HeightMm = 1400, SashesCount = 1, UnitCalculatedCost = 8392.00m },
            new WindowOrderUnit { Id = 6, OrderId = 3, ProfileSystemId = 5, GlazingTypeId = 4, WidthMm = 1500, HeightMm = 1400, SashesCount = 3, UnitCalculatedCost = 17031.00m },
            new WindowOrderUnit { Id = 7, OrderId = 3, ProfileSystemId = 5, GlazingTypeId = 4, WidthMm = 700, HeightMm = 1400, SashesCount = 1, UnitCalculatedCost = 8023.00m },
            new WindowOrderUnit { Id = 8, OrderId = 4, ProfileSystemId = 3, GlazingTypeId = 5, WidthMm = 1200, HeightMm = 1300, SashesCount = 2, UnitCalculatedCost = 13424.00m },
            new WindowOrderUnit { Id = 9, OrderId = 4, ProfileSystemId = 3, GlazingTypeId = 5, WidthMm = 1000, HeightMm = 1300, SashesCount = 1, UnitCalculatedCost = 9858.00m },
            new WindowOrderUnit { Id = 10, OrderId = 4, ProfileSystemId = 7, GlazingTypeId = 6, WidthMm = 1100, HeightMm = 2100, SashesCount = 2, UnitCalculatedCost = 19983.00m },
            new WindowOrderUnit { Id = 11, OrderId = 5, ProfileSystemId = 4, GlazingTypeId = 3, WidthMm = 1000, HeightMm = 1200, SashesCount = 2, UnitCalculatedCost = 9808.00m },
            new WindowOrderUnit { Id = 12, OrderId = 5, ProfileSystemId = 4, GlazingTypeId = 3, WidthMm = 500, HeightMm = 500, SashesCount = 1, UnitCalculatedCost = 4065.00m },
            new WindowOrderUnit { Id = 13, OrderId = 6, ProfileSystemId = 6, GlazingTypeId = 5, WidthMm = 1400, HeightMm = 1450, SashesCount = 2, UnitCalculatedCost = 15903.00m },
            new WindowOrderUnit { Id = 14, OrderId = 6, ProfileSystemId = 6, GlazingTypeId = 5, WidthMm = 1400, HeightMm = 1450, SashesCount = 2, UnitCalculatedCost = 15903.00m },
            new WindowOrderUnit { Id = 15, OrderId = 6, ProfileSystemId = 6, GlazingTypeId = 2, WidthMm = 400, HeightMm = 800, SashesCount = 1, UnitCalculatedCost = 5172.00m },
            new WindowOrderUnit { Id = 16, OrderId = 7, ProfileSystemId = 1, GlazingTypeId = 1, WidthMm = 1200, HeightMm = 1000, SashesCount = 2, UnitCalculatedCost = 9116.00m },
            new WindowOrderUnit { Id = 17, OrderId = 7, ProfileSystemId = 1, GlazingTypeId = 1, WidthMm = 1200, HeightMm = 1000, SashesCount = 2, UnitCalculatedCost = 9116.00m },
            new WindowOrderUnit { Id = 18, OrderId = 8, ProfileSystemId = 2, GlazingTypeId = 4, WidthMm = 1300, HeightMm = 1300, SashesCount = 2, UnitCalculatedCost = 12897.50m },
            new WindowOrderUnit { Id = 19, OrderId = 8, ProfileSystemId = 2, GlazingTypeId = 4, WidthMm = 1300, HeightMm = 1300, SashesCount = 2, UnitCalculatedCost = 12897.50m },
            new WindowOrderUnit { Id = 20, OrderId = 8, ProfileSystemId = 2, GlazingTypeId = 4, WidthMm = 600, HeightMm = 1000, SashesCount = 1, UnitCalculatedCost = 6238.00m },
            new WindowOrderUnit { Id = 21, OrderId = 8, ProfileSystemId = 2, GlazingTypeId = 3, WidthMm = 450, HeightMm = 450, SashesCount = 1, UnitCalculatedCost = 4167.25m }
        );
        db.SaveChanges();

        tx.Commit();
    }
}
