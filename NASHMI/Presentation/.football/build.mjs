import {Presentation, PresentationFile} from '@oai/artifact-tool'
import fs from 'node:fs/promises'
import {makeSpeakerNotesParagraphs,makeNativeBulletParagraphs,finalizePresentation} from 'file:///C:/Users/user/.codex/plugins/cache/openai-primary-runtime/presentations/26.1218.11356/skills/presentations/container_tools/artifact_tool_utils.mjs'
import {defineLayoutSlot,fillLayoutSlot} from 'file:///C:/Users/user/.codex/plugins/cache/openai-primary-runtime/presentations/26.1218.11356/skills/presentations/container_tools/native_layout_slots.mjs'
const base='C:/Projects/NASHMI/Presentation',dir=base+'/.football',tools='C:/Users/user/.codex/plugins/cache/openai-primary-runtime/presentations/26.1218.11356/skills/presentations/container_tools/'
const face='Arial Narrow',fontPolicy={basis:'design',families:[face]}
const white='#FFFFFF',black='#0B1712',green='#064D36',gold='#F2CF81',bronze='#926619'
const p=Presentation.create({slideSize:{width:1440,height:810}})
const pos=(left,top,width,height)=>({left,top,width,height})
const style=(size,bold=false,italic=false,color=black)=>({fontSize:size+'pt',bold,italic,color,typeface:face})
const baseText={insets:0,verticalAlignment:'middle',alignment:'left',wrap:'none',autoFit:'none'}
function page(label,title,position,size){
 if(title.endsWith('.'))throw Error(title)
 const m=p.masters.add(label+' master'),l=p.layouts.add(label)
 l.setParentLayoutId(m.id)
 const titleSlot=defineLayoutSlot(l,{index:0,type:'title',name:'Title',position,style:{...baseText,...style(size,true,true,green)}})
 const s=p.slides.add({layoutId:l.id})
 s.background.fill=white
 fillLayoutSlot(s,titleSlot,title)
 return s
}
async function image(s,file,alt,position){
 s.images.add({name:alt,blob:await fs.readFile(file),contentType:file.endsWith('gif')?'image/gif':'image/png',fit:'contain',position,alt})
}
function copy(s,name,text,position,st,wrap='none'){
 const a=s.shapes.add({name,geometry:'textbox',position,fill:'none',line:{fill:'none',width:0,style:'solid'}})
 a.text=text
 a.text.style={...baseText,...st,wrap}
 return a
}
const s=page('Storefront','More Than Football',pos(353,6,818,104),68)
await image(s,'logo.png','NASHMI Arabic wordmark',pos(52,69,247,101.36))
copy(s,'About NASHMI','NASHMI is an online store for Jordanian football fans, combining football, national identity, and technology.',pos(358,109,712,71),style(23),'square')
const pillars=[['Football',358,146],['National Identity',579,241],['Innovation',887,194]]
for(const [name,x,w] of pillars)copy(s,name,name,pos(x,190,w,41),style(21,true,true,bronze))
await image(s,'mascot.gif','NASHMI shopping assistant juggling a football',pos(1191,7,162.4,232))
await image(s,'wide.png','NASHMI storefront with its navigation and stadium campaign',pos(0,249,1440,561))
s.speakerNotes.text=makeSpeakerNotesParagraphs({
 cues:['Imagine choosing a match-day gift for a Jordanian football fan who lives abroad. Which jersey would remind them of watching a game with family?', 'The History collection celebrates Jordan’s qualification for the 2026 World Cup. A fan can wear that memory on a shirt.', 'A shopper can ask the football mascot for a jersey in their size and price range, in Arabic or English. As they add items to the cart, the mascot tries them on.'],
 sources:['NASHMI storefront, English home page and History collection. The storefront image captures the live local homepage.', 'NASHMI theme, nashamafanmark.svg. NASHMI shopping companion, GoldPlayer studio animation and Companion verification report.']})
