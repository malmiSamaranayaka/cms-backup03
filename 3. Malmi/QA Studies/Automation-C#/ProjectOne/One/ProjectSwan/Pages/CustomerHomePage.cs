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
    public class CustomerHomePage : BaseClass
    {
        //create an instance of a driver
        public static IWebDriver driver;

        //create a constructor
        public CustomerHomePage(IWebDriver driver)
        {
            CustomerHomePage.driver = driver;

        }

        //Get the title of the page = Customers Home
        public String getTitle()
        {
            WebDriverWait wait1 = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait1.Until(ExpectedConditions.ElementExists(By.XPath("//button/span[text()='Add manually']")));
            return driver.Title;
        }

    }
}
