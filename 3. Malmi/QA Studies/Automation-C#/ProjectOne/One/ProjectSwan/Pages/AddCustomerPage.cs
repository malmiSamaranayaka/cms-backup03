using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ProjectSwan.BasePage;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using System.Data;
using System.Windows.Forms;
using Xamarin.Forms;

namespace ProjectSwan.Pages
{
    public class AddCustomerPage : BaseClass
    {
        public OdooLoginPage odooLoginPage;

        //create an instance of a driver
        public static IWebDriver driver;


        //create a constructor
        public AddCustomerPage(IWebDriver driver)
        {
            AddCustomerPage.driver = driver;

        }

        // //Get the title of the page 
        public String getTitle()
        {
            WebDriverWait wait1 = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait1.Until(ExpectedConditions.ElementExists(By.XPath("//h2[text()='Add customer']")));
            return driver.Title;
        }

        /*Page objects for web elements
         */
        public static readonly By AddCustomerTitle = By.XPath("//h2[text()=\'Add customer\']");
        public static readonly By FirstName = By.Id("add--customer-first-name");
        public static readonly By LastName = By.Id("add--customer-last-name");
        public static readonly By EmailAddress = By.Id("add--customer-email-address");
        public static readonly By ContactNumber = By.Id("add--customer-contact-no");
        public static readonly By AddressLine1 = By.Id("add--customer-address-1");
        public static readonly By AddressLine2 = By.Id("add--customer-address-2");
        public static readonly By City = By.Id("add--customer-city");
        public static readonly By Postcode = By.Id("add--customer-postcode");
        public static readonly By ExpectedDeliveryDateField = By.Name("add--customer-del-date");
        public static readonly By ExpectedDeliveryDate = By.XPath("//*[@class='dp__calendar_row'][last()]/div[7]");
        public static readonly By CustomerPriceField = By.Id("add--customer-select-customer-price");
        public static readonly By CustomerPrice = By.XPath("//*[@id='add--customer-select-customer-price']//option[text()='Test MultiProduct']");
        public static readonly By AddCustomerButton = By.XPath("//button[@type='submit']//*[text()='Add customer']");


        /* Page methods
         */
        //Add first name
        public void EnterFirstName(String value)
        {
            driver.FindElement(FirstName).SendKeys(value);
        }

        //Add last name
        public void EnterLasttName(String value)
        {
            driver.FindElement(LastName).SendKeys(value);
        }

        //Add email address
        public void EnterEmailAddress(String value)
        {
            driver.FindElement(EmailAddress).SendKeys(value);
        }

        //Add phone number
        public void EnterPhoneNumber(String value)
        {
            driver.FindElement(ContactNumber).SendKeys(value);
        }

        //Add address Line 1
        public void EnterAddressLine1(String value)
        {
            driver.FindElement(AddressLine1).SendKeys(value);
        }

        //Add address line 2
        public void EnterAddressLine2(String value)
        {
            driver.FindElement(AddressLine2).SendKeys(value);
        }

        //Add city
        public void EnterCity(String value)
        {
            driver.FindElement(City).SendKeys(value);
        }

        //Add postcode
        public void EnterPostcode(String value)
        {
            driver.FindElement(Postcode).SendKeys(value);
        }

        //Choose delivery date as the last displayed date
        public void ChooseDeliveryDate()
        {
            var e = driver.FindElement(By.XPath(".//span[text()='Add customer']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", e);

            driver.FindElement(ExpectedDeliveryDateField).Click();
            WebDriverWait wait2 = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait2.Until(ExpectedConditions.ElementExists(By.XPath("//*[@class='dp__calendar_row'][last()]/div[1]")));
            driver.FindElement(ExpectedDeliveryDate).Click();
        }


        //Choose Test multi prodcut as the customer price
        public void ChooseCustomerPrice()
        {
            driver.FindElement(CustomerPriceField).Click();
            WebDriverWait wait3 = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait3.Until(ExpectedConditions.ElementExists(By.XPath("//*[@id='add--customer-select-customer-price']//option[text()='Test MultiProduct']")));
            driver.FindElement(CustomerPrice).Click();
        }

        public CustomerHomePage ClickAddCustomerButton()
        {
            var e = driver.FindElement(By.XPath(".//span[text()='Add customer']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", e);
            driver.FindElement(AddCustomerButton).Click();
            return new CustomerHomePage(driver);
        }
    }
}
