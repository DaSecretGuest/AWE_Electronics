using System;
using System.Windows.Forms;
using AWE.BLL.Services;
using AWE.Tests.TestData.FakeRepositories; // Use fakes from AWE.Tests
using AWE.DesktopApp;
static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var userRepo = new FakeUserRepository();
        var authService = new AuthService(userRepo);

        Application.Run(new LoginForm(authService));
    }
}
