(() => {
  'use strict';
  const bar = document.querySelector('.match-header .header-upper');
  if (!bar) return;
  const account = bar.querySelector('.match-account');
  const search = bar.querySelector('.match-search');
  const input = search.querySelector('.search-box-text');
  const cart = bar.querySelector('#topcartlink');
  // The mini cart is replaced by nopCommerce after an AJAX add.
  const flyout = () => bar.querySelector('#flyout-cart');
  let preview = false;
  let leaveTimer;

  function close(except) {
    clearTimeout(leaveTimer);
    if (except !== account) {
      preview = false;
      account.open = false;
    }
    if (except !== search) search.open = false;
    if (except !== cart) flyout()?.classList.remove('active');
  }

  // Keep native summary buttons for touch and keyboard activation.
  for (const panel of [account, search]) {
    panel.addEventListener('toggle', () => {
      if (!panel.open) return;
      close(panel);
      if (panel === search) input?.focus();
    });
  }
  account.addEventListener('pointerenter', event => {
    if (event.pointerType !== 'mouse' || account.open || search.open) return;
    preview = true;
    account.open = true;
  });
  account.querySelector('summary').addEventListener('click', event => {
    // A click on a hover preview pins it until dismissal.
    if (!preview) return;
    event.preventDefault();
    preview = false;
  });
  account.addEventListener('keydown', event => {
    if (!['ArrowDown','ArrowUp','Home','End'].includes(event.key)) return;
    event.preventDefault();
    preview = false;
    account.open = true;
    const links = [...account.querySelectorAll('nav a')];
    const index = links.indexOf(event.target);
    const last = links.length - 1;
    let next = event.key === 'ArrowUp' ? (index <= 0 ? last : index - 1) : (index + 1) % links.length;
    if (event.key === 'Home') next = 0;
    if (event.key === 'End') next = last;
    links[next]?.focus();
  });

  function showCart() {
    if (!cart || !flyout()) return;
    close(cart);
    flyout().classList.add('active');
  }
  bar.addEventListener('pointerover', event => {
    if (event.pointerType !== 'mouse') return;
    if (event.target.closest('#topcartlink,#flyout-cart') && !search.open) showCart();
    if (event.target.closest('.match-account')) clearTimeout(leaveTimer);
  });
  // Allow the pointer to cross the short gap between trigger and panel.
  bar.addEventListener('pointerout', event => {
    const zone = event.target.closest('.match-account,#topcartlink,#flyout-cart');
    if (!zone || zone.contains(event.relatedTarget)) return;
    clearTimeout(leaveTimer);
    leaveTimer = setTimeout(() => {
      if (preview && !account.matches(':hover,:focus-within')) {
        preview = false;
        account.open = false;
      }
      if (!flyout()?.matches(':hover,:focus-within')) flyout()?.classList.remove('active');
    }, 170);
  });
  document.addEventListener('pointerdown', event => {
    if (!bar.contains(event.target)) close();
  });
  document.addEventListener('focusin', event => {
    if (cart?.contains(event.target)) showCart();
    else if (!flyout()?.contains(event.target)) close(event.target.closest('.match-account,.match-search'));
  });
  document.addEventListener('keydown', event => {
    if (event.key !== 'Escape') return;
    const panel = account.open ? account : search.open ? search : null;
    if (panel?.contains(document.activeElement)) panel.querySelector('summary').focus();
    if (flyout()?.contains(document.activeElement)) cart?.focus();
    close();
  });

  // Native AJAX responses format quantities as "(2)". Keep badges numeric.
  for (const count of bar.querySelectorAll('.cart-qty,.wishlist-qty')) {
    const format = () => {
      const value = count.textContent.trim().replace(/^\((\d+)\)$/, '$1');
      if (count.textContent !== value) count.textContent = value;
      count.toggleAttribute('data-empty', value === '0');
    };
    format();
    new MutationObserver(format).observe(count, { childList: true });
  }
})();
