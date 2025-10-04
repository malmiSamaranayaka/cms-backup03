using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProjectSwan.BasePage;
using ProjectSwan.Pages;
using System;

namespace ProjectSwan.Tests
{
    [TestClass]
    public class LoginTest : BaseClass
    {
        public LoginPage loginPage;
        public AddCustomerPage addCustomerPage;

        [TestMethod]
        public void VerifyLoginFunctionality()
        {
            loginPage = new LoginPage(driver);
            addCustomerPage = new AddCustomerPage(driver);    
            Assert.AreEqual(loginPage.getTitle(), "Login");
            loginPage.EnterEmail("haritha.gorla+flr2421@ohme-ev.com");
            loginPage.EnterPassword("321!Portal");
            addCustomerPage = loginPage.ClickSubmit();
            Assert.AreEqual(addCustomerPage.getTitle(), "Add Customer");
        }


    }
}
