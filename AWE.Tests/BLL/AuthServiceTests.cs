using Microsoft.VisualStudio.TestTools.UnitTesting;
using AWE.Domain.Entities;

namespace AWE.Tests.BLL
{
    [TestClass]
    public class AuthServiceTests : TestBase
    {
        [TestMethod]
        public void RegisterUser_ShouldStoreUser()
        {
            // Call RegisterAsync with both User and password
            AuthService.RegisterAsync(
                new User
                {
                    Username = "admin"
                },
                "123" // password parameter
            ).Wait();

            var user = UserRepo.GetByUsernameAsync("admin").Result;

            Assert.IsNotNull(user);
            Assert.AreEqual("admin", user!.Username);
        }
    }
}

