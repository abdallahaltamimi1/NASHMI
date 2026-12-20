// The static composition is complete without script. Motion never gates the links.
(() => {
    const hero = document.querySelector('.campaign');
    if (!hero || !window.matchMedia) return;

    const motion = matchMedia('(prefers-reduced-motion: no-preference)');
    const desktop = matchMedia('(min-width: 1001px) and (hover: hover) and (pointer: fine)');
    let frame = 0;
    let offset = 0;
    const reset = () => {
        cancelAnimationFrame(frame);
        frame = 0;
        hero.style.removeProperty('--drift');
    };
    const move = event => {
        if (event.pointerType !== 'mouse') return;
        const bounds = hero.getBoundingClientRect();
        offset = ((event.clientX - bounds.left) / bounds.width - .5) * 14;
        if (!frame) frame = requestAnimationFrame(() => {
            hero.style.setProperty('--drift', offset + 'px');
            frame = 0;
        });
    };
    const configure = () => {
        reset();
        hero.removeEventListener('pointermove', move);
        if (motion.matches && desktop.matches) hero.addEventListener('pointermove', move);
        if (!motion.matches) hero.classList.remove('entering');
    };
    if (motion.matches) {
        const entranceKey = 'nashmi.campaign.2030.v32';
        try {
            if (!sessionStorage.getItem(entranceKey)) {
                hero.classList.add('entering');
                sessionStorage.setItem(entranceKey, '1');
            }
        } catch { /* Storage restricted. Keep the static scene. */ }
    }
    // Only add motion at the viewport edge. Cards stay readable without JS.
    if (motion.matches && window.IntersectionObserver) {
        const reveal = new IntersectionObserver(entries => {
            for (const entry of entries) {
                if (!entry.isIntersecting) continue;
                if (motion.matches) entry.target.classList.add('in-view');
                reveal.unobserve(entry.target);
            }
        }, { threshold: 0.08 });
        document.querySelectorAll('.approved-journey .journey-card').forEach(card => reveal.observe(card));
    }
    hero.addEventListener('pointerleave', reset);
    hero.addEventListener('focusin', () => hero.classList.remove('entering'));
    desktop.addEventListener('change', configure);
    motion.addEventListener('change', configure);
    configure();
})();
