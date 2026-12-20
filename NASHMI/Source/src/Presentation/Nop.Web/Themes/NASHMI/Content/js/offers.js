document.querySelectorAll('.offer-card').forEach(card => {
    const copy = card.querySelector('[data-copy]');
    const code = card.querySelector('.offer-code');
    const status = card.querySelector('.offer-status');

    copy.hidden = false;
    copy.addEventListener('click', async () => {
        try {
            await navigator.clipboard.writeText(code.value);
            status.textContent = status.dataset.copied;
        } catch {
            code.focus();
            code.select();
            status.textContent = status.dataset.select;
        }
    });
});
