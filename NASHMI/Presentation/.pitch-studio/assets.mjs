import sharp from 'sharp'
const folder="Presentation/.pitch-studio/"
await sharp('Source/src/Presentation/Nop.Web/Themes/NASHMI/Content/images/nashamafanmark.svg',{density:110}).png().toFile(folder+'logo.png')
await sharp('Verification/FootballPlayer/Studio/page.png').extract({left:0,top:122,width:1440,height:597}).png().toFile(folder+'store.png')
