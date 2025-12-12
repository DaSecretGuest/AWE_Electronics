using Microsoft.VisualStudio.TestTools.UnitTesting;
using AWE.Domain.Entities;
using System.Linq;

namespace AWE.Tests.BLL
{
    [TestClass]
    public class InventoryServiceTests : TestBase
    {
        [TestMethod]
        public void AddProduct_ShouldIncreaseCount()
        {
            // Fixed method name: AddAsync instead of AddProductAsync
            InventoryService.AddAsync(new Product
            {
                Name = "Test Product",
                Stock = 10,
                Price = 100m
            }).Wait();

            var result = ProductRepo.GetAllAsync().Result;
            Assert.AreEqual(1, result.Count());
        }
    }
}

