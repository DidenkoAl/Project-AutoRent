// Загрузка XML документа (ЛР 7, часть 2). Диденко А. Д., 241-363
// В методичке используется ActiveXObject("Microsoft.XMLDOM") — он работал только
// в старом Internet Explorer. В современных браузерах (Safari, Chrome, Firefox)
// XML загружается объектом XMLHttpRequest, а результат берётся из responseXML.

function loadXMLDoc(dname) {
    try {
        var xhttp = new XMLHttpRequest();
        xhttp.open("GET", dname, false); // синхронная загрузка, как xmlDoc.async = false
        xhttp.send();
        if (xhttp.responseXML) {
            return xhttp.responseXML;
        }
    } catch (e) {
        // Если страница открыта двойным щелчком (file://), браузер может запретить запрос.
    }

    // Запасной вариант: XML-документ, встроенный в страницу <script id="xmlData">.
    var embedded = document.getElementById("xmlData");
    if (embedded) {
        var parser = new DOMParser();
        return parser.parseFromString(embedded.textContent.trim(), "application/xml");
    }
    alert("Не удалось загрузить " + dname);
    return null;
}

// Текст элемента: первый дочерний узел (текстовый) и его значение nodeValue
function nodeText(element, tagName) {
    return element.getElementsByTagName(tagName)[0].childNodes[0].nodeValue;
}
