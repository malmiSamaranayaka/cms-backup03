using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectSwan.BasePage;
using ProjectSwan.Pages;
using NUnit.Framework;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ProjectSwan.Tests
{
    [TestClass]
    public class CreateAssessmentInPersonJobTest : BaseClass
    {
        public LoginPage loginPage;
        public AddCustomerPage addCustomerPage;
        public CustomerHomePage customerHomePage;
        public OdooLoginPage odooLoginPage;
        public OdooLeadListingPage odooLeadListingPage;

        [TestMethod]
        public void VerifyAssessmentInPersonJobCreation()
        {         
            loginPage = new LoginPage(driver);
            addCustomerPage = new AddCustomerPage(driver);

            #region Login to the customer portal

            Assert.AreEqual(loginPage.getTitle(), "Login");
            loginPage.EnterEmail("haritha.gorla+flr2421@ohme-ev.com");
            loginPage.EnterPassword("321!Portal");
            addCustomerPage = loginPage.ClickSubmit();
            Assert.AreEqual(addCustomerPage.getTitle(), "Add Customer");
            #endregion

            #region Create new lead record
            
            addCustomerPage.EnterFirstName("QA");
            addCustomerPage.EnterLasttName("Automation");

            DateTime currentDateTime = DateTime.Now;
            string formattedDateTime = currentDateTime.ToString("dddd, dd MMMM yyyy HH:mm:ss");
            StringBuilder str = new StringBuilder(formattedDateTime);
            str.Replace(" ", "");
            str.Replace(",", "");
            str.Replace(":", "");


            addCustomerPage.EnterEmailAddress("Malmi+" + str + "@1digit.co.uk");

            addCustomerPage.EnterPhoneNumber("7909000000");
            addCustomerPage.EnterAddressLine1("123 Buckingham Palace Rd");
            addCustomerPage.EnterAddressLine2("");
            addCustomerPage.EnterCity("London");
            addCustomerPage.EnterPostcode("SW1W 9SR");
            addCustomerPage.ChooseDeliveryDate();
            addCustomerPage.ChooseCustomerPrice();
            customerHomePage = addCustomerPage.ClickAddCustomerButton();
            Assert.AreEqual(customerHomePage.getTitle(), "Customers Home");

            #endregion

            #region Complete Eligiblity Survey
            driver.Navigate().GoToUrl("https://ohmenergy-ohme-odoo-sh-pre-staging-12013891.dev.odoo.com/web/login");
            odooLoginPage.EnterEmail("qa@ohme-ev.com");
            odooLoginPage.EnterPassword("M4ster99@1234567");
            odooLoginPage.ClickSubmit();
            //add otp and go to installation page manually
            Assert.AreEqual(odooLeadListingPage.getTitle(), "Leads - Odoo");


            #endregion

        }



    }
}
