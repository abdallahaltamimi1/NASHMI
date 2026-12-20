const {chromium}=require('playwright'), sharp=require('sharp'),fs=require('node:fs');
const studio='C:/Projects/NASHMI/Verification/GoldPlayer/Studio/';
const three='C:/Projects/NASHMI/Verification/FootballPlayer/Studio/node_modules/three/build/';
(async()=>{const b=await chromium.launch({channel:'chrome',headless:true,args:['--enable-unsafe-swiftshader']});
try{
const p=await b.newPage();
await p.route('http://studio.test/**',r=>{
 const path=new URL(r.request().url()).pathname.slice(1);
 if(!path)return r.fulfill({contentType:'text/html',body:'<html></html>'});
 if(path.startsWith('three'))return r.fulfill({contentType:'application/javascript',path:three+(path==='three.js'?'three.module.js':path)});
 return r.fulfill({path:studio+path});
});
await p.goto('http://studio.test/');
await p.evaluate(async()=>{window.shot=(await import('/player.mjs')).shot});
const frames=[];
for(let i=0;i<36;i++){
 const shot=await p.evaluate(i=>window.shot(['preview',i]),(i+2)%36);
 const frame=Buffer.from(shot.split(',')[1],'base64');
 const scaled=await sharp(frame).resize(294,420).ensureAlpha().raw().toBuffer();
 frames.push(scaled);
 if(!i)await sharp(frame).resize(175).png().toFile('first.png');
}
const info=await sharp(Buffer.concat(frames),{raw:{width:294,height:420*36,channels:4,pageHeight:420}}).gif({loop:0,delay:52,effort:5,dither:0.55}).toFile('mascot.gif');
console.log(info);
}finally{await b.close()}})()
