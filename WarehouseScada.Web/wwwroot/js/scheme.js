function showReading(r) {
    const el = document.querySelector(`.sensor[data-topic="${r.topic}"]`);
    if (!el) return;
    const valEl = el.querySelector('.value');
    if (valEl) {
        if (r.unit === 'state') {
            valEl.textContent = r.value >= 0.5 ? 'ВІДЧИНЕНО (1)' : 'ЗАЧИНЕНО (0)';
        } else {
            valEl.textContent = `${r.value} ${r.unit}`;
        }
        el.classList.toggle('alarm', r.value > Number(el.dataset.max));
    }
}

async function refreshReadings() {
    try {
        const res = await fetch('/Scheme/Current');
        if (res.redirected) {
            window.location.reload();
            return;
        }
        if (!res.ok) return;
        const list = await res.json();
        for (const r of list) {
            showReading(r);
        }
    } catch (e) {
        console.warn('Failed to fetch readings', e);
    }
}

refreshReadings();
setInterval(refreshReadings, 1500);
