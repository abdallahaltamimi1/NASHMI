/* Progressive presentation enhancements. Native catalog/cart/checkout own their state. */
(() => {
  'use strict';
  // Keep approved catalog photos in the theme. Match native thumbnails
  // and full-size zoom URLs, including images inserted by catalog and cart updates.
  function useApprovedPhotos() {
    const photos = new Map([
      ['0000008_nsh-jer-008-pride-of-jordan', '008'],
      ['0000009_nsh-jer-009-petra', '009'],
      ['0000012_nsh-jer-012-spirit-of-al-nashama', '012']
    ]);
    // Match both the native picture ID and SKU. Newly uploaded photos take precedence.
    const matchKits = new Set([
      '1_nsh-jer-001', '2_nsh-jer-002', '3_nsh-jer-003', '7_nsh-jer-007',
      '10_nsh-jer-010', '11_nsh-jer-011', '13_nsh-jer-013', '14_nsh-jer-014',
      '16_nsh-spw-001', '17_nsh-spw-002', '20_nsh-spw-005', '22_nsh-spw-007',
      '23_nsh-spw-008', '24_nsh-spw-009', '27_nsh-spw-012', '28_nsh-spw-013',
      '29_nsh-spw-014', '30_nsh-spw-015'
    ]);
    const merchandise = new Set([
      '19_nsh-spw-004', '26_nsh-spw-011', '31_nsh-ftw-001',
      '32_nsh-ftw-002', '33_nsh-ftw-003', '34_nsh-ftw-004', '35_nsh-ftw-005', '36_nsh-ftw-006',
      '37_nsh-ftw-007', '38_nsh-ftw-008', '39_nsh-ftw-009', '40_nsh-ftw-010', '41_nsh-ftw-011',
      '42_nsh-ftw-012', '43_nsh-ftw-013', '44_nsh-ftw-014', '45_nsh-ftw-015', '46_nsh-acc-001',
      '47_nsh-acc-002', '48_nsh-acc-003', '49_nsh-acc-004', '50_nsh-acc-005', '51_nsh-acc-006',
      '52_nsh-acc-007', '53_nsh-acc-008', '54_nsh-acc-009', '55_nsh-acc-010', '56_nsh-acc-011',
      '57_nsh-acc-012', '58_nsh-acc-013', '59_nsh-acc-014', '60_nsh-acc-015'
    ]);
    const selector = 'img[src*="_nsh-"], a[href*="_nsh-"]';
    function update(element) {
      const property = element.tagName === 'IMG' ? 'src' : 'href';
      const source = element[property];
      if (!source.startsWith(location.origin + '/')) return;
      const match = source.match(/^(.*)\/images\/thumbs\/([^/?]+?)(?:_\d+)?\.webp(?:\?.*)?$/);
      if (!match) return;
      const sku = photos.get(match[2]);
      if (sku) {
        element[property] = `${match[1]}/Themes/NASHMI/Content/images/jerseys/NSH-JER-${sku}.webp`;
        return;
      }
      if (element.closest('.category-catalog-photo')) return;
      const photo = match[2].match(/^0*(\d+)_(nsh-(?:jer|ftw|acc|spw)-\d{3})-/);
      if (!photo) return;
      const key = `${photo[1]}_${photo[2]}`;
      if (matchKits.has(key)) {
        element[property] = `${match[1]}/Themes/NASHMI/Content/images/match-kits/${photo[2].toUpperCase()}.webp`;
      } else if (!element.closest('.approved-home') && merchandise.has(key)) {
        element[property] = `${match[1]}/Themes/NASHMI/Content/images/merchandise/${photo[2].toUpperCase()}.webp`;
      }
    }
    document.querySelectorAll(selector).forEach(update);
    new MutationObserver(changes => {
      for (const change of changes) {
        if (change.type === 'attributes' && change.target.matches(selector)) update(change.target);
        for (const node of change.addedNodes) {
          if (node.nodeType !== Node.ELEMENT_NODE) continue;
          if (node.matches(selector)) update(node);
          node.querySelectorAll(selector).forEach(update);
        }
      }
    }).observe(document.body, { subtree: true, childList: true, attributeFilter: ['src', 'href'] });
  }

  const start = () => {
    const root = document.querySelector('.nashmi-storefront');
    if (!root) return;
    useApprovedPhotos();
    // Only replace known English fallbacks. Keep localized labels and form values intact.
    if (document.documentElement.lang.startsWith('ar')) {
      const fallbackLabels = [
        ['.search-input #cid option[value="0"]', 'All', 'الكل'],
        ['.search-input label[for="sit"]', 'Search in product tags', 'البحث في وسوم المنتجات'],
        ['.inputs label[for^="NewsLetterSubscriptions_"]', 'Newsletter', 'النشرة البريدية']
      ];
      for (const [selector, english, arabic] of fallbackLabels) {
        root.querySelectorAll(selector).forEach(label => {
          if (!label.childElementCount && label.textContent.trim() === english) label.textContent = arabic;
        });
      }
    }
    const browseLink = root.querySelector('#empty-catalog-link');
    if (browseLink) {
      const showBrowseLink = () => {
        const empty = root.querySelector('main :is(.shopping-cart-page,.wishlist-page,.compare-products-page,.order-list-page) .no-data, main .search-results .no-result');
        if (empty && !empty.querySelector('.browse-products')) empty.append(browseLink.content.cloneNode(true));
      };
      showBrowseLink();
      const results = root.querySelector('.search-results .products-wrapper');
      if (results) new MutationObserver(showBrowseLink).observe(results, {childList: true});
    }
    const mobile = window.matchMedia('(max-width: 1000px)');
    const phone = window.matchMedia('(max-width: 700px)');
    let serial = 0;
    const disclose = (button, content, breakpoint, collapseOnSmall) => {
      if (!content) return;
      if (!content.id) content.id = `nashmi-panel-${++serial}`;
      button.setAttribute('aria-controls', content.id);
      button.setAttribute('aria-label', button.textContent.trim());
      const setOpen = open => {
        button.setAttribute('aria-expanded', String(open));
        content.style.removeProperty('display');
        content.hidden = !open;
      };
      setOpen(!breakpoint.matches || !collapseOnSmall);
      button.addEventListener('click', event => {
        event.stopPropagation(); // Native headings also listen for clicks; keep one disclosure owner.
        setOpen(button.getAttribute('aria-expanded') !== 'true');
      });
      breakpoint.addEventListener('change', () => setOpen(!breakpoint.matches || !collapseOnSmall));
    };
    root.querySelectorAll('[data-nashmi-footer]').forEach(button => {
      disclose(button, document.getElementById(button.getAttribute('aria-controls')), phone, true);
    });
    root.querySelectorAll('.side-2 .block, .side-2 .product-filter').forEach(panel => {
      const title = panel.querySelector(':scope > .title, :scope > .filter-title');
      const content = panel.querySelector(':scope > .listbox, :scope > .filter-content');
      if (!title || !content || title.querySelector('button')) return;
      const button = document.createElement('button');
      button.type = 'button';
      button.className = 'nashmi-collapse-toggle';
      while (title.firstChild) button.appendChild(title.firstChild);
      title.appendChild(button);
      // Keep price sliders visible for their native layout/keyboard initialization.
      disclose(button, content, mobile, !panel.classList.contains('price-range-filter'));
    });
    // Keep the native select as the submitted control and dispatch the normal attribute change.
    root.querySelectorAll('.product-details-page .attributes select[data-attr]').forEach(select => {
      const label = document.getElementById(select.getAttribute('aria-labelledby'));
      const options = [...select.options].filter(option => option.value && option.value !== '0');
      if (!label || !/^(?:(?:choose |select )?sizes?|(?:اختر )?(?:المقاس|المقاسات|مقاس|قياس))$/i.test(label.textContent.trim()) || !options.length)
        return;

      const choices = document.createElement('div');
      choices.className = 'nashmi-size-picker';
      choices.setAttribute('role', 'group');
      choices.setAttribute('aria-labelledby', label.id);
      const buttons = options.map(option => {
        const button = document.createElement('button');
        button.className = 'nashmi-size-option';
        button.type = 'button';
        button.textContent = option.textContent.trim();
        button.addEventListener('click', () => {
          if (select.value === option.value) return;
          select.value = option.value;
          select.dispatchEvent(new Event('change', { bubbles: true }));
        });
        choices.append(button);
        return [option, button];
      });
      const sync = () => buttons.forEach(([option, button]) => {
        button.setAttribute('aria-pressed', String(select.value === option.value));
        button.disabled = select.disabled || option.disabled;
      });
      select.after(choices);
      select.classList.add('nashmi-size-native');
      select.addEventListener('change', sync);
      select.form?.addEventListener('reset', () => requestAnimationFrame(sync));
      new MutationObserver(sync).observe(select, { attributes: true, subtree: true, attributeFilter: ['disabled', 'selected'] });
      sync();

      const description = label.parentElement.querySelector('.attribute-description');
      if (/^(?:Development size selection; confirm final fit before commercial use\.|مقاسات تجريبية؛ يرجى التأكد من الملاءمة النهائية قبل الشراء التجاري\.)$/i.test(description?.textContent.trim() ?? ''))
        description.remove();
    });

    // Suppress import annotations in the public presentation. The catalog records remain editable as supplied.
    root.querySelectorAll('.product-details-page .full-description p').forEach(paragraph => {
      if (/^(?:Development catalog:|كتالوج تطوير\s*:)/i.test(paragraph.textContent.trim())) {
        paragraph.remove();
        return;
      }
      const walker = document.createTreeWalker(paragraph, NodeFilter.SHOW_TEXT);
      for (let text = walker.nextNode(); text; text = walker.nextNode()) {
        text.nodeValue = text.nodeValue
          .replace(' (development option; final fit/dimensions pending)', '')
          .replace('مقاس واحد للتطوير؛ الملاءمة والأبعاد النهائية قيد التأكيد', 'مقاس واحد');
      }
    });
    root.querySelectorAll('.product-details-page .short-description').forEach(description => {
      const walker = document.createTreeWalker(description, NodeFilter.SHOW_TEXT);
      for (let text = walker.nextNode(); text; text = walker.nextNode()) {
        text.nodeValue = text.nodeValue.replace(/\s*(?:Supplied original jersey reference\.|Approved Jordan-inspired fan concept\.|مرجع القميص الأصلي المرفق\.|تصميم تشجيعي تصوري معتمد مستوحى من الأردن\.)/gi, '');
      }
    });
    const enhanceTables = () => root.querySelectorAll('.table-wrapper:not([role])').forEach(wrapper => {
        wrapper.tabIndex = 0;
        wrapper.setAttribute('role', 'region');
        const title = wrapper.closest('.page')?.querySelector('h1')?.textContent.trim();
        if (title) wrapper.setAttribute('aria-label', title);
      });
    enhanceTables();
    new MutationObserver(records => {
      if (records.some(record => record.addedNodes.length)) enhanceTables();
    }).observe(root, {childList:true,subtree:true});
    const notifications = document.getElementById('bar-notification');
    const enhanceNotificationClose = () => notifications?.querySelectorAll('.close:not([role])').forEach(close => {
      close.setAttribute('role', 'button');
      close.tabIndex = 0;
      close.setAttribute('aria-label', close.title || notifications.dataset.close);
      close.addEventListener('keydown', event => {
        if (event.key === 'Enter' || event.key === ' ') { event.preventDefault(); close.click(); }
      });
    });
    if (notifications) new MutationObserver(enhanceNotificationClose).observe(notifications, {childList:true,subtree:true});
    document.querySelectorAll('.ajax-loading-block-window,.ajax-products-busy').forEach(loader => {
      loader.setAttribute('role', 'status');
      const message = document.createElement('span');
      message.className = 'nashmi-visually-hidden';
      message.textContent = root.dataset.loadingMessage;
      loader.appendChild(message);
    });
    root.querySelectorAll('.password-eye').forEach(eye => {
      const input = eye.parentElement.querySelector('input');
      if (!input) return;
      const label = input.labels?.[0]?.textContent.trim().replace(/:$/, '') || '';
      const describe = () => {
        const shown = input.type === 'text';
        eye.setAttribute('aria-pressed', String(shown));
        eye.setAttribute('aria-label', `${shown ? root.dataset.passwordHide : root.dataset.passwordShow} ${label}`);
      };
      eye.setAttribute('role', 'button');
      eye.tabIndex = 0;
      describe();
      eye.addEventListener('click', () => queueMicrotask(describe));
      eye.addEventListener('keydown', event => {
        if (event.key === 'Enter' || event.key === ' ') { event.preventDefault(); eye.click(); }
      });
    });
    // Native view-mode links already handle click. Supply the equivalent Space key action.
    root.addEventListener('keydown', event => {
      const link = event.target.closest('a[role="button"]');
      if (link && event.key === ' ') { event.preventDefault(); link.click(); }
    });
    const menuButton = root.querySelector('.approved-menu-toggle');
    const menu = document.getElementById('approved-menu');
    if (menuButton && menu) menuButton.addEventListener('keydown', event => {
      if (event.key === 'Escape') {
        menuButton.setAttribute('aria-expanded', 'false');
        menu.classList.remove('is-open');
      }
    });
    mobile.addEventListener('change', () => {
      if (menuButton && menu) { menuButton.setAttribute('aria-expanded', 'false'); menu.classList.remove('is-open'); }
    });
    root.dataset.nashmiReady = 'true';
  };
  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', start, {once:true});
  else start();
})();
