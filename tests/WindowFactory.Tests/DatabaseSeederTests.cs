using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WindowFactory.Core.Data;
using WindowFactory.Core.Services;

namespace WindowFactory.Tests;

public class DatabaseSeederTests : IDisposable
{
    private readonly SqliteConnection _conn = new("DataSource=:memory:");
    private readonly DbContextOptions<AppDbContext> _options;

    private sealed class Factory : IDbContextFactory<AppDbContext>
    {
        private readonly DbContextOptions<AppDbContext> _o;
        public Factory(DbContextOptions<AppDbContext> o) => _o = o;
        public AppDbContext CreateDbContext() => new(_o);
    }

    public DatabaseSeederTests()
    {
        _conn.Open();
        _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_conn).Options;
    }

    public void Dispose() => _conn.Dispose();

    [Fact]
    public async Task EnsureCreatedAndSeed_PopulatesDemoDataAndIsIdempotent()
    {
        await using (var db = new AppDbContext(_options))
        {
            DatabaseSeeder.EnsureCreatedAndSeed(db);
            // Повторный вызов не должен дублировать данные или падать
            DatabaseSeeder.EnsureCreatedAndSeed(db);

            Assert.Equal(2, await db.Roles.CountAsync());
            Assert.Equal(6, await db.Users.CountAsync());
            Assert.Equal(7, await db.ProfileSystems.CountAsync());
            Assert.Equal(6, await db.GlazingTypes.CountAsync());
            Assert.Equal(8, await db.Homeowners.CountAsync());
            Assert.Equal(8, await db.WindowOrders.CountAsync());
            Assert.Equal(21, await db.WindowOrderUnits.CountAsync());
        }

        var factory = new Factory(_options);
        var auth = new AuthService(factory, new PasswordHasher());
        var tech = await auth.LoginAsync("technolog", "Tech#2024");
        var mgr = await auth.LoginAsync("manager", "Manager#2024");
        Assert.NotNull(tech);
        Assert.NotNull(mgr);
        Assert.Equal("Главный технолог", tech!.Role!.Name);
        Assert.Equal("Менеджер по замерам и продажам", mgr!.Role!.Name);

        // Проверяем, что создание нового заказа после сидинга работает корректно (autoincrement не конфликтует)
        var orders = new OrderService(factory, new OrderCalculationService(), new OrderStateMachine(),
            new DocumentNumberGenerator(), new ValidationService(), () => new DateTime(2026, 12, 27, 10, 0, 0));
        var created = await orders.SaveAsync(new OrderSaveRequest(null, mgr.Id, 1, true,
            new[] { new UnitInput(1, 1, 1000, 1200, 2) }));
        Assert.True(created.Id > 8);
        Assert.Equal("ПР23-ОКН-2026-00005", created.OrderNum);
    }
}
