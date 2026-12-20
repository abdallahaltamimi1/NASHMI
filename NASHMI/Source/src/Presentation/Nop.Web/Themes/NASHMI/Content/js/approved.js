(() => {
 'use strict';
 const search = document.querySelector('.approved-header [data-search-hint]');
 const input = search?.querySelector('.search-box-text');
 if (input) {
   const compact = input.placeholder;
   const updateHint = () => {
     input.placeholder = input.clientWidth < 360 ? compact : search.dataset.searchHint;
   };
   updateHint();
   if ('ResizeObserver' in window) new ResizeObserver(updateHint).observe(input);
 }

 const button = document.querySelector('.approved-menu-toggle');
 const menu = document.getElementById('approved-menu');
 if (!button || !menu) return;
 const close = () => { button.setAttribute('aria-expanded', 'false'); menu.classList.remove('is-open'); };
 button.addEventListener('click', () => { const open = button.getAttribute('aria-expanded') !== 'true'; button.setAttribute('aria-expanded', String(open)); menu.classList.toggle('is-open', open); });
 menu.addEventListener('keydown', event => { if (event.key === 'Escape') { close(); button.focus(); } });
 document.addEventListener('click', event => { if (!event.target.closest('.approved-navigation')) close(); });
})();
