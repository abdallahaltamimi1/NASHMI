// Loaded only from a verified receipt. Export the artwork alone, never the page or its URL.
export async function mount(root, displayName, chapter, loadPortrait) {
    const anchor = document.querySelector('.order-completed-page .order-completed, .order-details-page .order-overview');
    if (!anchor || document.querySelector('.nashmi-collectible')) return;
    const ar = root.lang === 'ar';
    const label = (en, arabic) => ar ? arabic : en;
    const fan = label('Nashmi Fan', 'مشجّع نشمي');
    const collections = {
        history: { title: label('History', 'التاريخ'), year: '2026', band: '#077251', base: '#072c23', glint: '#f4d292' },
        glory: { title: label('Glory', 'المجد'), year: '2027', band: '#ab7626', base: '#271e12', glint: '#ffdc83' },
        future: { title: label('Future', 'المستقبل'), year: '2030', band: '#087b96', base: '#052639', glint: '#9ceaff' },
        forever: { title: label('Forever', 'للأبد'), year: '', band: '#55656b', base: '#101b20', glint: '#e1edf0' }
    };
    const collection = collections[chapter];
    const accent = collection || collections.history;
    const edition = collection && [collection.title, collection.year].filter(Boolean).join(' ');
    let activePose = 'ball';
    let portrait = await loadPortrait(activePose);
    const portraits = new Map([[activePose, portrait]]);
    const load = async src => {
        const image = new Image();
        image.src = src;
        await image.decode();
        return image;
    };
    const [brand, stadium] = await Promise.all([load(root.dataset.brand), load(root.dataset.stadium)]);
    const section = document.createElement('section');
    section.className = 'nashmi-collectible';
    section.setAttribute('aria-labelledby', 'nashmi-card-title');
    function add(parent, tag, text) {
        const el = document.createElement(tag);
        if (text) el.textContent = text;
        parent.append(el);
        return el;
    }
    const canvas = add(section, 'canvas');
    canvas.width = 900;
    canvas.height = 1200;
    canvas.setAttribute('role', 'img');
    const ctx = canvas.getContext('2d');
    const controls = add(section, 'div');
    add(controls, 'h2', label('My Nashmi Card', 'بطاقتي النشمية')).id = 'nashmi-card-title';
    add(controls, 'p', label('Your match-day look. Only the name and artwork shown here will be shared.',
        'إطلالتك يوم المباراة. ستشارك فقط الاسم والتصميم الظاهرين على البطاقة.'));
    const actions = add(controls, 'div');
    actions.className = 'nashmi-collectible__actions';
    const field = add(actions, 'label', label('Name on card', 'الاسم على البطاقة'));
    const input = add(field, 'input');
    input.type = 'text';
    input.dir = 'auto';
    input.autocomplete = 'off';
    input.maxLength = 24;
    input.value = displayName || '';
    input.placeholder = fan;
    const options = add(actions, 'div');
    options.className = 'nashmi-collectible__options';
    const jersey = add(add(options, 'label', label('Jersey no.', 'رقم القميص')), 'input');
    jersey.type = 'text';
    jersey.inputMode = 'numeric';
    jersey.autocomplete = 'off';
    jersey.placeholder = '1–99';
    jersey.value = '10';
    const pose = add(add(options, 'label', label('Mascot pose', 'وضعية نشمي')), 'select');
    for (const [value, title] of [
        ['ball', label('Holding the ball', 'حمل الكرة')],
        ['flag', label('Waving the Jordanian flag', 'التلويح بعلم الأردن')],
        ['goal', label('Celebrating a goal', 'الاحتفال بهدف')]
    ]) add(pose, 'option', title).value = value;
    if (edition) add(actions, 'p', label('Collection · ', 'المجموعة · ') + edition);
    const download = add(actions, 'button', label('Download PNG', 'تحميل الصورة'));
    const share = add(actions, 'button', label('Share card', 'مشاركة البطاقة'));
    download.type = share.type = 'button';
    download.className = 'button-1';
    share.className = 'button-2';
    const notice = add(controls, 'p');
    notice.setAttribute('role', 'status');

    function polygon(points, color) {
        ctx.beginPath();
        points.forEach(([x, y]) => ctx.lineTo(x, y));
        ctx.closePath();
        ctx.fillStyle = color;
        ctx.fill();
    }
    function star(x, y, size, color = accent.glint) {
        polygon(Array.from({ length: 14 }, (_, i) => {
            const angle = i * Math.PI / 7, r = size * (i % 2 ? .48 : 1);
            return [x + Math.sin(angle) * r, y - Math.cos(angle) * r];
        }), color);
    }
    function drawFlag() {
        // Anchor the pole behind the raised fist. The hoist is on the right.
        ctx.save();
        ctx.translate(244, 218);
        ctx.rotate(-.21);
        ctx.fillStyle = '#ffd995';
        ctx.fillRect(-4, -7, 8, 221);
        const edge = (u, v) => ctx.lineTo(-202 * u, 101 * v + 11 * Math.sin(6 * u) + 5 * u);
        ['#101116', '#fff', '#007a3d'].forEach((color, i) => {
            ctx.beginPath();
            for (let j = 0; j <= 30; j++) edge(j / 30, i / 3);
            for (let j = 30; j >= 0; j--) edge(j / 30, (i + 1) / 3 + .01);
            ctx.fillStyle = color;
            ctx.fill();
        });
        polygon([[0, 0], [-101, 55], [0, 102]], '#ce1126');
        star(-34, 54, 13, '#fff');
        ctx.restore();
    }
    function type(text, x, y, size, color, width, align = 'center') {
        const arabic = /\p{Script=Arabic}/u.test(text);
        ctx.direction = arabic ? 'rtl' : 'ltr';
        ctx.textAlign = align;
        ctx.font = arabic ? 'bold ' + size + 'px "Segoe UI", Tahoma, sans-serif'
            : 'italic 800 ' + size + 'px Bahnschrift, "Arial Narrow", sans-serif';
        ctx.fillStyle = color;
        ctx.fillText(text, x, y, width);
    }
    function redraw() {
        const name = input.value.trim().normalize('NFC');
        const digits = jersey.value.trim().replace(/[٠-٩۰-۹]/g, d => d.charCodeAt(0) & 15);
        const validNumber = /^[1-9][0-9]?$/.test(digits);
        const valid = /^[\p{L}\p{M} ’'-]*$/u.test(name) && (!name || /\p{L}/u.test(name));
        const shown = valid && name ? name : fan;
        notice.textContent = valid ? '' : label('Use a first name or nickname with letters only.', 'استخدم اسماً أو لقباً بالحروف فقط.');
        input.setAttribute('aria-invalid', String(!valid));
        jersey.setAttribute('aria-invalid', String(!validNumber));
        const loading = activePose !== pose.value;
        if (valid && !validNumber) notice.textContent = label('Choose a jersey number from 1 to 99.', 'اختر رقم قميص من 1 إلى 99.');
        if (loading) notice.textContent = label('Loading pose…', 'جارٍ تحميل الوضعية…');
        download.disabled = share.disabled = !valid || !validNumber || loading;
        canvas.setAttribute('aria-label', [fan, shown, validNumber && digits, edition,
            pose.querySelector('[value="' + activePose + '"]').textContent].filter(Boolean).join(' · '));
        ctx.clearRect(0, 0, 900, 1200);
        ctx.save();
        const foil = ctx.createLinearGradient(0, 0, 900, 1100);
        ['#967039', '#fff1bd', '#c8984c', '#ffeac0', '#a27632'].forEach((c, i) => foil.addColorStop(i / 4, c));
        polygon([[0,88],[88,0],[812,0],[900,88],[900,1090],[450,1200],[0,1090]], foil);
        polygon([[14,94],[94,14],[806,14],[886,94],[886,1078],[450,1184],[14,1078]], '#051c18');
        ctx.clip();
        ctx.drawImage(stadium, -590, 100, 2000, 775);
        const shade = ctx.createLinearGradient(0, 120, 0, 885);
        shade.addColorStop(0, '#051c18');
        shade.addColorStop(.48, accent.band + '77');
        shade.addColorStop(1, '#041813ed');
        ctx.fillStyle = shade;
        ctx.fillRect(0, 100, 900, 790);
        polygon([[14,92],[245,14],[132,830],[14,942]], accent.band + 'bd');
        polygon([[886,76],[832,14],[728,785],[886,754]], accent.band + 'be');
        polygon([[14,859],[886,760],[886,791],[14,890]], foil);
        polygon([[14,875],[886,776],[886,1200],[14,1200]], accent.base);
        polygon([[250,12],[650,12],[607,168],[293,168]], '#f7f6ec');
        ctx.drawImage(brand, 326, 38, 248, 102);
        star(107, 139, 49);
        type('JOR', 792, 157, 48, accent.glint, 132);
        if (validNumber) type(digits, 782, 285, 132, '#fffaf0', 172);
        if (activePose === 'flag') drawFlag();
        if (activePose === 'goal') {
            for (let i = 0; i < 18; i++) {
                ctx.save();
                ctx.translate(i % 2 ? 66 + i * 11 : 840 - i * 10, 328 + (i * 133) % 387);
                ctx.rotate(i * 2.4);
                ctx.fillStyle = i % 3 ? foil : accent.glint;
                ctx.fillRect(-4, -11, 8, 22);
                ctx.restore();
            }
        }
        ctx.save();
        ctx.fillStyle = '#0008';
        ctx.beginPath();
        ctx.ellipse(450, 838, 208, 32, 0, 0, 2 * Math.PI);
        ctx.fill();
        ctx.translate(450, 191);
        ctx.scale(4.08, 4.08);
        portrait(ctx);
        ctx.restore();
        if (validNumber) {
            ctx.save();
            ctx.shadowColor = '#000';
            ctx.shadowBlur = 4;
            ctx.shadowOffsetY = 2;
            type(digits, 450, 524, 38, '#fff', 46);
            ctx.restore();
        }
        type(shown, 450, 953, 92, '#fffaf0', 769);
        const caption = [fan, edition].filter(Boolean).join('   ·   ');
        type(ar ? caption : caption.toUpperCase(), 450, 1035, 46, accent.glint, 718);
        star(450, 1111, 29);
        ctx.restore();
    }
    input.addEventListener('input', redraw);
    jersey.addEventListener('input', redraw);
    pose.addEventListener('change', async () => {
        const next = pose.value;
        redraw();
        try {
            if (!portraits.has(next)) portraits.set(next, await loadPortrait(next));
            if (pose.value !== next) return;
            activePose = next;
            portrait = portraits.get(next);
            redraw();
        } catch {
            if (pose.value !== next) return;
            pose.value = activePose;
            redraw();
            notice.textContent = label('Pose unavailable. Try again.', 'تعذّر تحميل الوضعية. حاول مجدداً.');
        }
    });
    redraw();
    anchor.after(section);

    async function exportCard(send) {
        if (download.disabled) return;
        const file = await new Promise(resolve => canvas.toBlob(resolve, 'image/png'));
        if (!file) throw new Error('PNG unavailable');
        if (send) {
            const files = [new File([file], 'Nashmi-Fan.png', { type: 'image/png' })];
            if (navigator.share && navigator.canShare?.({ files })) {
                await navigator.share({ files });
                return;
            }
            if (navigator.clipboard?.write && window.ClipboardItem) {
                await navigator.clipboard.write([new ClipboardItem({ 'image/png': file })]);
                notice.textContent = label('Card copied. Paste it into your message.', 'تم نسخ البطاقة. الصقها في رسالتك.');
                return;
            }
            notice.textContent = label('Share the downloaded image from your device.', 'شارك الصورة المحمّلة من جهازك.');
        }
        const link = document.createElement('a');
        link.href = URL.createObjectURL(file);
        link.download = 'Nashmi-Fan.png';
        link.click();
        setTimeout(() => URL.revokeObjectURL(link.href), 30000);
    }
    for (const button of [download, share]) {
        button.addEventListener('click', async () => {
            notice.textContent = '';
            try { await exportCard(button === share); }
            catch (error) {
                if (error.name !== 'AbortError')
                    notice.textContent = label('Could not export here. Try Download PNG.', 'تعذّر التصدير هنا. جرّب تحميل الصورة.');
            }
        });
    }
}
