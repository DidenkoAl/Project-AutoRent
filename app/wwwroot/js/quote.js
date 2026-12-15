// Расчёт стоимости аренды и проверка занятости автомобиля без перезагрузки страницы (AJAX).
// Используется на странице автомобиля и на странице бронирования.
(function () {
    const form = document.getElementById("quoteForm");
    if (!form) return;

    const carId = form.dataset.car;
    const startInput = form.querySelector("[name$='tart']");   // start или Form.Start
    const endInput = form.querySelector("[name$='nd']");       // end или Form.End
    const quoteBox = document.getElementById("quote");
    const availability = document.getElementById("availability");
    const bookBtn = document.getElementById("bookBtn");
    const money = new Intl.NumberFormat("ru-RU", { maximumFractionDigits: 0 });
    const rub = v => money.format(v) + " ₽";

    function plural(n) {
        return n % 10 === 1 && n % 100 !== 11 ? "сутки" : "суток";
    }

    async function update() {
        if (!startInput.value || !endInput.value) return;

        // при выборе даты получения дата возврата не может быть раньше следующего дня
        const next = new Date(startInput.value);
        next.setDate(next.getDate() + 1);
        endInput.min = next.toISOString().slice(0, 10);

        const params = new URLSearchParams({ id: carId, start: startInput.value, end: endInput.value });
        form.querySelectorAll("input[type=checkbox]:checked").forEach(cb => {
            if (/services|ServiceIds/i.test(cb.name)) params.append("services", cb.value);
        });

        try {
            const response = await fetch("/Cars/Quote?" + params.toString());
            const q = await response.json();
            if (!q.ok) {
                quoteBox.innerHTML = '<div class="field-error">' + q.error + "</div>";
                availability.textContent = "";
                if (bookBtn) bookBtn.disabled = true;
                return;
            }
            let html = '<div class="row"><span>' + rub(q.basePrice / q.days) + " × " + q.days + " " + plural(q.days) +
                       "</span><span>" + rub(q.basePrice) + "</span></div>";
            if (q.discountAmount > 0) {
                html += '<div class="row discount"><span>Скидка ' + q.discountPercent + " %</span><span>−" +
                        rub(q.discountAmount) + "</span></div>";
            }
            if (q.servicesPrice > 0) {
                html += '<div class="row"><span>Дополнительные услуги</span><span>' + rub(q.servicesPrice) + "</span></div>";
            }
            html += '<div class="row total"><span>Итого</span><span>' + rub(q.total) + "</span></div>";
            html += '<div class="row muted small"><span>Залог (возвращается)</span><span>' + rub(q.deposit) + "</span></div>";
            quoteBox.innerHTML = html;

            availability.className = "availability " + (q.available ? "ok" : "busy");
            availability.textContent = q.available
                ? "✓ Автомобиль свободен на выбранные даты"
                : "✕ На эти даты автомобиль уже забронирован";
            if (bookBtn) bookBtn.disabled = !q.available;
        } catch (e) {
            quoteBox.innerHTML = '<div class="muted small">Не удалось рассчитать стоимость</div>';
        }
    }

    form.addEventListener("change", update);
    update();
})();
