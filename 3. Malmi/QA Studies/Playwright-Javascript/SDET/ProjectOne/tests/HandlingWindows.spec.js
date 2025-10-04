const {test, expect, chromium} = require ('@playwright/test');

test ('Handle pages/windows', async ()=>{

    //created a browser
    const browser = await chromium.launch()
    //using the browser, created a new context
    const context = await browser.newContext()

    //using the context, created a new page
    const page1 = await context.newPage()
    const page2 = await context.newPage()

    const allPages = context.pages()
    console.log("No of pages created :", allPages.length)

    await page1.goto("https://opensource-demo.orangehrmlive.com/web/index.php/auth/login");
    await expect(page1).toHaveTitle("OrangeHRM");

    await page2.goto("https://www.orangehrm.com/");
    await expect(page2).toHaveTitle("Human Resources Management Software | OrangeHRM");

})

test.only ('Handle multiple pages/windows', async ()=>{

    //created a browser
    const browser = await chromium.launch()
    //using the browser, created a new context
    const context = await browser.newContext()

    //using the context, created a new page
    const page1 = await context.newPage()
   
    const allPages = context.pages()
    console.log("No of pages created :", allPages.length)

    await page1.goto("https://opensource-demo.orangehrmlive.com/web/index.php/auth/login");
    await expect(page1).toHaveTitle("OrangeHRM");

    const pagePromise = context.waitForEvent('page')
    await page1.locator("//a[text()='OrangeHRM, Inc']").click();

    const page2 = await pagePromise;
    await expect(page2).toHaveTitle("Human Resources Management Software | OrangeHRM");

})