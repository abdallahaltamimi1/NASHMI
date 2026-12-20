(() => {
  'use strict';

  function initialize(section) {
    const track = section.querySelector('.carousel-track');
    const cards = [...track.children];
    const previous = section.querySelector('.carousel-prev');
    const next = section.querySelector('.carousel-next');
    const advance = section.querySelector('.carousel-advance');
    const pages = section.querySelector('.carousel-pages');
    const rtl = getComputedStyle(track).direction === 'rtl';
    const reduced = matchMedia('(prefers-reduced-motion: reduce)');
    let starts = [];
    let columns = 0;

    // Measure from the reading edge. This also accounts for gaps and fractional pixels.
    function distance(index) {
      const frame = track.getBoundingClientRect();
      const card = cards[index].getBoundingClientRect();
      return rtl ? frame.right - card.right : card.left - frame.left;
    }

    function navigate(index) {
      track.scrollBy({ left: distance(index) * (rtl ? -1 : 1), behavior: reduced.matches ? 'instant' : 'smooth' });
    }

    function update() {
      const offsets = starts.map(distance);
      const closest = offsets.reduce((best, offset, i) => Math.abs(offset) < Math.abs(offsets[best]) ? i : best, 0);
      [...pages.children].forEach((dot, i) => dot.setAttribute('aria-current', String(i === closest)));
    }

    function resize() {
      const count = Number(getComputedStyle(track).getPropertyValue('--columns'));
      if (!count) return;
      if (columns !== count) {
        columns = count;
        const total = Math.ceil(cards.length / columns);
        starts = Array.from({ length: total }, (_, i) => Math.min(i * columns, Math.max(0, cards.length - columns)));
        previous.hidden = next.hidden = total <= 1;
        if (advance) advance.hidden = total <= 1;
        pages.replaceChildren();
        if (total > 1) starts.forEach((index, i) => {
          const dot = document.createElement('button');
          dot.type = 'button';
          dot.setAttribute('aria-controls', track.id);
          dot.setAttribute('aria-label', section.dataset.pageLabel + ' ' + (i + 1) + ' / ' + total);
          dot.addEventListener('click', () => navigate(index));
          pages.append(dot);
        });
      }
      update();
    }

    function step(forward) {
      const order = forward ? starts : [...starts].reverse();
      const target = order.find(i => forward ? distance(i) > 1 : distance(i) < -1);
      navigate(target ?? order[0]);
    }

    previous.addEventListener('click', () => step(false));
    next.addEventListener('click', () => step(true));
    advance?.addEventListener('click', () => step(true));
    track.addEventListener('keydown', event => {
      if (event.target !== track || !['ArrowLeft', 'ArrowRight'].includes(event.key)) return;
      event.preventDefault();
      step((event.key === 'ArrowRight') !== rtl);
    });
    resize();
    track.addEventListener('scroll', update, { passive: true });
    new ResizeObserver(resize).observe(track);
  }

  document.querySelectorAll('.product-carousel').forEach(initialize);
})();
