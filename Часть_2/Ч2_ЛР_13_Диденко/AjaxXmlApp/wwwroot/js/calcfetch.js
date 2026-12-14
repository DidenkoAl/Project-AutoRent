// Тот же калькулятор на современном API fetch() с ответом в JSON.
async function calculate(op) {
    const body = new URLSearchParams({
        a: document.getElementById("a").value,
        b: document.getElementById("b").value,
        op: op
    });
    const result = document.getElementById("result");
    result.textContent = "Вычисление…";
    try {
        const response = await fetch("/api/calc.json", { method: "POST", body: body });
        const data = await response.json();
        if (data.ok) {
            result.className = "ok";
            result.textContent = data.expression + " = " + data.value;
        } else {
            result.className = "err";
            result.textContent = "Ошибка: " + data.error;
        }
        document.getElementById("rawJson").textContent = JSON.stringify(data, null, 2);
    } catch (e) {
        result.className = "err";
        result.textContent = "Сервер недоступен: " + e.message;
    }
}
