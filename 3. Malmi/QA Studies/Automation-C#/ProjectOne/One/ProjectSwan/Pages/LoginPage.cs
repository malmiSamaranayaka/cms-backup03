using OpenQA.Selenium;
using ProjectSwan.BasePage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectSwan.Pages
{
    public class LoginPage : BaseClass
    {
        public AddCustomerPage addCustomerPage;


        //create an instance of a driver
        public static IWebDriver driver;

        //create a constructor
        public LoginPage(IWebDriver driver) {
            LoginPage.driver = driver;
        }

        public String getTitle()
        {
            return driver.Title;
        }

        //Page objects - for web elements
        public static readonly By Login_email_field = By.Id("login-email");
        public static readonly By Login_password_field = By.Id("login-password");
        public static readonly By Login_submit_btn = By.XPath(".//button[@type=\'submit\']");

        /*Page methods
         * */
        
        //Enter login email address
        public void EnterEmail(String value)
        {
            driver.FindElement(Login_email_field).SendKeys(value);
        }

        //Enter login password
        public void EnterPassword(String value)
        {
            driver.FindElement(Login_password_field).SendKeys(value);
        }

        //Click submit button
        public AddCustomerPage ClickSubmit()
        {
            driver.FindElement(Login_submit_btn).Click();
            return new AddCustomerPage(driver);
        }

    }
}
