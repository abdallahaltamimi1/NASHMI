import JSZip from 'jszip'
import fs from 'node:fs/promises'
import {finalizePresentation} from 'file:///C:/Users/user/.codex/plugins/cache/openai-primary-runtime/presentations/26.1218.11356/skills/presentations/container_tools/artifact_tool_utils.mjs'
const source='C:/Projects/NASHMI/Presentation/Pitch/NASHMI-More-Than-Football.pptx',dir='C:/Projects/NASHMI/Presentation/.studio-cover',tools='C:/Users/user/.codex/plugins/cache/openai-primary-runtime/presentations/26.1218.11356/skills/presentations/container_tools/'
const original=await JSZip.loadAsync(await fs.readFile(source))
const changed=await JSZip.loadAsync(await fs.readFile('export.pptx'))
const sl='ppt/slides/slide1.xml'
let xml=await changed.file(sl).async('string')
// The studio plate sits at the back, with the logo and live type in its negative space.
const product=xml.match(/<p:pic>[\s\S]*?<\/p:pic>/g).find(x=>x.includes('Jordan 2026'))
if(!product)throw Error('product photo')
xml=xml.replace(product,'').replace('</p:grpSpPr>','</p:grpSpPr>'+product.replace('name=""','name="Jordan 2026 studio photograph"'))
xml=xml.replace('name="" descr="NASHMI','name="Original NASHMI logo" descr="NASHMI')
// Set native PowerPoint all caps so the original editable words keep their exact casing.
xml=xml.replace(/<p:sp>[^]*?<\/p:sp>/g,shape=>{
 const title=shape.includes('name="Title"')
 if(!title&&!/name="(Football|National Identity|Innovation)"/.test(shape))return shape
 return shape.replace(/<a:rPr /g, '<a:rPr cap="all" spc="'+(title?-130:25)+'" ')
})
const ground=xml.match(/<p:sp>[\s\S]*?<\/p:sp>/g).find(x=>x.includes('Black studio backdrop'))
xml=xml.replace(ground,'').replace('</p:pic>','</p:pic>'+ground)
original.file(sl,xml)
for(const path of ['ppt/slides/_rels/slide1.xml.rels','ppt/notesSlides/notesSlide1.xml','ppt/media/image2.png']){
 original.file(path,await changed.file(path).async('nodebuffer'))
}
original.remove('ppt/media/image.gif')
if(!(await changed.file('ppt/media/image2.png').async('nodebuffer')).equals(await fs.readFile('studio.png')))throw Error('photo mismatch')
const candidatePath=dir+'/candidate.pptx'
await fs.writeFile(candidatePath,await original.generateAsync({type:'nodebuffer',compression:'DEFLATE'}))
if(process.argv[2]){
 await finalizePresentation({workspaceDir:'C:/Projects/NASHMI/Presentation',sourcePresentationPath:source,candidatePath,finalPath:'C:/Projects/NASHMI/Presentation/Pitch/NASHMI-More-Than-Football-Studio.pptx',pythonExecutable:'C:/Users/user/.cache/codex-runtimes/codex-primary-runtime/dependencies/python/python.exe',integrityValidatorPath:tools+'inspect_presentation_package_integrity.py',layoutValidatorPath:tools+'inspect_presentation_layout_geometry.py',layoutArgs:['--expected-slide-size-emu','13716000,7715250','--validate-bullet-geometry','--cover-role','preserve','--require-native-table-slide','2'],explicitTotalSlideCount:2,requiredNativeTableOwnerSlides:[2],fontPolicy:{basis:'reference',families:['Arial Narrow'],referencePath:source,referenceSha256:(await import('node:crypto')).createHash('sha256').update(await fs.readFile(source)).digest('hex')},verifyArtifactToolImport:true,receiptPath:dir+'/validation.json'})
 console.log('Final file saved')
}
