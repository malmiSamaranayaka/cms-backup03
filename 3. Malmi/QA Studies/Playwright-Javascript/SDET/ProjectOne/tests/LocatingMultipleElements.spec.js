
const { test, expect } = require('@playwright/test');

test('LocatorMultipleElements', async ({page})=> {

await page.goto('https://www.demoblaze.com/index.html');

/*
const links = await page.$$('a');
for(const link of links)
{
   const linktext = await link.textContent(); //return the text of the element
   console.log(linktext);

}
*/

//page.waitForSelector("//*[@id='nava']");
//page.waitForSelector("//div[@id='tbodyid']");

const products = await page.$$("//div[@id='tbodyid']//div/h4/a");

for (const product of products)
{
   const productName = await product.textContent();
   console.log(productName)
}

})
