process.env.RUNTIME_NODE_MODULES='C:/Users/user/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules'
import {Presentation,PresentationFile} from '@oai/artifact-tool'
import fs from 'node:fs/promises'
import {makeSpeakerNotesParagraphs,finalizePresentation} from 'file:///C:/Users/user/.codex/plugins/cache/openai-primary-runtime/presentations/26.1218.11356/skills/presentations/container_tools/artifact_tool_utils.mjs'
import {defineLayoutSlot,fillLayoutSlot} from 'file:///C:/Users/user/.codex/plugins/cache/openai-primary-runtime/presentations/26.1218.11356/skills/presentations/container_tools/native_layout_slots.mjs'
const base='C:/Projects/NASHMI/Presentation',dir=base+'/.pitch-studio',tools='C:/Users/user/.codex/plugins/cache/openai-primary-runtime/presentations/26.1218.11356/skills/presentations/container_tools/'
const face='Arial Narrow',fontPolicy={basis:'design',families:[face]}
const white='#FFFFFF',black='#07110D',green='#005B39'
const p=Presentation.create({slideSize:{width:1280,height:720}})
const pos=(left,top,width,height)=>({left,top,width,height})
const style=(size,bold=false,italic=false,color=black)=>({fontSize:size+'pt',bold,italic,color,typeface:face})
function slide(label,title,position,sz){
const m=p.masters.add(label+' master'),l=p.layouts.add(label)
l.setParentLayoutId(m.id)
const t=defineLayoutSlot(l,{index:0,type:'title',name:'Title',position,style:{...style(sz,true,true,green),insets:0,verticalAlignment:'middle',alignment:'left',wrap:'none',autoFit:'none'}})
const s=p.slides.add({layoutId:l.id})
s.background.fill=white
fillLayoutSlot(s,t,title)
return s
}
async function image(s,name,alt,position){
s.images.add({name,blob:await fs.readFile(dir+'/'+name+'.png'),contentType:'image/png',fit:'contain',position,alt})
}
const s=slide('Storefront','NASHMI',pos(36,8,359,166),77)
const copy=s.shapes.add({geometry:'textbox',name:'The shopping experience',position:pos(414,10,600,166),fill:'none',line:{fill:'none',width:0,style:'solid'}})
copy.text.style={insets:0,verticalAlignment:'middle',alignment:'left',wrap:'square',autoFit:'none'}
const para=(txt,st,gap=0)=>({runs:[{run:txt,style:st}],paragraphStyle:{spaceAfterPoints:gap,spaceBeforePoints:0,bulletCharacter:''}})
copy.text=[para('Independent fanwear for Jordan’s football fans',style(23,true),600),para('Browse four collections inspired by Jordan’s football story. Ask our assistant in Arabic or English for a jersey that fits your size and budget.',style(17.5))]
await image(s,'logo','NASHMI Arabic wordmark',pos(1040,54,194,79.61))
await image(s,'store','NASHMI online store showing the category menu and stadium campaign',pos(0,189.333333,1280,530.666667))
s.speakerNotes.text=makeSpeakerNotesParagraphs({cues:['Imagine buying a gift for a fan who remembers the night Jordan qualified for its first World Cup. You know their size and how much you want to spend. Where do you start?', 'At NASHMI you can open the 2026 collection to find designs celebrating that moment. Or you can ask for a red jersey in XXL under 50 dinars. The assistant checks the catalog and shows available options in Arabic or English.', 'The football mascot even tries on items as you add them to your cart.'],sources:['NASHMI Project Brief, Purpose and Product collections. Phase 5C storefront assistant report and Verification/Companion/REPORT.md.','Homepage capture from Verification/FootballPlayer/Studio/page.png. Approved logo from the NASHMI theme, Content/images/nashamafanmark.svg.']})
const b=slide('Canvas','BUSINESS MODEL CANVAS',pos(38,10,975,94),46)
await image(b,'logo','NASHMI',pos(1094,28,144,59.1))
const t=b.tables.add({name:'NASHMI business model',rows:3,columns:6,left:38,top:122,width:1204,height:560,columnWidths:[216,245,141,141,245,216]})
t.styleOptions={headerRow:false,bandedRows:false,bandedColumns:false,firstColumn:false,lastColumn:false,totalRow:false}
const heights=[205,205,150]
for(let i=0;i<3;i++)t.rows[i].height=heights[i]
const line={style:'solid',width:1.35,fill:'#9EB6AB'}
for(let r=0;r<3;r++)for(let c=0;c<6;c++){
const cell=t.getCell(r,c)
cell.fill=r==2?black:c==2||c==3?green:white
cell.anchor='top'
cell.margins={left:17,right:14,top:17,bottom:10}
cell.borders={top:line,bottom:line,left:line,right:line}
}
for(const [startRow,startColumn,endRow,endColumn] of [[0,0,1,0],[0,2,1,3],[0,5,1,5],[2,0,2,2],[2,3,2,5]])t.merge({startRow,startColumn,endRow,endColumn})
function block(r,c,h,...body){
const center=r==0&&c==2,dark=r==2||center
const cell=t.getCell(r,c)
cell.value=[para(h,style(17,true,true,dark?white:green),950),...body.map((part,i)=>para(part,style(center?19:16.5,false,false,dark?white:black),i<body.length-1?1200:0))]
}
block(0,0,'KEY PARTNERS','Proposed partners include sportswear makers and local print shops.','Courier services would deliver orders.')
block(0,1,'KEY ACTIVITIES','Select merchandise, track stock by size and ship orders.')
block(1,1,'KEY RESOURCES','NASHMI designs, product photos and inventory records.')
block(0,2,'VALUE PROPOSITIONS','Fans can celebrate Jordan’s first World Cup qualification with the “We Made History” jersey.','Our assistant checks which sizes are in stock and within budget.')
block(0,4,'CUSTOMER RELATIONSHIPS','Shoppers can ask for advice and track their orders.')
block(1,4,'CHANNELS','Fans shop on the website by collection or product type.')
block(0,5,'CUSTOMER SEGMENTS','Jordanian football supporters at home and abroad.','Friends and relatives buying gifts for fans.')
block(2,0,'COST STRUCTURE','Inventory, printing, packaging, delivery and store upkeep.')
block(2,3,'REVENUE STREAMS','Direct sales of jerseys, sportswear, footwear and accessories to fans.')
b.speakerNotes.text=makeSpeakerNotesParagraphs({cues:['Our proposed business sells directly to fans. A supporter might choose a jersey for match day, while a relative might start with a gift budget. Both use the same store.', 'On the supply side, we would work with sportswear makers and printers and use couriers for delivery. These are proposed partnerships. We would need to keep stock accurate for each size so shoppers can buy the item they choose.', 'To test the business model, we would start with one collection and compare the selling price of each order with the costs of the merchandise, printing, packaging and delivery. The amount left would have to cover the cost of running the store.'],sources:['NASHMI Project Brief, Commerce. Phase 2B report, catalog entry NSH-JER-013. Documentation/DECISION-LOG.md, Merchandise and Journey collections.','The customer segments, proposed suppliers, costs and sales model are planning assumptions for the university project.']})
const candidatePath=dir+'/pitch-2.pptx'
await (await PresentationFile.exportPptx(p)).save(candidatePath)
await finalizePresentation({workspaceDir:base,candidatePath,finalPath:base+'/Pitch/NASHMI-Pitch.pptx',pythonExecutable:'C:/Users/user/.cache/codex-runtimes/codex-primary-runtime/dependencies/python/python.exe',integrityValidatorPath:tools+'inspect_presentation_package_integrity.py',layoutValidatorPath:tools+'inspect_presentation_layout_geometry.py',layoutArgs:['--expected-slide-size-emu','12192000,6858000','--validate-bullet-geometry','--cover-role','cover','--require-native-table-slide','2'],explicitTotalSlideCount:2,requiredNativeTableOwnerSlides:[2],fontPolicy,verifyArtifactToolImport:true,receiptPath:dir+'/validation.json'})
console.log('Finalized')

