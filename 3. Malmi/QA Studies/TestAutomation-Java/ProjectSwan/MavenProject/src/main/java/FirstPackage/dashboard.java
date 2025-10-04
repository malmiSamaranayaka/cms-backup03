package FirstPackage;

import org.bouncycastle.oer.its.etsi102941.Url;
import org.openqa.selenium.By;
import org.openqa.selenium.WebDriver;
import org.openqa.selenium.chrome.ChromeDriver;
import  io.github.bonigarcia.wdm.WebDriverManager;

import java.net.URL;

public class dashboard {
    public static void main(String[] args) {
        WebDriverManager.chromedriver().setup();
        WebDriver driver = new ChromeDriver();
        driver.manage().window().maximize();
        driver.get("https://installations-qa.ohme-ev.com/jobs");
        driver.findElement(By.id("login-email")).sendKeys("dhruvil.goswami+13022401main@ohme-ev.com");
        driver.findElement(By.id("login-password")).sendKeys("MyPassword@123");
        driver.findElement(By.xpath("/html/body/div[2]/div/div/div[1]/main/form/button")).click();


    }
}
