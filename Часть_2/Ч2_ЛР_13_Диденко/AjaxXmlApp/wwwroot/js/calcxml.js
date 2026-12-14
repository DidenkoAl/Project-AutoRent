// AJAX-калькулятор с XML-ответом (ЛР 13).
// 1) данные отправляются методом POST в теле запроса;
// 2) сервер возвращает XML-документ <result>…</result>;
// 3) ответ разбирается методами XML DOM через xmlHttp.responseXML.
var xmlHttp;

function getText(doc, tag) {
    var list = doc.getElementsByTagName(tag);
    return list.length > 0 && list[0].childNodes.length > 0 ? list[0].childNodes[0].nodeValue : null;
}

function calculate(op) {
    var a = document.getElementById("a").value;
    var b = document.getElementById("b").value;
    var params = "a=" + encodeURIComponent(a) + "&b=" + encodeURIComponent(b) + "&op=" + op;

    xmlHttp = new XMLHttpRequest();
    xmlHttp.onreadystatechange = function () {
        if (xmlHttp.readyState == 4 && xmlHttp.status == 200) {
            var doc = xmlHttp.responseXML;                // ответ сервера как XML-документ
            var result = document.getElementById("result");
            var error = getText(doc, "error");
            if (error) {
                result.className = "err";
                result.textContent = "Ошибка: " + error;
            } else {
                result.className = "ok";
                result.textContent = getText(doc, "a") + " " + getText(doc, "symbol") + " " +
                    getText(doc, "b") + " = " + getText(doc, "value");
            }
            document.getElementById("rawXml").textContent = xmlHttp.responseText;
            loadHistory();
        }
    };
    xmlHttp.open("POST", "/api/calc.xml", true);
    xmlHttp.setRequestHeader("Content-Type", "application/x-www-form-urlencoded");
    xmlHttp.send(params);
    document.getElementById("result").textContent = "Вычисление…";
}

// история вычислений тоже приходит в XML и выводится таблицей
function loadHistory() {
    var req = new XMLHttpRequest();
    req.onreadystatechange = function () {
        if (req.readyState == 4 && req.status == 200) {
            var items = req.responseXML.getElementsByTagName("result");
            var tbody = document.getElementById("history");
            tbody.innerHTML = "";
            for (var i = 0; i < items.length; i++) {
                var tr = document.createElement("tr");
                ["time", "a", "symbol", "b", "value"].forEach(function (tag) {
                    var td = document.createElement("td");
                    td.textContent = getText(items[i], tag);
                    tr.appendChild(td);
                });
                tbody.appendChild(tr);
            }
        }
    };
    req.open("GET", "/api/history.xml?sid=" + Math.random(), true);
    req.send(null);
}

window.addEventListener("load", loadHistory);
