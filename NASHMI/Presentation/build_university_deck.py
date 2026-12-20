from pathlib import Path
from io import BytesIO
from PIL import Image
from pptx import Presentation
from pptx.util import Inches, Pt
from pptx.dml.color import RGBColor
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR
from pptx.enum.shapes import MSO_SHAPE

ROOT = Path(r'C:\Projects\NASHMI')
OUT = ROOT / 'Presentation' / 'NASHMI-University-Project.pptx'
WHITE = RGBColor(255,255,255); BLACK = RGBColor(10,15,13)
GREEN = RGBColor(0,122,61); RED = RGBColor(206,17,38)
GOLD = RGBColor(212,175,55); CREAM = RGBColor(247,246,241)
MUTED = RGBColor(86,99,91)
prs = Presentation(); prs.slide_width=Inches(13.333); prs.slide_height=Inches(7.5)
blank = prs.slide_layouts[6]

def rect(s,x,y,w,h,fill,line=None,radius=False):
    sh=s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE if radius else MSO_SHAPE.RECTANGLE, Inches(x),Inches(y),Inches(w),Inches(h))
    sh.fill.solid(); sh.fill.fore_color.rgb=fill
    sh.line.fill.background() if line is None else None
    if line: sh.line.color.rgb=line
    return sh

def txt(s,text,x,y,w,h,size=14,color=BLACK,bold=False,align=None,font='Arial',margin=0):
    sh=s.shapes.add_textbox(Inches(x),Inches(y),Inches(w),Inches(h)); tf=sh.text_frame
    tf.clear(); tf.word_wrap=True; tf.margin_left=tf.margin_right=Inches(margin); tf.margin_top=tf.margin_bottom=0
    for i,line in enumerate(text.split('\n')):
        p=tf.paragraphs[0] if i==0 else tf.add_paragraph(); p.text=line
        p.font.name=font; p.font.size=Pt(size); p.font.bold=bold; p.font.color.rgb=color
        p.space_before=Pt(0); p.space_after=Pt(0)
        if align: p.alignment=align
    return sh

def picture(s,path,x,y,w,h=None):
    p=Path(path)
    if p.suffix.lower()=='.webp':
        b=BytesIO(); Image.open(p).save(b,format='PNG'); b.seek(0); source=b
    else: source=str(p)
    return s.shapes.add_picture(source, Inches(x),Inches(y),width=Inches(w),height=Inches(h) if h else None)

def footer(s,n,source):
    rect(s,0,7.17,13.333,.33,BLACK)
    txt(s,'NASHMI  /  UNIVERSITY PROJECT',.42,7.25,4,.15,8,WHITE,True)
    txt(s,source,4.2,7.25,8.1,.16,7,RGBColor(198,210,202))
    txt(s,f'{n:02}',12.55,7.23,.35,.17,8,GOLD,True,PP_ALIGN.RIGHT)

# 1 — an editorial opening with a real storefront photograph and actual approved wordmark.
s=prs.slides.add_slide(blank); rect(s,0,0,13.333,7.5,CREAM)
rect(s,0,0,5.25,7.17,BLACK)
picture(s,ROOT/'Source/src/Presentation/Nop.Web/Themes/NASHMI/Content/images/campaign/wordmark.webp',.53,.44,2.25)
rect(s,.56,1.42,.54,.07,RED)
txt(s,'FOOTBALL\nBELONGS HERE.',.55,1.65,4.3,1.3,30,WHITE,True)
txt(s,'A bilingual Jordanian football fanwear store built around identity, memory and ambition.',.58,3.18,3.98,.95,17,WHITE)
txt(s,'THE PROBLEM',.58,4.45,3.7,.22,11,GOLD,True)
txt(s,'Fans need one place to discover merchandise by fit, price and story.',.58,4.75,3.98,.65,15,WHITE)
txt(s,'THE SOLUTION',.58,5.6,3.7,.22,11,GOLD,True)
txt(s,'A curated, searchable storefront with bilingual guidance and native checkout.',.58,5.89,3.98,.64,15,WHITE)
hero=ROOT/'Verification/NightStadium/en-hero.png'
picture(s,hero,5.25,0,8.083,4.35)
rect(s,5.25,4.35,8.083,2.82,CREAM)
txt(s,'FOUR STORIES. ONE IDENTITY.',5.65,4.67,7.2,.4,22,BLACK,True)
txt(s,'2026 History     2027 Glory     2030 Future     Forever Identity',5.65,5.21,7.1,.37,14,GREEN,True)
txt(s,'For Jordanian fans, gift buyers and the diaspora — an independent brand connecting product discovery to the football journey.',5.65,5.78,7.0,.88,15,BLACK)
footer(s,1,'Source: NASHMI Project Brief; approved storefront and logo assets')

