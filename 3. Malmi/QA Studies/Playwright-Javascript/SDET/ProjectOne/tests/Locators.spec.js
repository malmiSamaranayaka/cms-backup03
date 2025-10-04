
const { test, expect } = require('@playwright/test');

test('Locators', async ({page})=> {

    await page.goto('https://www.demoblaze.com/index.html');

    //Click on login button - property
    await page.click('id=login2');

    //Provide user name - css
    await page.fill('#loginusername','pavanol');

    //provide password
    await page.fill('input[id=loginpassword]','test@123');

    //click on login button
    await page.click("//button[text()='Log in']");

    //verify the logout link availability
    const logoutlink = await page.locator("//*[text()='Log out']");
    await expect(logoutlink).toBeVisible();

})
