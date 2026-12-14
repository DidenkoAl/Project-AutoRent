// AJAX-калькулятор (контрольное задание ЛР 12).
// Данные формы отправляются на сервер объектом XMLHttpRequest без перезагрузки страницы,
// ответ (обычный текст) выводится в элемент #result.
var calcRequest;
var requestCounter = 0;

function calculate(op) {
    var a = document.getElementById("a").value;
    var b = document.getElementById("b").value;

    calcRequest = new XMLHttpRequest();
    var url = "/api/calc?a=" + encodeURIComponent(a) +
              "&b=" + encodeURIComponent(b) +
              "&op=" + op +
              "&sid=" + Math.random();

    calcRequest.onreadystatechange = function () {
        if (calcRequest.readyState == 4) {
            var result = document.getElementById("result");
            if (calcRequest.status == 200) {
                result.textContent = calcRequest.responseText;
                result.className = calcRequest.responseText.indexOf("Ошибка") == 0 ? "err" : "ok";
                addToLog(url, calcRequest.responseText);
            } else {
                result.textContent = "Ошибка сервера: " + calcRequest.status;
                result.className = "err";
            }
        }
    };
    calcRequest.open("GET", url, true);
    calcRequest.send(null);
    document.getElementById("result").textContent = "Вычисление…";
}

// журнал запросов показывает, что страница не перезагружается
function addToLog(url, answer) {
    requestCounter++;
    var li = document.createElement("li");
    li.textContent = "#" + requestCounter + "  GET " + url.split("&sid")[0] + "  →  " + answer;
    document.getElementById("log").prepend(li);
}
