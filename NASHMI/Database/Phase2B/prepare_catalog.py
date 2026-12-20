"""Deterministic extraction of user-approved art; no design generation or retouching."""
from pathlib import Path
from PIL import Image, ImageOps, ImageDraw
import re, json, shutil, hashlib

ROOT = Path(r'C:\Projects\NASHMI')
REFERENCE = ROOT/'Brand/References/Phase2B'
OUT = ROOT/'Database/Phase2B/images'
OUT.mkdir(exist_ok=True)
TEMP = Path(r'C:\Users\user\AppData\Local\Temp')
sources = {
    'jerseys-poster.png': TEMP/'codex-clipboard-f88e5aa3-de55-4fa5-b65e-edcccb828ab8.png',
    'sportswear-poster.png': TEMP/'codex-clipboard-a99b3c58-b6c5-4ac3-b71c-473c655ed047.png',
    'complete-catalog.png': TEMP/'codex-clipboard-c506fe9b-4413-4f8d-85a5-0b4b9cfeb5e8.png',
    'kelme-red.png': TEMP/'codex-clipboard-d32f9389-46a9-463a-bae8-729a7971c47c.png',
    'kelme-white.png': TEMP/'codex-clipboard-d733bd82-d08d-4468-ae93-77fbdd9ccb25.png',
    'kelme-black.png': TEMP/'codex-clipboard-83f25225-9c74-4c85-955e-e9e93e58af9c.png',
}
for name in ['المننخب6.avif','المنتخب5.avif','المنتخب4.avif','المنتخب3.avif','المنتخب.avif','المنتخب1.avif']:
    sources[name] = Path(r'C:\Users\user\Downloads')/name
for name, source in sources.items():
    dest=REFERENCE/name
    if not dest.exists(): shutil.copy2(source,dest)
    assert hashlib.sha256(source.read_bytes()).digest()==hashlib.sha256(dest.read_bytes()).digest()

spec=Path(r'C:\Users\user\.codex\attachments\d1c73bb1-cbc0-483b-b521-490efb75e117\Pasted text.txt').read_text(encoding='utf-8-sig')
rows=re.findall(r'^\| (NSH-(JER|SPW|FTW|ACC)-(\d+)) \| (.*?) \| (.*?) \| (\d+) \|',spec,re.M)
assert len(rows)==60
categories={'JER':('Jerseys','القمصان الرياضية'),'SPW':('Sportswear','الملابس الرياضية'),'FTW':('Footwear','الأحذية الرياضية'),'ACC':('Accessories','الإكسسوارات الرياضية')}
assign={
 'JER':[[1,3,7,13],[2,11],[10,14],[4,5,6,8,9,12,15]],
 'SPW':[[1,8,14],[5,13],[2,7,9,12,15],[3,4,6,10,11]],
 'FTW':[[1,7,9,11,13],[2,5,15],[4,6,8,10,12],[3,14]],
 'ACC':[[1,9,11],[2,3,4,8,10,12,13,15],[5,7,14],[6]],
}
collections=[('history','2026 — We Made History','2026 — كتبنا التاريخ'),('glory','2027 — Towards Glory','2027 — نحو المجد'),('future','2030 — The Dream Continues','2030 — الحلم مستمر'),('identity','Forever — I Am Nashmi','للأبد — أنا نشمي')]
colors={
 'JER':['White / Red','Black / Gold','Red','White / Red','White / Red','Red / White','White / Red','Black / Red / Green','White / Black','Green / Gold','Black / Gold','White / Red','Red / Gold','White / Green','Black / Gold'],
 'SPW':['Black / Gold','White / Green','Black / Red / Green','Sand / Black','Black / Gold','Red / White','Green / White','Black / Gold','Green / Gold','White / Black','White / Black','Black / Gold','Black / Gold','Black / Red','Grey / Red'],
 'FTW':['White / Black / Red','Black / Red / Green','Sand / Gold','Black / Gold','White / Green / Red','Blue','Black / Red','White / Green','Black / Gold','White / Grey','Black','White / Red','Black / Red','White / Grey','Black / White'],
 'ACC':['Black','Black','Black / Gold','Black','White / Red','Red / White','Black / Red / Green','Black / Gold','Red / Black','Black / Gold','Black / Red / Green','Black / Red','Black','White / Black / Red / Green','Black / Gold']}
