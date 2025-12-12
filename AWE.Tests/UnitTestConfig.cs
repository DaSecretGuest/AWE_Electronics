using Microsoft.VisualStudio.TestTools.UnitTesting;
using AWE.BLL.Services;
using AWE.DAL.Repositories.Interfaces;
using AWE.Tests.TestData.FakeRepositories;

namespace AWE.Tests
{
    // Base class for tests: constructs services with fake repos
    public abstract class TestBase
    {
        protected FakeProductRepository ProductRepo { get; private set; } = null!;
        protected FakeOrderRepository OrderRepo { get; private set; } = null!;
        protected FakeUserRepository UserRepo { get; private set; } = null!;

        protected InventoryService InventoryService { get; private set; } = null!;
        protected OrderService OrderService { get; private set; } = null!;
        protected AuthService AuthService { get; private set; } = null!;

        [TestInitialize]
        public void Setup()
        {
            ProductRepo = new FakeProductRepository();
            OrderRepo = new FakeOrderRepository();
            UserRepo = new FakeUserRepository();

            InventoryService = new InventoryService(ProductRepo);
            OrderService = new OrderService(OrderRepo, ProductRepo);
            AuthService = new AuthService(UserRepo);
        }
    }
}
