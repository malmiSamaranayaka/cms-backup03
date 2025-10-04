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
    public class OdooLoginPage : BaseClass
    {
        public OdooLeadListingPage odooLeadListingPage;

        //create an instance of a driver
        public static IWebDriver driver;

        // create a constructor
        public OdooLoginPage(IWebDriver driver)
        {
            OdooLoginPage.driver = driver;
        }

        //Page objects - for web elements
        public static readonly By Login_email_field = By.XPath(".//input[@id=\"login\"]");
        public static readonly By Login_password_field = By.XPath(".//input[@id=\"password\"]");
        public static readonly By Login_submit_btn = By.XPath("//button[@type='submit']");

        //Enter login email address
        public void EnterEmail(String value)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(1000));
            wait.Until(ExpectedConditions.ElementExists(By.XPath(".//input[@id=\"login\"]")));
            driver.FindElement(Login_email_field).SendKeys(value);
        }

        //Enter login password
        public void EnterPassword(String value)
        {
            driver.FindElement(Login_password_field).SendKeys(value);
        }

        //Click submit button
        public OdooLeadListingPage ClickSubmit()
        {
            driver.FindElement(Login_submit_btn).Click();
            return new OdooLeadListingPage(driver);
        }

    }
}