color_ar={'White':'أبيض','Red':'أحمر','Black':'أسود','Gold':'ذهبي','Green':'أخضر','Sand':'رملي','Grey':'رمادي','Blue':'أزرق'}
stories={
 'JER':[
 ('The white base and red sleeve pattern keep the supplied Kelme design at the centre of this Jordanian fan selection.','الأرضية البيضاء ونقشة الأكمام الحمراء تحفظان تصميم Kelme المرفق ضمن اختيارات المشجع الأردني.'),
 ('A dark patterned body and gold details give the supplied black Kelme jersey its distinctive matchday character.','تمنح الأرضية الداكنة المزخرفة والتفاصيل الذهبية قميص Kelme الأسود المرفق حضوره المميز في يوم المباراة.'),
 ('Jordanian red and the supplied sleeve pattern carry the energy of the stands into this original Kelme design.','يحمل الأحمر الأردني ونمط الأكمام المرفق حماس المدرجات في تصميم Kelme الأصلي.'),
 ('The supplied JAKO white design recalls an earlier chapter of supporting Jordan, preserving its original marks.','يستحضر تصميم JAKO الأبيض المرفق فصلاً سابقاً من تشجيع الأردن مع الحفاظ على علاماته الأصلية.'),
 ('The supplied white Adidas jersey connects a familiar red-trimmed design with the memory of past matchdays.','يربط قميص Adidas الأبيض المرفق بتفاصيله الحمراء بين التصميم المألوف وذاكرة المباريات السابقة.'),
 ('The original red Adidas reference brings a historical jersey design into the retro selection without alteration.','يضيف مرجع Adidas الأحمر الأصلي تصميماً تاريخياً إلى مختارات التراث دون تغيير.'),
 ('The supplied number 16 photograph celebrates the visual memory of a classic Jordan shirt.','تحتفي صورة القميص رقم 16 المرفقة بالذاكرة البصرية لقميص أردني كلاسيكي.'),
 ('A Jordanian flag brushstroke crosses the dark concept jersey as an expression of everyday belonging.','تعبر لمسة مستوحاة من العلم الأردني القميص الداكن للتعبير عن الانتماء اليومي.'),
 ('Petra-inspired line art places a Jordanian landmark at the heart of this white concept jersey.','يضع رسم مستوحى من البترا معلماً أردنياً في قلب هذا القميص الأبيض التصوري.'),
 ('Green and mountain-inspired gold linework look toward the next chapter of a dream that continues.','يتطلع الأخضر وخطوط الجبال الذهبية إلى فصل جديد من حلم مستمر.'),
 ('Gold linework on black expresses the ambition of moving towards glory in 2027, a goal still ahead.','تعبر الخطوط الذهبية على الأسود عن طموح السير نحو المجد في 2027 بوصفه هدفاً قادماً.'),
 ('A red keffiyeh-inspired motif ties the white concept jersey to a shared visual language of identity.','تربط نقشة حمراء مستوحاة من الكوفية القميص الأبيض بلغة بصرية مشتركة للهوية.'),
 ('Red and a Petra-inspired motif recall the supporters who shared Jordan’s historic qualification journey.','يستحضر الأحمر ورسم مستوحى من البترا المشجعين الذين شاركوا رحلة التأهل الأردني التاريخية.'),
 ('The 2030 graphic and Jordanian colours point toward a future ambition, not an achieved tournament result.','تشير كتابة 2030 والألوان الأردنية إلى طموح مستقبلي لا إلى نتيجة بطولة تحققت.'),
 ('The Arabic Nashmi wordmark and gold accents make belonging the focus of this black concept jersey.','تجعل كلمة نشمي العربية والتفاصيل الذهبية الانتماء محور هذا القميص الأسود التصوري.')],
}
catalog=[]
for sku, code, number, ar, en, price in rows:
    n=int(number); category,category_ar=categories[code]
    ci=next(i for i,ns in enumerate(assign[code]) if n in ns)
    ck,ce,ca=collections[ci]
    color=colors[code][n-1]; car=' / '.join(color_ar[c] for c in color.split(' / '))
    story_en,story_ar=(stories['JER'][n-1] if code=='JER' else (
      f'{en} brings {color.lower()} into the {ce} selection. Its approved fan concept connects {"a shared memory of achievement" if ci==0 else "the ambition of future matchdays" if ci in (1,2) else "everyday Jordanian belonging"} with the form shown in the catalog artwork.',
      f'يجمع {ar} بين ألوان {car} ومجموعة {ca}. يربط التصميم التشجيعي المعتمد بين {"ذاكرة الإنجاز المشتركة" if ci==0 else "طموح المباريات القادمة" if ci in (1,2) else "الانتماء الأردني اليومي"} والشكل الظاهر في مرجع الكتالوج.'))
    original=code=='JER' and n<=7
    sizes=([str(x) for x in range(36,47)] if code=='FTW' else ['S','M','L','XL','XXL'] if code in ('JER','SPW') else [])
    short_en=f'{en} — {color.lower()}. '+('Supplied original jersey reference.' if original else 'Approved Jordan-inspired fan concept.')
    short_ar=f'{ar} — {car}. '+('مرجع القميص الأصلي المرفق.' if original else 'تصميم تشجيعي تصوري معتمد مستوحى من الأردن.')
    caution_en='Development catalog: prices and stock are test data. Materials, dimensions, fit and commercial availability require confirmation. '+('Original supplied artwork; no licensing or authenticity guarantee is asserted.' if original else 'Concept artwork, not a verified photograph of manufactured merchandise or a claim of official licensed status.')
    caution_ar='كتالوج تطوير: الأسعار والمخزون بيانات اختبار. الخامات والأبعاد والملاءمة والتوفر التجاري تحتاج إلى تأكيد. '+('المرجع الأصلي المرفق دون ادعاء ضمان الأصالة أو الترخيص.' if original else 'الرسم تصميم تصوري وليس صورة موثقة لبضاعة مصنعة أو ادعاء ترخيص رسمي.')
    if ci in (1,2):
      caution_en+=' The 2027 and 2030 collections express future ambitions, not achieved results.'
      caution_ar+=' تعبر مجموعتا 2027 و2030 عن طموحات مستقبلية وليستا إنجازات متحققة.'
    full_en=f'<h3>Design story</h3><p>{story_en}</p><h3>Catalog details</h3><p>Category: {category}. Collection: {ce}. Colours: {color}. Sizes: {", ".join(sizes) if sizes else "One Size (development option; final fit/dimensions pending)"}.</p><p>{caution_en}</p>'
    full_ar=f'<h3>حكاية التصميم</h3><p>{story_ar}</p><h3>تفاصيل الكتالوج</h3><p>الفئة: {category_ar}. المجموعة: {ca}. الألوان: {car}. المقاسات: {"، ".join(sizes) if sizes else "مقاس واحد للتطوير؛ الملاءمة والأبعاد النهائية قيد التأكيد"}.</p><p>{caution_ar}</p>'
    # Keep supplied original RGB pixels/designs; only contain/pad for the gallery.
    if original:
      original_names=['kelme-white.png','kelme-black.png','kelme-red.png','المنتخب3.avif','المنتخب4.avif','المنتخب1.avif','المنتخب5.avif']
      src=original_names[n-1]; im=Image.open(REFERENCE/src).convert('RGBA'); crop=None
      limitation='Supplied original reference; historic image resolution/background retained. No reverse/side image supplied.'
    else:
      if code in ('JER','SPW'):
        src='jerseys-poster.png' if code=='JER' else 'sportswear-poster.png'
        xboxes=[(25,308),(342,610),(638,912),(940,1208),(1238,1508)]
        yboxes=[(154,322),(402,574),(652,816)]
      else:
        src='complete-catalog.png'
        xboxes=([(31,164),(181,306),(325,449),(470,596),(615,740)] if code=='FTW' else [(799,928),(948,1072),(1094,1217),(1238,1361),(1382,1505)])
        yboxes=[(571,626),(683,736),(794,845)]
      x0,x1=xboxes[(n-1)%5]; y0,y1=yboxes[(n-1)//5]; crop=[x0,y0,x1,y1]
      im=Image.open(REFERENCE/src).convert('RGBA').crop(tuple(crop))
      limitation='Temporary poster extraction. Limited native resolution; product lower portion may be absent in source. No invented sides/back. Replace with full high-resolution individual artwork.'
    canvas=Image.new('RGBA',(800,800),'#f1f2f1' if original else '#101211')
    fitted=ImageOps.contain(im,(736,736),Image.Resampling.LANCZOS)
    canvas.alpha_composite(fitted,((800-fitted.width)//2,(800-fitted.height)//2))
    filename=f'images/{sku}.webp'
    canvas.convert('RGB').save(ROOT/'Database/Phase2B'/filename,'WEBP',quality=92,method=6)
    catalog.append(dict(Sku=sku,Code=code,Name=en,ArabicName=ar,Price=int(price),Category=category,ArabicCategory=category_ar,CollectionKey=ck,Collection=ce,ArabicCollection=ca,Color=color,ArabicColor=car,Sizes=sizes,ShortDescription=short_en,ArabicShortDescription=short_ar,FullDescription=full_en,ArabicFullDescription=full_ar,Story=story_en,ArabicStory=story_ar,Image=filename,ImageSource=src,Crop=crop,ImageLimitation=limitation,Original=original,Featured=n<=3,IsNew=n<=2,Gold=n in {'JER':[2,11,15],'SPW':[1,5,8,12,13],'FTW':[4,9],'ACC':[3,10,15]}[code],Retro=code=='JER' and n in [4,5,6,7],Slug=sku.lower()+'-'+re.sub('[^a-z0-9]+','-',en.lower()).strip('-')))
assert all(sum(p['CollectionKey']==c[0] for p in catalog)==15 for c in collections)
(ROOT/'Database/Phase2B/catalog.json').write_text(json.dumps(catalog,ensure_ascii=False,indent=2),encoding='utf-8')
(ROOT/'Database/Phase2B/image-map.json').write_text(json.dumps([{k:p[k] for k in ('Sku','Image','ImageSource','Crop','ImageLimitation')} for p in catalog],ensure_ascii=False,indent=2),encoding='utf-8')
thumb=Image.new('RGB',(1200,1440),'white'); d=ImageDraw.Draw(thumb)
for i,p in enumerate(catalog):
 x=i%10*120; y=i//10*240
 thumb.paste(Image.open(ROOT/'Database/Phase2B'/p['Image']).resize((118,200)),(x,y))
 d.text((x+4,y+207),p['Sku'],fill='black')
thumb.save(ROOT/'Verification/Phase2B/image-contact.png')
print(f'Prepared {len(catalog)} catalog records and locally optimized individual images.')
