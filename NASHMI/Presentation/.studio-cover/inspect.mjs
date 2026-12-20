import {FileBlob,PresentationFile} from '@oai/artifact-tool'
import fs from 'node:fs/promises'
import {makeSpeakerNotesParagraphs,finalizePresentation} from 'file:///C:/Users/user/.codex/plugins/cache/openai-primary-runtime/presentations/26.1218.11356/skills/presentations/container_tools/artifact_tool_utils.mjs'
const src='C:/Projects/NASHMI/Presentation/Pitch/NASHMI-More-Than-Football.pptx',dir='C:/Projects/NASHMI/Presentation/.studio-cover',tools='C:/Users/user/.codex/plugins/cache/openai-primary-runtime/presentations/26.1218.11356/skills/presentations/container_tools/'
const p=await PresentationFile.importPptx(await FileBlob.load(src))
const s=p.slides.getItem(0)
const prev=await p.inspect({select:"$.slides[*]", include:["layout","id","elements.id","elements.kind","elements.name","elements.text","elements.alt","elements.position"]})
const elements=prev.records[0].elements
console.log(prev.records.map(r=>r.layout),JSON.stringify(elements))
console.log(JSON.stringify(s.layout.placeholders.summary()).slice(0,250),p.masters.items.length)
await fs.writeFile('original-layout.json',await (await s.export({format:'layout'})).text())
