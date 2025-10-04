package SampleApp;

import org.openqa.selenium.WebDriver;
import org.openqa.selenium.chrome.ChromeDriver;


public class HelloWorld {
    public static void main(String[] args)
    {
        System.setProperty("WebDriver.chrome.driver","\\C:\\chromedriver.exe\\");
        WebDriver driver = new ChromeDriver();
        driver.get("http://www.google.com");
        driver.quit();

    }
}