const b=page('Business model','Business Model Canvas',pos(41,3,1160,98),49)
await image(b,'logo.png','NASHMI Arabic wordmark',pos(1242,20,153,62.8))
const t=b.tables.add({name:'Business Model Canvas',rows:3,columns:6,left:39,top:109,width:1362,height:666,columnWidths:[252,271,158,158,271,252]})
t.styleOptions={headerRow:false,bandedRows:false,bandedColumns:false,firstColumn:false,lastColumn:false,totalRow:false}
const heights=[235,235,196]
for(let i=0;i<3;i++)t.rows[i].height=heights[i]
const line={style:'solid',width:1.4,fill:'#A7BDB4'}
for(let r=0;r<3;r++)for(let c=0;c<6;c++){
 const cell=t.getCell(r,c)
 cell.fill=r===2?'#0C201B':c===2||c===3?green:[1,4].includes(c)?'#F4F7F4':white
 cell.anchor='top'
 cell.margins={left:17,right:12,top:16,bottom:10}
 cell.borders={top:line,bottom:line,left:line,right:line}
}
for(const [startRow,startColumn,endRow,endColumn] of [[0,0,1,0],[0,2,1,3],[0,5,1,5],[2,0,2,2],[2,3,2,5]])t.merge({startRow,startColumn,endRow,endColumn})
function block(r,c,h,...body){
 if(h.endsWith('.'))throw Error(h)
 const center=r===0&&c===2,dark=r===2||center,tall=r===0&&[0,2,5].includes(c)
 const cell=t.getCell(r,c)
 const head={runs:[{run:h,style:style(19,true,true,dark?gold:green)}],paragraphStyle:{spaceAfterPoints:r===2?850:1200,spaceBeforePoints:0,bulletCharacter:''}}
 const list=makeNativeBulletParagraphs(body,{marginLeftPoints:12,hangingPoints:12,spaceAfterPoints:tall?21:r===2?3:9})
 list.forEach((q,i)=>{
   q.runs=[{run:body[i],style:style(center?19:16.5,false,false,dark?white:black)}]
   q.paragraphStyle={bulletCharacter:'•',bulletSizePercent:110000,marginLeft:q.marginLeft,indent:q.indent,marginLeftPoints:q.marginLeft,indentPoints:q.indent}
   if(i===list.length-1)q.spaceAfter=0
 })
 cell.value=[head,...list]
}
block(0,0,'Key Partners','Sportswear suppliers','Local manufacturers','Delivery companies')
block(0,1,'Key Activities','Product design','Online sales','Digital marketing','Order management')
block(1,1,'Key Resources','E-commerce platform','Product inventory','Brand identity','AI shopping assistant')
block(0,2,'Value Propositions','Distinctive Jordanian merchandise','Themed football collections','Personalized AI shopping','Bilingual shopping experience')
block(0,4,'Customer Relationships','Personalized assistance','Customer support','Discounts and special offers')
block(1,4,'Channels','NASHMI website','Social media','Digital marketing')
block(0,5,'Customer Segments','Jordanian football fans','Sports enthusiasts','Jordanians abroad','Gift shoppers')
block(2,0,'Cost Structure','Product sourcing','Website and AI operations','Marketing','Shipping and packaging')
block(2,3,'Revenue Streams','Jersey sales','Sportswear and footwear sales','Accessories','Premium collections')
b.speakerNotes.text=makeSpeakerNotesParagraphs({
 cues:['Start with the fan buying a gift. They might discover a collection on social media and visit NASHMI to compare styles. The assistant helps them narrow down the options, and customer support can answer questions about an order.', 'To deliver that experience, we would work with sportswear suppliers and local manufacturers. Our team would manage stock and orders, and delivery companies would carry the products to customers.', 'We would earn revenue from merchandise sales. For each order, we would compare the selling price with sourcing, packaging and shipping costs. What remains would need to cover marketing and the cost of running the website and assistant.'],
 sources:['NASHMI university project, Business Model Canvas. Partner categories and revenue streams describe the intended commercial model.']})
const candidatePath=dir+'/draft.pptx'
await (await PresentationFile.exportPptx(p)).save(candidatePath)
console.log('Draft saved')
if(process.argv[2]){
await finalizePresentation({workspaceDir:base,candidatePath,finalPath:base+'/Pitch/'+process.argv[2]+'.pptx',pythonExecutable:'C:/Users/user/.cache/codex-runtimes/codex-primary-runtime/dependencies/python/python.exe',integrityValidatorPath:tools+'inspect_presentation_package_integrity.py',layoutValidatorPath:tools+'inspect_presentation_layout_geometry.py',layoutArgs:['--expected-slide-size-emu','13716000,7715250','--validate-bullet-geometry','--cover-role','cover','--require-native-table-slide','2'],explicitTotalSlideCount:2,requiredNativeTableOwnerSlides:[2],fontPolicy,requiredVerbatimHeadings:[{slide:1,text:'More Than Football'}],verifyArtifactToolImport:true,receiptPath:dir+'/validation.json'})
console.log('Finalized')}