# 2 — native editable nine-cell business model canvas.
s=prs.slides.add_slide(blank); rect(s,0,0,13.333,7.5,CREAM)
txt(s,'BUSINESS MODEL CANVAS',.45,.32,8,.45,28,BLACK,True)
txt(s,'Current platform capabilities are separated from proposed operating partners.',.48,.86,11,.3,12,MUTED)
cells=[
 ('KEY PARTNERS','Proposed: merchandise suppliers, fulfilment and delivery partners.\nExisting integrations: PayPal Sandbox; nopCommerce.'),
 ('KEY ACTIVITIES','Curate products and stories\nManage catalog and orders\nSupport customers'),
 ('KEY RESOURCES','NASHMI identity and content\n60-product catalog\nStorefront and AI plugin'),
 ('VALUE PROPOSITIONS','Jordanian football fanwear with four story collections; bilingual shopping and fit-aware discovery.'),
 ('CUSTOMER RELATIONSHIPS','Self-service accounts\nAI shopping guidance\nOrder history and support'),
 ('CHANNELS','Bilingual web storefront\nSearch and collection pages\nProposed: social campaigns'),
 ('CUSTOMER SEGMENTS','Jordanian football fans\nGift buyers\nJordanian diaspora'),
 ('COST STRUCTURE','Proposed: product sourcing, inventory, fulfilment, hosting, support and content production.'),
 ('REVENUE STREAMS','Physical merchandise sales through the storefront; no subscription or marketplace fees assumed.')]
positions=[(.45,1.42,2.3,3.05),(2.84,1.42,2.3,1.47),(2.84,3.0,2.3,1.47),(5.23,1.42,2.86,3.05),(8.18,1.42,2.3,1.47),(8.18,3.0,2.3,1.47),(10.57,1.42,2.3,3.05),(.45,4.58,6.18,2.14),(6.72,4.58,6.15,2.14)]
for idx,((head,body),(x,y,w,h)) in enumerate(zip(cells,positions)):
    fill=BLACK if idx==3 else WHITE
    rect(s,x,y,w,h,fill,RGBColor(216,222,214),True)
    rect(s,x+.17,y+.18,.34,.05,GOLD if idx==3 else (RED if idx==0 else GREEN))
    txt(s,head,x+.17,y+.35,w-.34,.35,11,GOLD if idx==3 else GREEN,True)
    txt(s,body,x+.17,y+.76,w-.34,h-.82,11.5,WHITE if idx==3 else BLACK)
footer(s,2,'Source: NASHMI Project Brief; integrations verified in project reports')

# 3 — product evidence, experience, and technology without invented traction.
s=prs.slides.add_slide(blank); rect(s,0,0,13.333,7.5,BLACK)
txt(s,'THE PLATFORM, IN PLAY',.48,.28,9,.5,29,WHITE,True)
txt(s,'A real catalog. Native commerce. Bilingual assistance.',.49,.9,10,.35,15,GOLD)
for x,n,label in [(.49,'60','PRODUCTS'),(2.55,'315','VARIANTS'),(4.72,'4','CATEGORIES'),(6.69,'4','STORY COLLECTIONS')]:
    txt(s,n,x,1.42,1.7,.65,32,WHITE,True)
    txt(s,label,x,2.09,1.95,.23,9,RGBColor(171,193,179),True)
picture(s,ROOT/'Verification/Phase5C/assistant-desktop-en.jpg',.49,2.68,6.33,3.25)
rect(s,7.12,2.65,5.7,3.42,RGBColor(22,40,31),GREEN,True)
txt(s,'SHOPPING JOURNEY',7.48,2.97,4.7,.32,13,GOLD,True)
txt(s,'Search + filtering\nCart + checkout\nAI catalog guidance\nPayPal Sandbox testing\nArabic RTL + English LTR',7.48,3.4,4.9,2.25,18,WHITE)
txt(s,'STACK  /  nopCommerce 5.00.2 · ASP.NET Core / C# · Razor · JavaScript · SQL Server',.5,6.39,12.2,.36,12,WHITE,True)
footer(s,3,'Source: Phase 2B, Phase 5C and PayPal Sandbox reports; storefront screenshot')

prs.save(OUT)
print(OUT)
