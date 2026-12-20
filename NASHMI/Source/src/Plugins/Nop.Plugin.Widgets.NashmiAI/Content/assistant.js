(() => {
    'use strict';
    const root = document.querySelector('[data-nashmi-assistant]');
    if (!root) return;

    const find = key => root.querySelector(`[data-${key}]`);
    const launch = find('launch');
    const panel = root.querySelector('#nashmi-assistant-panel');
    const form = find('form');
    const input = form.elements.query;
    const token = form.elements.__RequestVerificationToken.value;
    const messages = find('messages');
    const status = find('status');
    const scroll = find('scroll');
    let language = root.lang;
    let searching = false;
    let adding = false;

    const copy = {
        en: {
            title: 'NASHMI AI', subtitle: 'Shopping assistant', welcome: 'What are you looking for?',
            instructions: 'Tell me what you’re looking for. I’ll check prices and sizes in the store.',
            'input-label': 'Ask NASHMI AI', placeholder: 'Try red jerseys in XXL', send: 'Send message', close: 'Close assistant',
            prompts: ['Red jerseys in XXL under 50 JOD', 'Show me black hoodies', 'Can I use JORDAN5?'],
            loading: 'Checking the catalog…', error: 'I couldn’t reach the store. Try again in a moment.',
            retry: 'Try again', limit: 'Please wait a minute before trying again.',
            results: 'Here’s what I found.', empty: 'No products matched. Try a different size, color, or budget.',
            fallback: 'Showing catalog matches while AI ranking is unavailable.',
            choose: 'Choose size', add: 'Add to cart', adding: 'Adding…', added: 'Added to your cart.',
            from: 'From', available: 'In stock', backorder: 'Available to backorder', unavailable: 'Out of stock',
            sizesAvailable: 'Select a size to check stock', failedCart: 'The store couldn’t add this item. Check the product page.',
            maybeAdded: 'Check your cart before trying again.', viewCart: 'View cart', offers: 'See current offers'
        },
        ar: {
            title: 'رفيق النشمي', subtitle: 'مساعدك للتسوّق', welcome: 'شو بتدوّر عليه؟',
            instructions: 'احكيلي شو بدك، وبساعدك تلاقي المقاس والسعر المناسبين.',
            'input-label': 'اسأل رفيق النشمي', placeholder: 'مثلاً قميص أحمر مقاس XXL', send: 'إرسال', close: 'إغلاق المساعد',
            prompts: ['بدي قميص أحمر XXL تحت ٥٠ دينار', 'ورجيني هوديات سودا', 'بقدر أستخدم كود JORDAN5؟'],
            loading: 'عم بتأكد من المنتجات والمقاسات…', error: 'تعذّر الوصول للمتجر. جرّب مرة ثانية بعد شوي.',
            retry: 'حاول مرة ثانية', limit: 'استنى دقيقة وجرّب مرة ثانية.',
            results: 'هي المنتجات اللي لقيتها.', empty: 'ما لقيت منتجات مطابقة. جرّب تغيّر المقاس أو اللون أو الميزانية.',
            fallback: 'هاي نتائج المتجر حالياً لأن ترتيب الذكاء الاصطناعي مش متاح.',
            choose: 'اختار المقاس', add: 'أضف للسلة', adding: 'جارٍ الإضافة…', added: 'انضاف المنتج لسلتك.',
            from: 'من', available: 'متوفر', backorder: 'متاح للطلب المسبق', unavailable: 'غير متوفر',
            sizesAvailable: 'اختار المقاس لتشوف التوفر', failedCart: 'ما قدرنا نضيف المنتج. راجع صفحة المنتج.',
            maybeAdded: 'تأكد من سلتك قبل ما تعيد المحاولة.', viewCart: 'عرض السلة', offers: 'شوف العروض الحالية'
        }
    };

    function node(tag, style, text) {
        const item = document.createElement(tag);
        if (style) item.className = `nashmi-assistant__${style}`;
        if (text) item.textContent = text;
        return item;
    }

    function safeUrl(value) {
        if (!value) return '';
        try {
            const url = new URL(value, location.origin);
            return url.origin === location.origin && /^(https?):$/.test(url.protocol) ? url.href : '';
        } catch {
            return '';
        }
    }

    function link(url, label, style = 'link') {
        const anchor = node('a', style, label);
        anchor.href = safeUrl(url);
        return anchor;
    }

    function useLanguage(next) {
        language = next;
        panel.lang = next;
        panel.dir = next === 'ar' ? 'rtl' : 'ltr';
        launch.lang = next;
        const labels = copy[next];
        for (const key of ['title', 'subtitle', 'welcome', 'instructions', 'input-label'])
            find(key).textContent = labels[key];
        find('launch-label').textContent = labels.title;
        launch.setAttribute('aria-label', labels.title);
        find('send').setAttribute('aria-label', labels.send);
        find('close').setAttribute('aria-label', labels.close);
        input.placeholder = labels.placeholder;
        find('prompts').replaceChildren(...labels.prompts.map(prompt => {
            const button = node('button', 'prompt', prompt);
            button.type = 'button';
            button.addEventListener('click', () => ask(prompt));
            return button;
        }));
    }

    function languageFor(text) {
        if (/\p{Script=Arabic}/u.test(text)) return 'ar';
        return /[a-z]/i.test(text) && !/^(?:[sml]|[23]?xl|xxl|xs|xxxl)$/i.test(text) ? 'en' : language;
    }

    function setOpen(open, focus = true) {
        panel.hidden = !open;
        launch.setAttribute('aria-expanded', String(open));
        player?.panelChanged();
        if (focus) {
            if (open && matchMedia('(max-width: 36rem)').matches) find('close').focus();
            else (open ? input : launch).focus();
        }
    }

    function messageTurn(query, locale) {
        const turn = node('section', 'turn');
        turn.lang = locale;
        turn.dir = locale === 'ar' ? 'rtl' : 'ltr';
        turn.append(node('p', 'bubble', query));
        messages.append(turn);
        return turn;
    }

    async function ask(query, repeat = false) {
        const text = query.trim();
        if (searching || !text) return;
        const locale = languageFor(text);
        const labels = copy[locale];
        const url = safeUrl(root.dataset.queryUrl);
        useLanguage(locale);
        find('intro').hidden = true;
        if (messages.children.length >= 8) messages.firstElementChild.remove();
        const turn = messageTurn(text, locale);
        input.value = '';
        searching = true;
        player?.thinkingChanged();
        find('send').disabled = true;
        status.textContent = labels.loading;
        status.dataset.loading = '';
        scroll.scrollTop = scroll.scrollHeight;
        try {
            const response = await fetch(url, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', RequestVerificationToken: token },
                credentials: 'same-origin',
                signal: AbortSignal.timeout(12000),
                body: JSON.stringify({ query: text, language: locale, useAi: !repeat, storefront: true })
            });
            if (response.status === 429) {
                turn.append(node('p', 'reply', labels.limit));
                return;
            }
            if (!response.ok) throw new Error('Assistant unavailable');
            showResponse(turn, await response.json(), labels, locale);
        } catch {
            turn.append(node('p', 'reply', labels.error));
            const retry = node('button', 'prompt', labels.retry);
            retry.type = 'button';
            retry.addEventListener('click', () => ask(text, true));
            turn.append(retry);
        } finally {
            searching = false;
            player?.thinkingChanged();
            find('send').disabled = false;
            delete status.dataset.loading;
            status.textContent = '';
            const offset = turn.getBoundingClientRect().top - scroll.getBoundingClientRect().top;
            if (offset > 0) scroll.scrollTop += offset;
        }
    }

    function showResponse(turn, result, labels, locale) {
        const products = result.products.filter(product => safeUrl(product.url) && product.variants.length);
        if (products.length) {
            turn.append(node('p', 'reply', labels.results));
            if (!['ranked', 'not_requested'].includes(result.providerStatus))
                turn.append(node('p', 'fallback', labels.fallback));
            const cards = node('div', 'cards');
            cards.append(...products.map(product => productCard(product, labels, locale)));
            turn.append(cards);
        } else if (result.message) {
            turn.append(node('p', 'reply', labels.empty));
        }
        if (result.voucher) {
            const voucher = node('div', 'voucher');
            const code = node('strong', '', result.voucher.code);
            code.dir = 'ltr';
            voucher.append(code, node('p', '', result.voucher.message));
            turn.append(voucher);
        }
        if (!products.length && safeUrl(root.dataset.offersUrl))
            turn.append(link(root.dataset.offersUrl, labels.offers));
        status.textContent = '';
    }

    function productCard(product, labels, locale) {
        const card = node('article', 'card');
        const photo = link(product.url, '', 'image');
        photo.setAttribute('aria-label', product.name);
        const source = safeUrl(product.imageUrl);
        if (source) {
            const img = node('img');
            img.src = source;
            img.alt = '';
            img.loading = 'lazy';
            img.decoding = 'async';
            photo.append(img);
        }

        const body = node('div');
        const price = node('strong', 'price');
        const stock = node('p', 'stock');
        const actions = node('div', 'actions');
        const feedback = node('p', 'cart-feedback');
        feedback.setAttribute('role', 'status');
        const add = node('button', 'add', labels.add);
        add.type = 'button';
        const variants = product.variants;
        const variantHasSize = variants.some(variant => variant.size);
        const canAdd = variant => ['available', 'backorder'].includes(variant.availability);
        const selection = node('div', 'sizes');
        let selectedIndex = -1;
        const sizeButtons = [];
        if (variantHasSize) {
            selection.setAttribute('role', 'group');
            selection.setAttribute('aria-label', `${labels.choose} · ${product.name}`);
            for (const [index, variant] of variants.entries()) {
                const option = node('button', '', variant.sizeLabel || variant.size);
                option.className = 'nashmi-size-option';
                option.type = 'button';
                option.setAttribute('aria-pressed', 'false');
                option.title = labels[variant.availability];
                option.disabled = !canAdd(variant);
                option.addEventListener('click', () => {
                    selectedIndex = index;
                    refresh();
                });
                sizeButtons.push(option);
                selection.append(option);
            }
            actions.append(selection);
        }
        if (safeUrl(product.cartUrl)) actions.append(add);
        body.append(link(product.url, product.name, 'name'), price, stock, actions, feedback);
        card.append(photo, body);
        const selected = () => variantHasSize ? variants[selectedIndex] : variants[0];
        const formatter = new Intl.NumberFormat(locale === 'ar' ? 'ar-JO' : 'en-JO', {
            style: 'currency', currency: 'JOD', currencyDisplay: 'code'
        });

        function refresh() {
            const chosen = selected();
            const available = variants.filter(canAdd);
            const quote = chosen || (available.length ? available : variants)
                .reduce((best, variant) => variant.priceJod < best.priceJod ? variant : best);
            price.textContent = (!chosen && variants.some(variant => variant.priceJod !== quote.priceJod)
                ? labels.from + ' ' : '') + formatter.format(quote.priceJod);
            if ((chosen || variants.length === 1) && quote.unitDiscountJod > 0)
                price.append(node('del', '', formatter.format(quote.priceJod + quote.unitDiscountJod)));
            stock.textContent = chosen ? labels[chosen.availability] : variants.length === 1 && quote.size
                ? `${labels[quote.availability]} · ${quote.sizeLabel || quote.size}`
                : available.length ? labels.sizesAvailable : labels.unavailable;
            sizeButtons.forEach((button, index) => {
                button.setAttribute('aria-pressed', String(selectedIndex === index));
                button.disabled = adding || !canAdd(variants[index]);
            });
            add.disabled = !chosen || !canAdd(chosen);
        }

        add.addEventListener('click', async () => {
            const variant = selected();
            if (adding || !variant || !canAdd(variant)) return;
            adding = true;
            sizeButtons.forEach(button => { button.disabled = true; });
            add.disabled = true;
            add.textContent = labels.adding;
            const data = new URLSearchParams({
                __RequestVerificationToken: token, [`addtocart_${product.id}.EnteredQuantity`]: '1'
            });
            if (variant.attributeMappingId && variant.attributeValueId)
                data.set(`product_attribute_${variant.attributeMappingId}`, variant.attributeValueId);
            feedback.removeAttribute('data-error');
            try {
                const response = await fetch(safeUrl(product.cartUrl), { method: 'POST', body: data, credentials: 'same-origin',
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }, signal: AbortSignal.timeout(12000) });
                if (!response.ok) throw new Error('Cart request failed');
                const result = await response.json();
                if (result.success === true) {
                    cartAdded?.(result);
                    if (window.AjaxCart) AjaxCart.success_process({ ...result, message: null, redirect: null });
                    feedback.replaceChildren(document.createTextNode(labels.added + ' '), link(root.dataset.cartUrl, labels.viewCart));
                } else {
                    feedback.dataset.error = '';
                    feedback.textContent = Array.isArray(result.message) ? result.message.join(' ') : result.message || labels.failedCart;
                }
            } catch {
                feedback.dataset.error = '';
                feedback.replaceChildren(document.createTextNode(labels.maybeAdded + ' '), link(root.dataset.cartUrl, labels.viewCart));
            } finally {
                adding = false;
                add.textContent = labels.add;
                refresh();
            }
        });
        refresh();
        return card;
    }

    // The small canvas composites pre-rendered 3D poses. The poster remains a usable
    // launcher when motion is disabled, a resource is unavailable or the page is loading.
    // All clips meet at the same two-feet-down pose with the ball at its apex.
    // Coordinates are in the 112 × 160 model space, with x=0 at the player's centre.
    function createPlayer() {
        const canvas = launch.querySelector('canvas[data-poses]');
        const ctx = canvas?.getContext('2d');
        if (!ctx) return null;

        const poster = launch.querySelector('img');
        const poses = new Image();
        const reduced = matchMedia('(prefers-reduced-motion: reduce)');
        const canHover = matchMedia('(hover: hover) and (pointer: fine)');
        const clamp = t => Math.min(1, Math.max(0, t));
        const mix = (a, b, t) => a + (b - a) * t;
        const ease = t => clamp(t) ** 2 * (3 - 2 * clamp(t));
        const arc = t => 4 * t * (1 - t);
        const cycle = Math.PI * 2;
        const durations = { juggle: 1200, knees: 1650, orbit: 1440, dribble: 1760, balance: 1700, wave: 1820,
            goal: 2780, cart: 5200, paid: 11980, entrance: 1680, farewell: 1850, heart: 1750, discount: 1900 };
        const tricks = ['knees', 'orbit', 'dribble', 'balance', 'wave'];
        let bag = [], rounds = 2, nextGoal = 0;
        let ready = false, hovering = false, greetedAt = 0;
        let request = 0, lastPaint = 0, elapsed = 0, smile = 1;
        let move = 'juggle', age = 0, grip = 1, spin = 0, catching = null, scored = false;
        const motionKey = 'nashmi.player.motion';
        let savedMotion;
        try { savedMotion = JSON.parse(sessionStorage.getItem(motionKey)); } catch { /* Optional across navigation. */ }
        let current, queued, kit = {}, atlas = {};
        const victory = new Image();
        let finish, pendingKit, nextReaction, intro = [];

        function pickMove() {
            if (rounds-- > 0) return 'juggle';
            rounds = 1 + Math.floor(Math.random() * 3);
            if (elapsed >= nextGoal) return 'goal';
            if (!bag.length) bag = tricks.slice();
            return bag.splice(Math.floor(Math.random() * bag.length), 1)[0];
        }

        function neutral() {
            return { body: 9, x: 0, y: 87, turn: 0, ball: 1, lean: 0, tilt: 0, lift: 0, scale: 1,
                happy: 0, joy: false, flag: 0, roll: 0, behind: false };
        }

        function juggle(p, frame) {
            const t = frame % 18 / 18;
            p.body = Math.round(frame) % 36;
            p.lean = Math.cos(frame * Math.PI / 18);
            p.x = (frame % 36 < 18 ? 24 : -24) * (1 - 2 * t);
            p.y = 119 - 32 * arc(t);
            p.turn = -1.25 * p.lean;
        }

        // Each bank contains ten progressively stronger poses on the original rig.
        function pose(bank, weight, rest = 9) {
            const step = Math.round(10 * clamp(weight));
            return step ? bank + step - 1 : rest;
        }

        function footwork(p, t, knee) {
            const beat = t * 4;
            const side = Math.floor(beat) % 2 ? 1 : -1;
            const u = beat % 1;
            const contact = Math.sin(Math.PI * u) ** 2;
            const edge = Math.min(1, 2 * beat, 2 * (4 - beat));
            p.body = pose((knee ? 46 : 66) + (side > 0 ? 10 : 0), contact);
            p.x = side * (knee ? 20 : 22) * (1 - Math.abs(u * 2 - 1));
            const flight = (u + .5) % 1;
            p.y = knee ? mix(87, 91 - 20 * arc(flight), edge)
                : mix(87, 143 - 5 * arc(flight), edge * edge);
            p.turn = p.x * (knee ? .05 : .072);
            p.tilt = side * contact * .08;
        }

        function stall(p, t) {
            // Cushion the incoming ball on a raised instep and flick it back.
            if (t < .21) return juggle(p, 27 + 9 * t / .21);
            if (t > .79) return juggle(p, 9 * (t - .79) / .21);
            const u = (t - .21) / .58;
            juggle(p, 0);
            if (move === 'orbit') {
                const step = Math.round(19 * u);
                if (step > 0 && step < 19) p.body = 105 + step;
                p.x = 24 - 6 * Math.sin(Math.PI * u);
                p.y = 119 - 15 * arc(u);
                p.behind = u > .32 && u < .68;
                p.turn += Math.sin(cycle * u);
            } else {
                p.happy = Math.sin(Math.PI * u);
                p.tilt = .13 * p.happy;
                if (move === 'wave') {
                    const hand = ease(u * 5) * ease((1 - u) * 5);
                    p.body = pose(96, hand * (.86 + .14 * Math.cos(3 * cycle * u)), 0);
                }
            }
        }

        function hold(p, amount) {
            p.body = pose(36, amount);
            p.y += 12.5 * amount ** 2;
            p.happy = amount;
            if (p.body >= 43) p.ball = 0; // Fingers and ball are rendered together.
        }

        function thinking(p) {
            hold(p, 1);
            if (!spin) return;
            const t = ease(spin);
            p.body = pose(86, t, 45);
            if (p.body !== 45) p.ball = 1;
            p.x = -39 * t;
            p.y = mix(99.5, 52, t) - 11 * arc(t);
            p.roll = Math.floor(elapsed / 48) % 12;
            p.tilt = -.1 * t;
        }

        // The payment sheet contains a full-body run, takeoff, turn,
        // landing and hold. The last frame meets the regular two-arm flag pose.
        function paid(p) {
            const t = age - 220;
            if (t < 0) {
                if (!panel.hidden) hold(p, 1 - age / 220);
                p.ball *= ease(-t / 220);
                return;
            }
            if (t < 5600) {
                p.victory = t < 2750 ? Math.round(t / 50)
                    : t < 5200 ? 55 + Math.round((t - 2750) / 245)
                    : 65 + Math.round((t - 5200) / 50);
                p.scale = 1 - .24 * ease(t / 450);
                p.run = -34 * ease(t / 380) * ease((1500 - t) / 1120);
                p.ball = 0;
                return;
            }
            goal(p);
            p.flag *= ease((t - 5600) / 350);
        }

        function outfit(p, target = ctx, layers = kit, layout = atlas, stills = {}) {
            for (const slot of ['legs', 'top', 'pack', 'neck', 'shins', 'bands', 'hands', 'carry', 'shoes']) {
                if (!layers[slot] || !layout?.[slot]) continue;
                const { x, y, w, h, slots } = layout[slot];
                if (stills[slot]) {
                    target.drawImage(stills[slot], x, y, w, h);
                    continue;
                }
                const tile = slots[p.body];
                target.drawImage(layers[slot], tile % 12 * w, Math.floor(tile / 12) * h, w, h, x, y, w, h);
            }
            if (layers.ball && !p.victoryLayer && p.body >= 43 && p.body <= 45) {
                const y = 87 + 12.5 * ((p.body - 35) / 10) ** 2;
                target.drawImage(stills.ball || layers.ball, -13.8, y - 13.8, 27.6, 27.6);
            }
        }

        // The same still and fitted layers serve reduced motion and the private card.
        function portrait(target, layers, layout, stills = {}, body = 45) {
            target.drawImage(stills.player || poster, -56, 0, 112, 160);
            outfit({ body }, target, layers, layout, stills);
            if (layers.head) target.drawImage(stills.head || layers.head, -36, body === 45 ? 2 : 1, 72, 72);
            if (body !== 45 && layers.ball) target.drawImage(stills.ball || layers.ball, 22, 130, 28, 28);
        }

        function dress(layers, layout = atlas) {
            kit = layers;
            atlas = layout;
            if (reduced.matches || !ready) {
                const still = Object.keys(kit).length && poster.complete && poster.naturalWidth;
                poster.hidden = !!still;
                canvas.hidden = !still;
                if (!still) return;
                ctx.clearRect(0, 0, canvas.width, canvas.height);
                ctx.save();
                ctx.setTransform(1.5, 0, 0, 1.5, 138, 12);
                portrait(ctx, kit, atlas);
                ctx.restore();
            } else if (current) paint(current, performance.now());
        }

        async function celebrate(kind, actions = [], purchase) {
            if (reduced.matches || queued === 'paid' || move === 'paid') return;
            if (kind === 'paid') {
                victory.src = root.dataset.victory;
                try { await victory.decode(); } catch { return; }
                finish = purchase;
            }
            if (reduced.matches) return;
            if (kind === 'cart') pendingKit = actions;
            queued = kind;
            schedule();
        }

        function react(kind) {
            if (reduced.matches || !panel.hidden || catching || move === 'paid' || queued === 'paid') return;
            if (scored || queued) {
                if (kind === 'heart') nextReaction = kind;
                else if (move === 'cart' && !queued) scored = false;
                if (scored || queued) return;
            }
            move = kind;
            age = grip = 0;
            schedule();
        }

        function trick() {
            const skills = tricks.filter(skill => skill !== 'wave' && skill !== move);
            react(skills[Math.floor(Math.random() * skills.length)]);
        }

        function ballHit(event) {
            const rect = (canvas.hidden ? poster : canvas).getBoundingClientRect();
            const p = canvas.hidden || reduced.matches || !ready ? { x: 0, y: 99.5, ball: 1, scale: 1, lift: 0 } : current;
            if (!p || !p.ball || p.behind || p.victory != null || !panel.hidden) return false;
            const unit = rect.height / (canvas.hidden ? 160 : 168);
            const x = rect.right - (56 - p.x * p.scale - (p.offset || 0)) * unit;
            const y = rect.bottom - ((160 - p.y) * p.scale + p.lift) * unit;
            return Math.hypot(event.clientX - x, event.clientY - y) <= Math.max(14, 18 * unit * p.scale);
        }

        // The two celebrations share the jump, waving and recovery poses.
        function goal(p, shotAge = age) {
            const time = shotAge / (scored ? 1.4 : 1) - 180;
            if (move === 'cart' && time < 1200) p.net = time;
            if (time < 0) {
                if (!panel.hidden) hold(p, -time / 180);
                return;
            }
            if (time < 300) return juggle(p, 27 + 9 * time / 300);
            if (time < 630) {
                const kick = ease((time - 300) / 160);
                const flight = clamp((time - 355) / 245);
                const recover = ease((time - 550) / 80);
                const swing = kick * ease((550 - time) / 90);
                p.body = time < 550 ? pose(124, swing, 0) : Math.round(9 * recover);
                p.lean = 1 - recover;
                p.x = 24 - (move === 'cart' ? 96 : 110) * flight;
                p.y = 119 - 56 * flight - 12 * arc(flight);
                p.ball = move === 'cart' ? 1 - .55 * flight : (1 + .55 * flight) * ease((1 - flight) * 4);
                p.turn = -1.25 - 5 * flight;
                return;
            }

            const jump = arc(clamp((time - 760) / 510));
            const end = (durations[move] - age) / (scored ? 1.6 : 1);
            const arms = ease((time - 630) / 165) * ease((end - 300) / 185);
            const retreat = ease((time - 610) / 270) * ease((end - 260) / 240);
            p.body = jump > 0 ? pose(144, jump, 143) : pose(134, arms);
            p.scale = 1 - .24 * retreat;
            p.lift = 24 * jump;
            p.happy = arms;
            p.joy = jump > .55 || (time > 1410 && time < 1540) || (scored && time % 1950 < 230);
            p.tilt = arms * (.09 * Math.sin((time - 720) / (scored ? 185 : 105)) - .05);
            p.flag = ease((time - 1110) / (scored ? 310 : 210)) * ease((end - 470) / 150);
            // Bring the ball back from the shot side to meet the waiting hands.
            const back = clamp((490 - end) / 310);
            p.ball = ease(back * 3);
            p.x = -70 * (1 - back) ** 2;
            p.y = 142 - 55 * (1 - (1 - back) ** 2);
            p.turn = (back - 1) * 4;
            if (!panel.hidden && end <= 180) hold(p, 1 - end / 180);
        }

        function drawFlag(p) {
            const phase = age / (scored ? 205 : 98);
            const handX = -40 * p.scale, handY = 160 - 104 * p.scale - p.lift;
            const x = -40 + 7 * Math.sin(phase), y = -4 + 1.2 * Math.cos(phase);
            ctx.save();
            ctx.globalAlpha = p.flag;
            ctx.translate(handX, handY);
            ctx.scale(p.flag, p.flag);
            ctx.translate(-handX, -handY);
            ctx.lineCap = 'round';
            ctx.beginPath();
            ctx.moveTo(handX, handY + 6);
            ctx.lineTo(x, y - 1);
            ctx.strokeStyle = '#87501c';
            ctx.lineWidth = 2.6;
            ctx.stroke();
            ctx.strokeStyle = '#ffdb88';
            ctx.lineWidth = 1.35;
            ctx.stroke();

            // 2:1 Jordanian flag. Ripples travel from the red hoist to the fly.
            const ripple = u => 2.7 * u * Math.sin(7 * u - phase);
            const point = (u, v) => ctx.lineTo(x + 72 * u + (handX - x) * v * 36 / (handY - y),
                y + 36 * v + ripple(u));
            ['#101116', '#fff', '#007a3d'].forEach((color, i) => {
                ctx.fillStyle = color;
                ctx.beginPath();
                for (let j = 0; j <= 18; j++) point(j / 18, i / 3);
                for (let j = 18; j >= 0; j--) point(j / 18, (i + 1) / 3 + .014);
                ctx.fill();
            });
            ctx.fillStyle = '#ce1126';
            ctx.beginPath();
            point(0, 0); point(.5, .5); point(0, 1);
            ctx.fill();
            ctx.fillStyle = 'white';
            ctx.beginPath();
            for (let i = 0; i < 14; i++) {
                const a = i * Math.PI / 7, r = i % 2 ? 2.15 : 4.5;
                point(1 / 6 + r * Math.sin(a) / 72, .5 - r * Math.cos(a) / 36);
            }
            ctx.fill();
            ctx.restore();
        }

        function showcase(p, t, complete) {
            const open = ease(t * 5) * ease((1 - t) * 5);
            p.happy = open;
            p.tilt = .13 * open * Math.sin(cycle * t);
            p.body = pose(134, open * (.67 + .3 * Math.sin(Math.PI * t)));
            p.scale = 1 - .09 * open;
            p.offset = -10 * open + 6 * p.tilt;
            p.x = 33 * open;
            p.y += 56 * open;
            p.turn = t * cycle;
            if (complete) {
                const spring = arc(clamp((t - .32) / .38));
                p.lift = spring * 15;
                p.y += p.lift;
                p.joy = spring > .6;
                if (spring) p.body = pose(144, spring, 143);
                p.spark = open;
            }
        }

        function cartGoal(p) {
            let ms = age;
            for (const action of intro) {
                const duration = action === 'complete' ? 2200 : 1500;
                if (ms < duration) {
                    if (action === 'dribble') footwork(p, ms / duration, false);
                    else showcase(p, ms / duration, action === 'complete');
                    return;
                }
                ms -= duration;
            }
            goal(p, ms);
        }

        function reaction(p, t) {
            const peak = ease(5 * t) * ease(5 * (1 - t));
            p.happy = peak;
            if (move === 'entrance') {
                footwork(p, t, false);
                p.offset = 64 * (1 - ease(t * 1.6));
                p.lift = 7 * Math.abs(Math.sin(4 * Math.PI * t)) * (1 - t);
                p.y += p.lift;
            } else if (move === 'farewell') {
                p.body = pose(96, peak * (.8 + .2 * Math.cos(4 * cycle * t)));
                p.tilt = -.14 * peak;
                p.x = 20 * peak;
                p.y += 55 * peak;
            } else if (move === 'heart') {
                hold(p, peak);
                p.heart = peak;
                p.tilt = .09 * peak;
                p.lift = 3 * peak;
            } else {
                const hop = arc(clamp((t - .15) / .5));
                p.scale = 1 - .15 * peak;
                p.lift = 21 * hop;
                p.body = hop ? pose(144, hop, 143) : pose(134, peak);
                p.spark = peak;
                p.joy = hop > .4;
                p.ball = 1 - peak;
            }
        }

        function drawNet(time) {
            const impact = arc(clamp((time - 575) / 320));
            ctx.save();
            ctx.globalAlpha = ease(time / 220) * ease((1200 - time) / 320);
            ctx.translate(-88 - impact * 3, 43);
            ctx.fillStyle = '#073829dd';
            ctx.fillRect(0, 0, 34, 52);
            ctx.strokeStyle = '#ffffff80';
            ctx.lineWidth = .8;
            ctx.beginPath();
            for (let x = 5; x < 34; x += 6) { ctx.moveTo(x, 0); ctx.lineTo(x - 4 * impact, 52); }
            for (let y = 5; y < 52; y += 6) { ctx.moveTo(0, y); ctx.lineTo(34, y); }
            ctx.stroke();
            ctx.strokeStyle = time < 590 ? '#fff' : '#ffda80';
            ctx.lineWidth = 2.7;
            ctx.strokeRect(0, 0, 34, 52);
            if (time > 590) {
                ctx.fillStyle = '#ffdb87';
                ctx.font = 'italic 900 11px Arial';
                ctx.textAlign = 'center';
                ctx.fillText(root.lang === 'ar' ? 'هدف!' : 'GOAL!', 17, -6, 38);
            }
            ctx.restore();
        }

        function drawBall(p) {
            if (!p.ball) return;
            ctx.save();
            ctx.translate(p.x, p.y);
            ctx.rotate(p.turn);
            const r = 16 * p.ball;
            if (kit.ball) ctx.drawImage(kit.ball, -r * .9, -r * .9, 1.8 * r, 1.8 * r);
            else ctx.drawImage(poses, 1404 + p.roll % 6 * 48, 1650 + Math.floor(p.roll / 6) * 48, 48, 48, -r, -r, 2 * r, 2 * r);
            ctx.restore();
        }

        function paint(p, now) {
            current = p;
            const wink = hovering && !catching && panel.hidden ? Math.abs(now - greetedAt - 245) : Infinity;
            const blink = Math.abs(elapsed % 3900 - 3400);
            const grin = Math.max(smile, p.happy);
            let face = Math.round(grin * 6);
            if (wink < 95) face = 9 - Math.floor(wink / 32);
            else if (p.joy) face = 12;
            else if (!grin && blink < 65) face = blink < 30 ? 11 : 10;

            ctx.clearRect(0, 0, canvas.width, canvas.height);
            ctx.save();
            ctx.setTransform(1.5, 0, 0, 1.5, 138, 12);
            if (p.net != null) drawNet(p.net);
            if (p.offset) ctx.translate(p.offset, 0);
            if (p.spark) {
                ctx.save();
                ctx.globalAlpha = p.spark;
                ctx.fillStyle = '#ffd377';
                for (let i = 0; i < 12; i++) {
                    const a = cycle * i / 12 + age / 800;
                    ctx.fillRect(48 * Math.cos(a) - 2, 76 + 62 * Math.sin(a), 3, 5);
                }
                ctx.restore();
            }
            if (p.flag) drawFlag(p);
            ctx.translate(0, 160 * (1 - p.scale) - p.lift);
            ctx.scale(p.scale, p.scale);
            if (p.victory != null) {
                ctx.drawImage(victory, p.victory % 10 * 140, Math.floor(p.victory / 10) * 250,
                    140, 250, -56 + p.run, -40, 112, 200);
                if (finish) {
                    const [jump, dip, turn] = finish.poses[p.victory];
                    ctx.translate(p.run, -jump);
                    outfit({ body: p.victory, victoryLayer: true }, ctx, finish.layers, finish.atlas);
                    if (kit.head) ctx.drawImage(kit.head, -36 + 6 * turn, dip + 1, 72, 72);
                }
                ctx.restore();
                return;
            }
            if (p.behind) drawBall(p);
            ctx.drawImage(poses, p.body % 14 * 140, Math.floor(p.body / 14) * 150, 140, 150, -56, 40, 112, 120);
            ctx.save();
            outfit(p);
            const neck = p.body <= 45 ? clamp((p.body - 35) / 10) : Number(p.body >= 86 && p.body <= 95);
            ctx.translate(-3.35 * p.lean, 42 + 1.7 * p.lean ** 2 + 1.6 * neck + grin);
            ctx.rotate(.054 * p.lean - .081 * grin + p.tilt);
            ctx.drawImage(poses, face * 108, 1650, 108, 108, -36, -42, 72, 72);
            if (kit.head) ctx.drawImage(kit.head, -36, -42, 72, 72);
            ctx.restore();
            if (!p.behind) drawBall(p);
            if (p.heart) {
                ctx.translate(0, p.y - 4);
                const pulse = p.heart * (1 + .08 * Math.sin(age / 80));
                ctx.scale(pulse, pulse);
                ctx.fillStyle = '#ffcf73';
                ctx.strokeStyle = '#593918';
                ctx.lineWidth = 1.25;
                ctx.beginPath();
                ctx.moveTo(0, 18);
                ctx.bezierCurveTo(-34, -3, -14, -24, 0, -10);
                ctx.bezierCurveTo(14, -24, 34, -3, 0, 18);
                ctx.fill();
                ctx.stroke();
            }
            ctx.restore();
        }

        // Interrupt a trick without waiting for the full routine to finish.
        function collect(p, now) {
            const { from, start } = catching;
            const t = clamp((now - start) / 170);
            if (t < 1) {
                const weight = 1 - ease(t);
                if (from.body < 36) {
                    const centre = from.body < 18 ? 9 : 27;
                    p.body = Math.round(mix(centre, from.body, weight));
                } else if (from.body >= 134) {
                    // Lower the legs before the arms during a jump.
                    p.body = 133 + Math.round((from.body - 133) * weight);
                    if (p.body === 133) p.body = 9;
                } else if (from.body >= 96) {
                    // Complete the nearest half of a foot circle, then plant the boot.
                    const ready = ease(t / .55);
                    const bank = from.body < 106 ? 96 : from.body < 124 ? 106 : 124;
                    const edge = bank === 106 && from.body >= 115 ? 124 : bank - 1;
                    p.body = Math.round(mix(from.body, edge, ready));
                    if (p.body === edge) p.body = Math.round(9 * ease((t - .55) / .45));
                } else {
                    const bank = 36 + Math.floor((from.body - 36) / 10) * 10;
                    p.body = pose(bank, weight * (from.body - bank + 1) / 10);
                }
                for (const key of ['x', 'turn', 'lean', 'tilt', 'flag', 'lift', 'scale'])
                    p[key] = mix(p[key], from[key], weight);
                p.y = mix(87, from.ball ? from.y : 132, weight) - 10 * arc(t);
                p.ball = p.body >= 43 && p.body <= 45 ? 0 : mix(1, from.ball, weight);
            } else {
                hold(p, clamp((now - start - 170) / 200));
            }
        }

        function schedule() {
            if (!request && ready && !reduced.matches && !document.hidden &&
                (panel.hidden || searching || spin || scored || queued)) request = requestAnimationFrame(tick);
        }

        function tick(now) {
            request = 0;
            const delta = Math.min(64, now - lastPaint);
            if (delta < 1000 / 30 - 1) return schedule();
            lastPaint = now;
            elapsed += delta;
            smile = clamp(smile + (hovering || catching ? 1 : -1) * delta / 160);
            const p = neutral();
            if (queued && !catching && !spin && (!scored || queued === 'paid' || move === 'cart')) {
                move = queued;
                queued = null;
                if (move === 'cart') {
                    intro = pendingKit || [];
                    durations.cart = 5200 + intro.reduce((sum, key) => sum + (key === 'complete' ? 2200 : 1500), 0);
                }
                scored = true;
                age = grip = 0;
            }
            if (catching) {
                if (now - catching.start >= 370) return setOpen(true);
                collect(p, now);
            } else if (!panel.hidden && !scored) {
                spin = clamp(spin + (searching && !queued ? 1 : -1) * delta / 300);
                thinking(p);
            } else if (grip > 0) {
                grip = clamp(grip - delta / 200);
                hold(p, grip);
            } else {
                age += delta;
                if (age >= durations[move]) {
                    age = 0;
                    if (move === 'goal' || scored) nextGoal = elapsed + 30000 + Math.random() * 20000;
                    if (scored && !panel.hidden) return sync();
                    scored = false;
                    move = nextReaction || pickMove();
                    nextReaction = null;
                }
                const t = age / durations[move];
                if (move === 'paid') paid(p);
                else if (move === 'cart') cartGoal(p);
                else if (move === 'goal') goal(p);
                else if (['entrance', 'farewell', 'heart', 'discount'].includes(move)) reaction(p, t);
                else if (move === 'juggle') juggle(p, 9 + t * 36);
                else if (move === 'knees' || move === 'dribble') footwork(p, t, move === 'knees');
                else stall(p, t);
            }
            paint(p, now);
            schedule();
        }

        function sync() {
            cancelAnimationFrame(request);
            request = 0;
            const animate = ready && !reduced.matches;
            canvas.hidden = !animate;
            poster.hidden = animate;
            grip = smile = 1;
            move = 'juggle';
            age = spin = 0;
            if (savedMotion && ['juggle', ...tricks].includes(savedMotion.move) &&
                Number.isFinite(savedMotion.age) && savedMotion.age >= 0 &&
                savedMotion.age < durations[savedMotion.move]) {
                move = savedMotion.move;
                age = savedMotion.age;
                savedMotion = null;
            }
            scored = false;
            if (!nextGoal) nextGoal = 24000 + Math.random() * 15000;
            lastPaint = performance.now();
            if (reduced.matches) queued = null;
            if (animate) {
                const p = neutral();
                hold(p, 1);
                paint(p, lastPaint);
            } else dress(kit);
            if (animate && opening) {
                react(opening);
                opening = null;
            }
            schedule();
        }

        let opening;
        function load() {
            if (!ready && !reduced.matches && !poses.src) {
                poses.decoding = 'async';
                poses.fetchPriority = 'low';
                poses.onload = () => { ready = true; sync(); };
                poses.src = canvas.dataset.poses;
            }
        }

        function environmentChanged() {
            if (catching && (reduced.matches || document.hidden)) setOpen(true);
            if (scored && !reduced.matches) {
                lastPaint = performance.now();
                schedule();
            } else sync();
            if (document.readyState === 'complete') load();
        }

        poster.addEventListener('load', () => dress(kit), { once: true });
        reduced.addEventListener('change', environmentChanged);
        document.addEventListener('visibilitychange', environmentChanged);
        launch.addEventListener('pointerenter', event => {
            if (!canHover.matches || event.pointerType === 'touch') return;
            hovering = true;
            greetedAt = performance.now();
        });
        launch.addEventListener('pointerleave', () => { hovering = false; });
        window.addEventListener('pagehide', () => {
            try { sessionStorage.setItem(motionKey, JSON.stringify({ move, age })); } catch { /* Optional across navigation. */ }
        });
        if (document.readyState === 'complete') load();
        else window.addEventListener('load', load, { once: true });

        return {
            catchBall() {
                if (!ready || reduced.matches || document.hidden || move === 'paid') return false;
                scored = false;
                catching ??= { from: current, start: performance.now() };
                schedule();
                return true;
            },
            panelChanged() {
                catching = null;
                if (!scored) sync();
            },
            thinkingChanged() {
                if (!request) lastPaint = performance.now();
                schedule();
            },
            dress,
            celebrate,
            portrait,
            ballHit,
            trick,
            react(kind) { if (ready) react(kind); else opening = kind; },
            get catching() { return !!catching; }
        };
    }

    function scheduleGreeting(farewell) {
        const bubble = find('greeting');
        const key = 'nashmi.player.greeted';
        if (!bubble) return;
        try {
            if (!farewell && sessionStorage.getItem(key)) return;
        } catch { return; }

        player?.react(farewell ? 'farewell' : 'entrance');
        let timer;
        function dismiss() {
            clearTimeout(timer);
            document.removeEventListener('visibilitychange', schedule);
            bubble.hidden = true;
        }
        function show() {
            document.removeEventListener('visibilitychange', schedule);
            try {
                sessionStorage.setItem(key, '1');
            } catch { return; }
            const lines = root.lang === 'ar'
                ? ['يا هلا بالنشمي! كيف بقدر أساعدك؟', 'أهلين! بدّك نلاقي مقاسك سوا؟', 'يا هلا! شو بدّك تلبس يوم المباراة؟']
                : ['Hey, Nashmi! Looking for a jersey?', 'Need a hand finding your size?', 'Welcome! Ready for match day?'];
            bubble.textContent = farewell ? (root.lang === 'ar' ? 'مع السلامة يا نشمي!' : 'See you next match, Nashmi!')
                : lines[Math.floor(Math.random() * lines.length)];
            bubble.hidden = false;
            timer = setTimeout(dismiss, 7000);
        }
        function schedule() {
            clearTimeout(timer);
            if (!document.hidden) timer = setTimeout(show, farewell ? 250 : 2000);
        }
        launch.addEventListener('click', dismiss, { once: true });
        window.addEventListener('pagehide', dismiss, { once: true });
        document.addEventListener('visibilitychange', schedule);
        schedule();
    }

    // Observe confirmed native cart changes without modifying the cart transport.
    function observeShopping(player) {
        const key = 'nashmi.cart.lines';
        const read = node => JSON.parse(node.querySelector('[data-companion-items]').dataset.companionItems);
        let previous, wardrobe, revision = 0, pendingAdd = false;
        let worn = {};
        try { previous = JSON.parse(sessionStorage.getItem(key)); } catch { /* Optional across navigation. */ }

        // A purchase uses exactly the same variant lookup, slots and assets as a cart.
        const dir = root.dataset.wardrobe;
        async function clothes(lines) {
            if (lines.length && !wardrobe)
                wardrobe = await fetch(dir + 'items.json?v=2').then(r => r.json());
            const selected = {};
            for (const line of lines) {
                const { items } = wardrobe;
                const sku = Object.hasOwn(items, line.variant) ? line.variant : line.sku;
                if (!Object.hasOwn(items, sku)) continue;
                for (const slot of items[sku]) selected[slot] = sku;
            }
            return { selected, layers: await loadLayers(selected), atlas: wardrobe?.atlas };
        }

        async function loadLayers(selected, folder = '') {
            const layers = {};
            await Promise.all(Object.entries(selected).map(async ([slot, sku]) => {
                if (folder === 'finish/' && (slot === 'head' || slot === 'ball')) return;
                const url = new URL(dir + folder + sku + '-' + slot + '.webp?v=2', document.baseURI).href;
                if (worn[slot]?.src === url) layers[slot] = worn[slot];
                else {
                    const image = new Image();
                    image.src = url;
                    try { await image.decode(); layers[slot] = image; } catch { /* Use the base kit. */ }
                }
            }));
            return layers;
        }

        async function refresh(added = false, snapshot = document, cached = null) {
            pendingAdd ||= added;
            const seq = ++revision;
            try {
                let lines = cached || read(snapshot);
                if (seq !== revision) return;
                // Native checkout clears the cart before showing the receipt. Keep its
                // last outfit while the server checks payment and the player celebrates.
                if (!lines.length && snapshot === document &&
                    document.querySelector('[data-companion-receipt]') && previous?.length)
                    lines = previous;
                const known = new Map(previous?.map(l => [l.line, l]) || []);
                const grew = l => l.quantity > (known.get(l.line)?.quantity || 0);
                if (!cached && previous && lines.some(grew)) pendingAdd = true;
                // Keep recency stable when a quantity is reduced or another line is removed.
                const active = new Map(lines.map(l => [l.line, l]));
                previous = [
                    ...[...known.keys()].map(id => active.get(id)).filter(l => l && !grew(l)),
                    ...lines.filter(grew)
                ];
                try { sessionStorage.setItem(key, JSON.stringify(previous)); } catch { /* In-memory only. */ }
                const { layers, atlas } = await clothes(previous);
                if (seq !== revision) return;
                const actions = [];
                if (layers.shoes && layers.shoes !== worn.shoes) actions.push('dribble');
                const changed = Object.keys(layers).some(slot => layers[slot] !== worn[slot]);
                if (changed && layers.top && layers.legs && layers.shoes) actions.push('complete');
                else if (changed && !actions.length) actions.push('showcase');
                worn = layers;
                player.dress(layers, atlas);
                if (pendingAdd && lines.length) player.celebrate('cart', actions);
                pendingAdd = false;
            } catch {
                // A cosmetic refresh must never change the shopping result.
                if (seq === revision && pendingAdd) {
                    pendingAdd = false;
                    player.celebrate('cart');
                }
            }
        }

        function cartChanged(result) {
            // Read the just-returned flyout even if another script replaces the header.
            const template = document.createElement('template');
            template.innerHTML = result.updateflyoutcartsectionhtml || '';
            refresh(true, template.content);
        }
        window.addEventListener('pageshow', e => {
            if (!e.persisted) return;
            try {
                const snapshot = JSON.parse(sessionStorage.getItem(key));
                if (snapshot) refresh(false, document, snapshot);
            } catch { /* Storage may be disabled. */ }
        });
        function observeNative() {
            window.jQuery?.(document).on('ajaxSuccess.nashmiCompanion', (_, xhr, options, result) => {
                if (result?.success === true && result.updatetopcartsectionhtml != null) cartChanged(result);
                if (result?.success === true && result.updatetopwishlistsectionhtml != null) player.react('heart');
            });
        }
        if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', observeNative, { once: true });
        else observeNative();
        const receiptNode = document.querySelector('[data-companion-receipt]');
        if (!receiptNode || receiptNode.dataset.companionReceipt === 'waiting') refresh();

        async function cardPreview(marker, purchase, lines) {
            const card = await import(root.dataset.fanScript);
            // For a mixed order, follow the top actually chosen by the wardrobe.
            const top = purchase.selected.top;
            const chapter = (top && lines.find(line => line.sku === top || line.variant === top)?.collection)
                || lines.find(line => line.collection)?.collection;
            const { head, ball, ...garments } = purchase.selected;
            const common = await loadLayers({ ...(head && { head }), ...(ball && { ball }) }, 'card/');
            async function loadPortrait(pose) {
                const body = { ball: 45, flag: 143, goal: 153 }[pose];
                const folder = body === 45 ? 'card/' : 'card/' + pose + '/';
                const image = new Image();
                image.src = dir + folder + 'player.webp';
                const [stills] = await Promise.all([
                    loadLayers(garments, folder),
                    image.decode().catch(error => {
                        if (body !== 45) throw error;
                        return launch.querySelector('img').decode();
                    })
                ]);
                Object.assign(stills, common);
                if (image.naturalWidth) stills.player = image;
                return target => player.portrait(target, purchase.layers, purchase.atlas, stills, body);
            }
            return card.mount(root, marker.dataset.fanName, chapter, loadPortrait);
        }

        async function showPurchase(marker) {
            const play = marker.dataset.companionReceipt === 'settled';
            const seq = play ? ++revision : revision;
            let overlay;
            try {
                const lines = JSON.parse(marker.dataset.fanKit || '[]');
                const purchase = await clothes(lines);
                cardPreview(marker, purchase, lines).catch(() => { /* Optional, never interrupt the receipt. */ });
                if (!play && document.querySelector('[data-companion-items]') && read(document).length) {
                    refresh();
                } else if (seq === revision) {
                    player.dress(purchase.layers, purchase.atlas);
                    if (play) {
                        try { sessionStorage.removeItem(key); } catch { /* Optional. */ }
                    }
                }
                if (play && !matchMedia('(prefers-reduced-motion: reduce)').matches && Object.keys(purchase.selected).length) {
                    const [layout, layers] = await Promise.all([
                        fetch(dir + 'finish/items.json').then(r => r.json()),
                        loadLayers(purchase.selected, 'finish/')
                    ]);
                    overlay = { ...layout, layers };
                }
            } finally {
                if (play) player.celebrate('paid', [], overlay);
            }
        }

        // Follow pending PayPal receipts for a limited time. Only the server-rendered
        // order view can issue the single-use settled marker.
        async function receipt() {
            let marker = receiptNode;
            for (const delay of [0, 2500, 5000, 10000, 15000, 30000]) {
                if (delay) {
                    await new Promise(resolve => setTimeout(resolve, delay));
                    if (document.hidden) await new Promise(resolve =>
                        document.addEventListener('visibilitychange', resolve, { once: true }));
                    const response = await fetch(location.href, { cache: 'no-store', credentials: 'same-origin' });
                    if (!response.ok || response.redirected) return;
                    const doc = document.createElement('template');
                    doc.innerHTML = await response.text();
                    marker = doc.content.querySelector('[data-companion-receipt]');
                }
                const state = marker?.dataset.companionReceipt;
                if (state === 'settled' || state === 'collectible') return showPurchase(marker);
                if (state !== 'waiting') return;
            }
        }
        receipt().catch(() => {});
        return cartChanged;
    }

    const player = createPlayer();
    let farewell = false;
    // Show the wave on the guest page. Never delay or replace the logout link.
    document.querySelector('.ico-logout')?.addEventListener('click', e => {
        if (e.ctrlKey || e.shiftKey || e.metaKey || e.altKey || e.defaultPrevented) return;
        try { sessionStorage.setItem('nashmi.logout', String(Date.now())); } catch { /* Optional. */ }
    });
    try {
        const time = Number(sessionStorage.getItem('nashmi.logout'));
        sessionStorage.removeItem('nashmi.logout');
        farewell = Date.now() - time < 60000 && !!document.querySelector('.ico-login');
        if (farewell) {
            sessionStorage.removeItem('nashmi.cart.lines');
            sessionStorage.removeItem('nashmi.player.motion');
        }
    } catch { /* Optional. */ }
    const cartAdded = player && observeShopping(player);
    if (document.querySelector('.coupon-box .message-success')) player?.react('discount');
    else if (!document.querySelector('[data-companion-receipt]')) scheduleGreeting(farewell);
    let onBall = false;
    launch.addEventListener('pointerdown', event => { onBall = player?.ballHit(event); });
    launch.addEventListener('pointercancel', () => { onBall = false; });
    find('skill')?.addEventListener('click', () => player?.trick());
    launch.addEventListener('click', event => {
        const skill = event.detail && (onBall || player?.ballHit(event));
        onBall = false;
        if (skill) return player.trick();
        if (panel.hidden && event.detail && player?.catchBall()) return;
        setOpen(panel.hidden);
    });
    find('close').addEventListener('click', () => setOpen(false));
    root.addEventListener('keydown', event => {
        if (event.key === 'Escape' && (!panel.hidden || player?.catching)) {
            event.stopPropagation();
            setOpen(false);
        }
    });
    form.addEventListener('submit', event => {
        event.preventDefault();
        // Keep Escape inside the assistant when the send control becomes disabled.
        if (document.activeElement === find('send')) input.focus({ preventScroll: true });
        ask(input.value);
    });
    useLanguage(language);
})();
