<?php
// ЛР 11 (часть 2). PHP-сценарий, генерирующий RSS документ с описанием веб-страниц
// локального сайта (вариант контрольного задания на PHP, как в методичке).
// Источник информации — функции PHP для работы с файловой системой (glob, filemtime).
// Запуск (если установлен PHP): php -S localhost:8080 -t ..   затем  http://localhost:8080/php/rss.php
// Выполнил: Диденко А. Д., группа 241-363

$siteDir = __DIR__ . '/../RssApp/wwwroot/site';
$siteUrl = 'http://localhost:8080/RssApp/wwwroot/site/';

// Создается новый XML документ
$dfeed = new DOMDocument('1.0', 'utf-8');
$dfeed->formatOutput = true;

// Корневой элемент <rss version="2.0">
$erss = $dfeed->createElement('rss');
$erss->setAttribute('version', '2.0');
$dfeed->appendChild($erss);

// Элемент <channel> и его обязательные элементы
$echannel = $dfeed->createElement('channel');
$erss->appendChild($echannel);
$echannel->appendChild($dfeed->createElement('title', 'Учебный сайт Диденко А. Д. (241-363)'));
$echannel->appendChild($dfeed->createElement('link', $siteUrl));
$echannel->appendChild($dfeed->createElement('description', 'Страницы сайта по курсу «Проектирование интернет-приложений»'));
$echannel->appendChild($dfeed->createElement('language', 'ru'));
$echannel->appendChild($dfeed->createElement('pubDate', date('r')));

// По одному <item> на каждый HTML-файл сайта
foreach (glob($siteDir . '/*.html') as $file) {
    $html = file_get_contents($file);
    preg_match('/<title>(.*?)<\/title>/si', $html, $t);
    preg_match('/<meta\s+name="description"\s+content="(.*?)"/si', $html, $d);

    $eitem = $dfeed->createElement('item');
    $echannel->appendChild($eitem);
    $eitem->appendChild($dfeed->createElement('title', isset($t[1]) ? trim($t[1]) : basename($file)));
    $eitem->appendChild($dfeed->createElement('link', $siteUrl . basename($file)));
    $eitem->appendChild($dfeed->createElement('description', isset($d[1]) ? trim($d[1]) : ''));
    $eitem->appendChild($dfeed->createElement('pubDate', date('r', filemtime($file))));
}

// Сохранение документа в файле demo.rss и вывод в браузер
$dfeed->save(__DIR__ . '/demo.rss');
header('Content-Type: application/rss+xml; charset=utf-8');
echo $dfeed->saveXML();
