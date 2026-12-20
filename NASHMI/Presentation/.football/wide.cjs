const {chromium}=require('playwright'),sharp=require('sharp');
(async()=>{const b=await chromium.launch({channel:'chrome',headless:true});
try{
const page=await b.newPage({viewport:{width:1920,height:1200},reducedMotion:'reduce',deviceScaleFactor:1.25});
await page.goto('http://localhost:59580/',{waitUntil:'domcontentloaded',timeout:60000});
await page.evaluate(()=>document.fonts.ready);await page.waitForTimeout(600);
const rect=await page.locator('.campaign').first().boundingBox();
const head=await page.locator('.match-header').first().boundingBox();
console.log(rect,head);
await page.screenshot({path:'wide.png',clip:{x:0,y:head.height,width:1920,height:rect.y+rect.height-head.height}});
await sharp('wide.png').resize(960).png().toFile('wide-sm.png');
}finally{await b.close()}})()
