// Подсказки при вводе (аналог Google Suggest) — файл chint.js из методички.
// Изменён только адрес серверного сценария: вместо ghint.php — /api/hint.
var xmlHttp;

function showHint(str) {
    if (str.length == 0) {
        document.getElementById("txtHint").innerHTML = "";
        return;
    }
    xmlHttp = GetXmlHttpObject();
    if (xmlHttp == null) {
        alert("Your browser does not support AJAX!");
        return;
    }
    var url = "/api/hint";
    url = url + "?q=" + encodeURIComponent(str);
    url = url + "&sid=" + Math.random();    // защита от кеширования ответа
    xmlHttp.onreadystatechange = stateChanged;
    xmlHttp.open("GET", url, true);         // true — асинхронный запрос
    xmlHttp.send(null);
}

function stateChanged() {
    // readyState 4 — ответ сервера получен полностью
    if (xmlHttp.readyState == 4) {
        document.getElementById("txtHint").textContent = xmlHttp.responseText;
    }
}

function GetXmlHttpObject() {
    var xmlHttp = null;
    try {
        // Firefox, Opera 8.0+, Safari, Chrome
        xmlHttp = new XMLHttpRequest();
    } catch (e) {
        // старый Internet Explorer
        try {
            xmlHttp = new ActiveXObject("Msxml2.XMLHTTP");
        } catch (e) {
            xmlHttp = new ActiveXObject("Microsoft.XMLHTTP");
        }
    }
    return xmlHttp;
}
