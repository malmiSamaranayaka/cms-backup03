using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ProjectSwan.BasePage;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectSwan.Pages
{
    public class OdooLeadListingPage : BaseClass
    {
        //create an instance of a driver
        public static IWebDriver driver;

        // create a constructor
        public OdooLeadListingPage(IWebDriver driver)
        {
            OdooLeadListingPage.driver = driver;
        }

        public String getTitle()
        {
            WebDriverWait wait1 = new WebDriverWait(driver, TimeSpan.FromSeconds(1000));
            wait1.Until(ExpectedConditions.ElementExists(By.XPath(".//title[text()='Leads - Odoo']")));
            return driver.Title;
        }
    }
}
