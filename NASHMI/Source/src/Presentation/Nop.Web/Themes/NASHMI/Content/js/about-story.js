(() => {
  'use strict';
  const story = document.querySelector('[data-about-story]');
  if (!story) return;
  const reduced = window.matchMedia('(prefers-reduced-motion: reduce)');
  const rtl = getComputedStyle(story).direction === 'rtl';

  function reveal(element, distance) {
    if (reduced.matches || !element.animate) return;
    element.animate([
      { opacity: .25, transform: 'translateY(' + distance + 'px)' },
      { opacity: 1, transform: 'translateY(0)' }
    ], { duration: 460, easing: 'cubic-bezier(.2,.7,.18,1)' });
  }

  // All chapters and their links remain readable without JavaScript.
  const years = story.querySelector('.ns-years');
  const tabs = [...years.querySelectorAll('button')];
  const panels = tabs.map(tab => document.getElementById(tab.getAttribute('aria-controls')));
  function select(index, focus) {
    tabs.forEach((tab, i) => {
      tab.setAttribute('aria-selected', String(index === i));
      tab.tabIndex = index === i ? 0 : -1;
      panels[i].hidden = index !== i;
    });
    if (focus) {
      tabs[index].focus({ preventScroll: true });
      reveal(panels[index], 8);
    }
  }
  years.setAttribute('role', 'tablist');
  tabs.forEach((tab, i) => {
    tab.setAttribute('role', 'tab');
    panels[i].setAttribute('role', 'tabpanel');
    panels[i].setAttribute('aria-labelledby', tab.id);
    tab.addEventListener('click', () => select(i, true));
    tab.addEventListener('keydown', event => {
      let next;
      if (event.key === 'Home') next = 0;
      else if (event.key === 'End') next = tabs.length - 1;
      else if (event.key === 'ArrowLeft' || event.key === 'ArrowRight') {
        const forward = (event.key === 'ArrowRight') !== rtl;
        next = (i + (forward ? 1 : -1) + tabs.length) % tabs.length;
      } else return;
      event.preventDefault();
      select(next, true);
    });
  });
  select(0, false);
  years.hidden = false;
  if ('IntersectionObserver' in window && !reduced.matches) {
    const observer = new IntersectionObserver(entries => {
      for (const entry of entries) {
        if (!entry.isIntersecting) continue;
        observer.unobserve(entry.target);
        reveal(entry.target, 16);
      }
    }, { threshold: .1 });
    story.querySelectorAll('[data-reveal]').forEach(section => observer.observe(section));
  }

  // The live assistant owns shopping, outfits and checkout. This local demo uses
  // only its existing football sprite sheet and never sends a shopping event.
  function setupPlayer() {
    const launch = document.querySelector('[data-nashmi-assistant] [data-launch]');
    if (!launch) return;
    const chat = story.querySelector('[data-chat]');
    chat.hidden = false;
    chat.addEventListener('click', () => {
      if (launch.getAttribute('aria-expanded') !== 'true') launch.click();
      document.getElementById('nashmi-assistant-query')?.focus();
    });

    const url = launch.querySelector('canvas[data-poses]')?.dataset.poses;
    const canvas = story.querySelector('.ns-player canvas');
    const ctx = canvas.getContext('2d');
    if (!url || !ctx) return;
    const poster = story.querySelector('.ns-player img');
    const skills = story.querySelector('.ns-skills');
    const buttons = [...skills.querySelectorAll('button')];
    const poses = new Image();
    let request = 0;
    let restore = 0;

    function reset() {
      cancelAnimationFrame(request);
      clearTimeout(restore);
      canvas.hidden = true;
      poster.hidden = false;
      buttons.forEach(button => button.setAttribute('aria-pressed', 'false'));
    }
    function play(button) {
      const playing = button.getAttribute('aria-pressed') === 'true';
      reset();
      if (playing) return;
      const trick = button.dataset.move;
      button.setAttribute('aria-pressed', 'true');
      canvas.hidden = false;
      poster.hidden = true;
      const start = performance.now();
      const duration = { juggle: 1200, knees: 1650, dribble: 1760 }[trick];
      if (reduced.matches) {
        draw(trick, .125);
        restore = setTimeout(reset, 2000);
        return;
      }
      function frame(now) {
        const elapsed = now - start;
        if (elapsed >= duration * 2) return reset();
        const t = (elapsed % duration) / duration;
        draw(trick, t);
        request = requestAnimationFrame(frame);
      }
      frame(start);
    }

    // The atlas has 14 columns of 140 x 150 body poses, then faces and balls.
    function draw(trick, t) {
      let body, x, y, lean;
      if (trick === 'juggle') {
        const step = t * 36;
        const flight = step % 18 / 18;
        body = Math.round(step) % 36;
        x = (step < 18 ? 24 : -24) * (1 - 2 * flight);
        y = 119 - 128 * flight * (1 - flight);
        lean = Math.cos(t * Math.PI * 2);
      } else {
        const knees = trick === 'knees';
        const beat = t * 4;
        const side = Math.floor(beat) % 2 ? 1 : -1;
        const u = beat % 1;
        const lift = Math.round(10 * Math.sin(Math.PI * u) ** 2);
        const bank = (knees ? 46 : 66) + (side > 0 ? 10 : 0);
        body = lift ? bank + lift - 1 : 9;
        const flight = (u + .5) % 1;
        x = side * (knees ? 20 : 22) * (1 - Math.abs(u * 2 - 1));
        y = (knees ? 91 : 143) - (knees ? 80 : 20) * flight * (1 - flight);
        lean = side * lift / 10;
      }
      ctx.setTransform(2, 0, 0, 2, 150, 18);
      ctx.clearRect(-75, -9, 150, 180);
      ctx.drawImage(poses, body % 14 * 140, Math.floor(body / 14) * 150, 140, 150, -56, 40, 112, 120);
      ctx.save();
      ctx.translate(-3 * lean, 43 + lean * lean);
      ctx.rotate(.06 * lean);
      ctx.drawImage(poses, 6 * 108, 1650, 108, 108, -36, -42, 72, 72);
      ctx.restore();
      ctx.save();
      ctx.translate(x, y);
      ctx.rotate(t * Math.PI * 4);
      ctx.drawImage(poses, 1404, 1650, 48, 48, -16, -16, 32, 32);
      ctx.restore();
    }
    poses.onload = () => {
      reset();
      skills.hidden = false;
      buttons.forEach(button => button.addEventListener('click', () => play(button)));
    };
    poses.src = url;
    document.addEventListener('visibilitychange', () => { if (document.hidden) reset(); });
    reduced.addEventListener('change', reset);
  }
  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', setupPlayer, { once: true });
  else setupPlayer();
})();
