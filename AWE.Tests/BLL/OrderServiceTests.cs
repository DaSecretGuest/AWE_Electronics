using Microsoft.VisualStudio.TestTools.UnitTesting;
using AWE.Domain.Entities;

namespace AWE.Tests.BLL
{
    [TestClass]
    public class OrderServiceTests : TestBase
    {
        [TestMethod]
        public void CreateOrder_ShouldStoreOrder()
        {
            var order = new Order
            {
                UserId = 1,
                Items = new List<OrderItem>()
            };

            OrderService.CreateOrderAsync(order).Wait();

            var result = OrderRepo.GetAllAsync().Result;
            Assert.AreEqual(1, result.Count());
        }
    }
}
