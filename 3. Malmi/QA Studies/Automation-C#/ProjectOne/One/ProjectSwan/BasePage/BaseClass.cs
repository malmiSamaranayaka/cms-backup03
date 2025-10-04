using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectSwan.BasePage
{
    /*
     * Initialize the driver
     * Re-usable methods
     */

    public class BaseClass
    {
        public static IWebDriver driver;

        [TestInitialize]
        public void Init()
        {
            // Create an Instance for webDriver
            driver = new ChromeDriver();
            //Navigate to site url
            driver.Navigate().GoToUrl("https://customer-portal.qa.ohme-ev.com/#/authentication/login?redirect=/management/leads/add");
            //Maximize the browser window
            driver.Manage().Window.Maximize();
        }

        [TestCleanup]
        public void Cleanup()
        {
            driver.Close();
        }
    }
}
