const {chromium}=require('playwright'),sharp=require('sharp');
(async()=>{
await sharp('C:/Projects/NASHMI/Source/src/Presentation/Nop.Web/Themes/NASHMI/Content/images/nashamafanmark.svg',{density:110}).png().toFile('logo.png');
await sharp('logo.png').resize(310).png().toFile('mark.png');
const b=await chromium.launch({channel:'chrome',headless:true});
try{
const page=await b.newPage({viewport:{width:1536,height:1120},reducedMotion:'reduce',deviceScaleFactor:1.5});
await page.goto('http://localhost:59580/',{waitUntil:'domcontentloaded',timeout:60000});
await page.evaluate(()=>document.fonts.ready);await page.waitForTimeout(1700);
console.log(await page.evaluate(()=>[document.title,document.documentElement.lang,Array.from(document.querySelectorAll('main section, header, .nashmi-assistant')).slice(0,6).map(el=>[el.className,el.offsetTop,el.offsetHeight])])); 
await page.screenshot({path:'store.png'});
await sharp('store.png').resize(960).png().toFile('small.png');
}finally{await b.close()}})()
