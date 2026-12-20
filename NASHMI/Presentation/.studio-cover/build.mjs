import {FileBlob,PresentationFile} from '@oai/artifact-tool'
import fs from 'node:fs/promises'
import {makeSpeakerNotesParagraphs,finalizePresentation} from 'file:///C:/Users/user/.codex/plugins/cache/openai-primary-runtime/presentations/26.1218.11356/skills/presentations/container_tools/artifact_tool_utils.mjs'
const src='C:/Projects/NASHMI/Presentation/Pitch/NASHMI-More-Than-Football.pptx',dir='C:/Projects/NASHMI/Presentation/.studio-cover',tools='C:/Users/user/.codex/plugins/cache/openai-primary-runtime/presentations/26.1218.11356/skills/presentations/container_tools/'
const p=await PresentationFile.importPptx(await FileBlob.load(src))
const s=p.slides.getItem(0)
const prev=await p.inspect({select:"$.slides[*]", include:["layout","id","elements.id","elements.kind","elements.name","elements.text","elements.alt","elements.position"]})
const elements=prev.records[0].elements

const pick=key=>p.resolve(elements.find(e=>e.name===key||e.alt===key).id)
const pos=(left,top,width,height)=>({left,top,width,height})
const clear={fill:'none',width:0,style:'solid'}
const face='Arial Narrow',white='#FFFFFF',black='#101010',green='#174B36'
const textStyle=(size,bold=true,italic=true,color=white)=>({typeface:face,bold,italic,color,fontSize:size+'pt',verticalAlignment:'middle',insets:0,wrap:'none',alignment:'left',autoFit:'none'})
s.background.fill=black
p.delete(elements.find(e=>e.alt?.includes('assistant')).id)
const img=pick('NASHMI storefront with its navigation and stadium campaign')
img.replace({blob:await fs.readFile('studio.png'),contentType:'image/png',alt:'Jordan 2026 white jersey and NASHMI football under forest green studio lighting'})
img.frame=pos(0,0,1440,810)
img.fit='cover'
// A native soft edge anchors the type on solid #101010 while keeping the plate replaceable.
s.shapes.add({name:'Black studio backdrop',geometry:'rect',position:pos(0,0,730,810),line:clear,
 fill:{type:'gradient',gradientKind:'linear',angleDeg:0,stops:[{offset:0,color:'#101010'},{offset:63000,color:'#101010'},{offset:100000,color:'#101010/0'}]}})
const logo=pick('NASHMI Arabic wordmark')
logo.frame=pos(74,56,191,78.46)
const t=pick('Title')
t.position=pos(70,182,644,284)
t.text='More Than\nFootball'
t.text.style={...textStyle(89),lineSpacing:0.78}
t.text.get("Football").fontSize=100*96/72
const a=pick('About NASHMI')
a.position=pos(77,486,628,108)
a.text.style={...textStyle(22.5,false,false),wrap:'square'}
for(const [txt,x,w] of [['Football',76,119],['National Identity',248,219],['Innovation',516,146]]){
 const kw=pick(txt)
 kw.position=pos(x,689,w,48)
 kw.text.style=textStyle(19.5)
}
for(const x of [200,469]){
 const slash=s.shapes.add({name:'Keyword separator',geometry:'textbox',fill:'none',line:clear,position:pos(x,686,37,50)})
 slash.text='/'
 slash.text.style={...textStyle(30,true,true,green),alignment:'center'}
}
s.speakerNotes.text=makeSpeakerNotesParagraphs({
 cues:['What does a shirt mean to a fan who remembers the night Jordan qualified for its first World Cup?', 'The Arabic words on this jersey mean “We made history.” The design gives fans a way to wear a memory they share with family and friends.', 'Shoppers can explore themed collections in English or Arabic and ask for help finding a gift in the right size and price range.'],
 sources:['NASHMI product catalog, Kelme White Jersey (NSH-JER-001) and Nashmi Football (NSH-ACC-014). The studio image is an AI-assisted rendering of these two products.', 'NASHMI storefront wordmark and original project introduction.']})
await fs.writeFile('updated-layout.json',await (await s.export({format:'layout'})).text())
await (await PresentationFile.exportPptx(p)).save(dir+'/export.pptx')

