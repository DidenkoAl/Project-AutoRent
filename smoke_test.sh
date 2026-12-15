#!/bin/bash
# Проверка работы веб-приложений: каждое приложение запускается,
# скрипт открывает его страницы и вызывает API, сверяя ответы с ожидаемыми.
# Запуск:  bash smoke_test.sh   (после build_all.sh)
# Результат — в smoke_log.txt; код выхода 0, если все проверки прошли.

cd "$(dirname "$0")" || exit 1
ROOT="$PWD"

if ! command -v dotnet >/dev/null 2>&1; then
    for d in "$HOME/.dotnet" "/usr/local/share/dotnet"; do
        [ -x "$d/dotnet" ] && export PATH="$d:$PATH" && break
    done
fi

LOG="$ROOT/smoke_log.txt"
: > "$LOG"
TMP="$(mktemp -d)"
export ASPNETCORE_ENVIRONMENT=Development
pass=0
fail=0
PIDS=()

ok()  { echo "OK    $1" | tee -a "$LOG"; pass=$((pass + 1)); }
bad() { echo "ОШИБКА $1" | tee -a "$LOG"; fail=$((fail + 1)); }

# запуск приложения из его папки (чтобы нашлись wwwroot и App_Data)
start() {   # папка порт
    echo "--- запуск $1 на порту $2" >> "$LOG"
    (cd "$ROOT/$1" && ASPNETCORE_URLS="http://localhost:$2" exec dotnet run --no-launch-profile >> "$LOG" 2>&1) &
    PIDS+=($!)
    for _ in $(seq 1 90); do
        curl -s -o /dev/null "http://localhost:$2/" && return 0
        sleep 1
    done
    bad "$1 не запустилось за 90 секунд"
    return 1
}

stop_all() {
    for p in "${PIDS[@]}"; do kill "$p" 2>/dev/null; done
    pkill -f "bin/Debug/net8.0/" 2>/dev/null
    PIDS=()
    sleep 1
}
trap 'stop_all; rm -rf "$TMP"' EXIT

# GET: код 200 и (необязательно) нужный текст в ответе
get() {   # описание адрес [ожидаемый_текст]
    local code
    code=$(curl -s -L -b "$TMP/jar" -c "$TMP/jar" -o "$TMP/body" -w "%{http_code}" "$2")
    if [ "$code" != "200" ]; then bad "$1 — HTTP $code ($2)"; return; fi
    if [ -n "$3" ] && ! grep -q -- "$3" "$TMP/body"; then bad "$1 — нет «$3» в ответе"; return; fi
    ok "$1"
}

# POST формы Razor с токеном защиты от подделки запросов.
# Токен берётся со страницы формы; пятый параметр — другой адрес отправки (если форма ведёт не туда же).
post_form() {   # описание адрес_формы данные ожидаемый_текст [адрес_отправки]
    local token code target="${5:-$2}"
    curl -s -b "$TMP/jar" -c "$TMP/jar" -o "$TMP/form" "$2"
    token=$(grep -o 'name="__RequestVerificationToken" type="hidden" value="[^"]*"' "$TMP/form" | head -1 | sed 's/.*value="//; s/"$//')
    code=$(curl -s -L -b "$TMP/jar" -c "$TMP/jar" -o "$TMP/body" -w "%{http_code}" \
        --data-urlencode "__RequestVerificationToken=$token" --data "$3" "$target")
    if [ "$code" != "200" ]; then bad "$1 — HTTP $code"; return; fi
    if [ -n "$4" ] && ! grep -q -- "$4" "$TMP/body"; then bad "$1 — нет «$4» в ответе"; return; fi
    ok "$1"
}

# POST без токена (API, SOAP)
post() {   # описание адрес ожидаемый_текст [доп. параметры curl...]
    local name="$1" url="$2" expect="$3" code
    shift 3
    code=$(curl -s -o "$TMP/body" -w "%{http_code}" "$@" "$url")
    if [ "$code" != "200" ]; then bad "$name — HTTP $code"; return; fi
    if [ -n "$expect" ] && ! grep -q -- "$expect" "$TMP/body"; then bad "$name — нет «$expect» в ответе"; return; fi
    ok "$name"
}

soap() {   # описание адрес операция ожидаемый_текст
    post "$1" "$2" "$4" -H "Content-Type: text/xml; charset=utf-8" \
        -H "SOAPAction: \"http://tempuri.org/IDateService/$3\"" \
        --data "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\"><soap:Body><$3 xmlns=\"http://tempuri.org/\" /></soap:Body></soap:Envelope>"
}

echo "Проверка запуска: $(date)" | tee -a "$LOG"

echo "== Консольные приложения" | tee -a "$LOG"
out=$(cd Часть_2/Ч2_ЛР_1_Диденко/QuadraticEquation && printf '1\n-3\n2\nn\n' | dotnet run 2>&1)
echo "$out" >> "$LOG"
echo "$out" | grep -q "x1 = 2" && echo "$out" | grep -q "x2 = 1" && ok "Ч2 ЛР1: x² − 3x + 2 = 0" || bad "Ч2 ЛР1: x² − 3x + 2 = 0"
out=$(cd Часть_2/Ч2_ЛР_6_Диденко/XmlSchemaValidator && dotnet run 2>&1)
echo "$out" >> "$LOG"
[ -n "$out" ] && ! echo "$out" | grep -q "Unhandled exception" && ok "Ч2 ЛР6: проверка XML по DTD и XSD" || bad "Ч2 ЛР6: проверка XML по DTD и XSD"
out=$(cd Часть_2/Ч2_ЛР_7_Диденко/XmlDomConsole && dotnet run 2>&1)
echo "$out" >> "$LOG"
[ -n "$out" ] && ! echo "$out" | grep -q "Unhandled exception" && ok "Ч2 ЛР7: обход XML DOM" || bad "Ч2 ЛР7: обход XML DOM"

echo "== Ч2 ЛР3" | tee -a "$LOG"
if start Часть_2/Ч2_ЛР_3_Диденко/ServerVariablesApp 5030; then
    get "ЛР3: главная" http://localhost:5030/
    get "ЛР3: серверные переменные" http://localhost:5030/ServerVariables "REQUEST_METHOD"
    get "ЛР3: окружение" http://localhost:5030/Environment
    get "ЛР3: сырой вывод" http://localhost:5030/servervariables-raw "GET"
fi
stop_all

echo "== Ч2 ЛР4" | tee -a "$LOG"
if start Часть_2/Ч2_ЛР_4_Диденко/PhoneValidationApp 5040; then
    get "ЛР4: проверка телефона" http://localhost:5040/
    get "ЛР4: серверные элементы" http://localhost:5040/Controls
    get "ЛР4: jQuery Validation" http://localhost:5040/lib/jquery-validation/dist/jquery.validate.min.js
fi
stop_all

echo "== Ч2 ЛР5" | tee -a "$LOG"
if start Часть_2/Ч2_ЛР_5_Диденко/ExamDataApp 5050; then
    get "ЛР5: таблица (GridView)" http://localhost:5050/ "<table"
    get "ЛР5: сортировка и страница 2" "http://localhost:5050/?Sort=Id&Desc=true&p=2"
    get "ЛР5: карточки (DataList)" http://localhost:5050/DataList
fi
stop_all

echo "== Ч2 ЛР8" | tee -a "$LOG"
if start Часть_2/Ч2_ЛР_8_Диденко/XsltDemo 5080; then
    get "ЛР8: XML со ссылкой на XSL" http://localhost:5080/gradeReport.xml "xml-stylesheet"
    get "ЛР8: преобразование на сервере" http://localhost:5080/server-transform "<table"
    get "ЛР8: страница с JavaScript" http://localhost:5080/transform_js.html
fi
stop_all

echo "== Ч2 ЛР9" | tee -a "$LOG"
if start Часть_2/Ч2_ЛР_9_Диденко/DateWebService 5090; then
    get "ЛР9: тестовая страница" http://localhost:5090/
    get "ЛР9: WSDL DateService" "http://localhost:5090/DateService.asmx?wsdl" "GetDayOfYear"
    get "ЛР9: WSDL CalcService" "http://localhost:5090/CalcService.asmx?wsdl" "definitions"
    soap "ЛР9: SOAP GetDayOfMonth" http://localhost:5090/DateService.asmx GetDayOfMonth "GetDayOfMonthResult>$(date +%-d)<"
    soap "ЛР9: SOAP GetDayOfWeek" http://localhost:5090/DateService.asmx GetDayOfWeek "$(LC_ALL=C date +%A)"
fi
stop_all

echo "== Ч2 ЛР10" | tee -a "$LOG"
if start Часть_2/Ч2_ЛР_10_Диденко/DateWebService 5090 && start Часть_2/Ч2_ЛР_10_Диденко/DateClientWeb 5100; then
    get "ЛР10: клиент — главная" http://localhost:5100/
    post_form "ЛР10: клиент вызывает службу (255 → ff)" http://localhost:5100/Calc "Operand=255&NumBase=16" 'class="ok">ff<'
fi
stop_all

echo "== Ч2 ЛР11" | tee -a "$LOG"
if start Часть_2/Ч2_ЛР_11_Диденко/RssApp 5110; then
    get "ЛР11: RSS из страниц сайта" http://localhost:5110/rss.xml "<item>"
    get "ЛР11: RSS из файла" http://localhost:5110/rss-from-file.xml "<item>"
    get "ЛР11: RSS-ридер" http://localhost:5110/Reader
fi
stop_all

echo "== Ч2 ЛР12" | tee -a "$LOG"
if start Часть_2/Ч2_ЛР_12_Диденко/AjaxApp 5120; then
    get "ЛР12: подсказки" http://localhost:5120/
    get "ЛР12: AJAX-подсказка" "http://localhost:5120/api/hint?q=%D0%A2" ""
    get "ЛР12: AJAX-калькулятор 2+3" "http://localhost:5120/api/calc?a=2&b=3&op=add" "5"
    get "ЛР12: деление на ноль" "http://localhost:5120/api/calc?a=1&b=0&op=div" ""
fi
stop_all

echo "== Ч2 ЛР13" | tee -a "$LOG"
if start Часть_2/Ч2_ЛР_13_Диденко/AjaxXmlApp 5130; then
    get "ЛР13: страница" http://localhost:5130/
    post "ЛР13: ответ в XML (6×7)" http://localhost:5130/api/calc.xml "<value>42</value>" --data "a=6&b=7&op=mul"
    get "ЛР13: история в XML" http://localhost:5130/api/history.xml "42"
    post "ЛР13: ответ в JSON" http://localhost:5130/api/calc.json '"ok":true' --data "a=6&b=7&op=mul"
fi
stop_all

echo "== Проект AutoRent" | tee -a "$LOG"
rm -f Проект/AutoRent/App_Data/autorent.db*
plus() { date -v+"$1"d +%Y-%m-%d 2>/dev/null || date -d "+$1 days" +%Y-%m-%d; }
S=$(plus 30); E=$(plus 33)
# страница не должна содержать текст
get_not() {   # описание адрес текст
    curl -s -b "$TMP/jar" -c "$TMP/jar" -o "$TMP/body" "$2"
    grep -q -- "$3" "$TMP/body" && bad "$1 — в ответе есть «$3»" || ok "$1"
}
if start Проект/AutoRent 5200; then
    B=http://localhost:5200
    get "AutoRent: главная" $B/ "AutoRent"
    get "AutoRent: /health — приложение и база данных" $B/health '"status":"ok"'
    get "AutoRent: каталог" $B/Cars
    get "AutoRent: фильтр по датам" "$B/Cars?Start=$S&End=$E&Sort=price"
    get "AutoRent: карточка автомобиля" "$B/Cars/Details/5?start=$S&end=$E"
    get "AutoRent: расчёт цены (AJAX)" "$B/Cars/Quote?id=5&start=$S&end=$E&services=1" "total"
    code=$(curl -s -o /dev/null -w "%{http_code}" $B/Cars/Details/999)
    [ "$code" = "404" ] && ok "AutoRent: 404 для несуществующей машины" || bad "AutoRent: несуществующая машина — HTTP $code"

    # справочники: марки, пункты выдачи, скидки, обслуживание
    get "AutoRent: фильтр по марке Toyota (Brands)" "$B/Cars?BrandId=10" "Camry"
    get_not "AutoRent: в фильтре по марке нет чужих марок" "$B/Cars?BrandId=10" "Solaris"
    get "AutoRent: условия — пункты выдачи из Branches" $B/Home/Terms "Аэропорт Шереметьево"
    grep -q "скидка 20 %" "$TMP/body" && ok "AutoRent: условия — скидки из DiscountRules" || bad "AutoRent: условия — нет скидок из DiscountRules"
    T1=$(plus 1); T2=$(plus 2)
    get "AutoRent: автомобиль на ТО не бронируется (Maintenance)" "$B/Cars/Quote?id=3&start=$T1&end=$T2" '"available":false'
    get_not "AutoRent: автомобиль на ТО скрыт в каталоге на эти даты" "$B/Cars?Start=$T1&End=$T2" "Vesta"

    F="$B/Booking/Create?carId=5&start=$S&end=$E"
    BR="Form.PickupBranchId=1&Form.ReturnBranchId=2"
    post_form "AutoRent: неверные телефон и e-mail не принимаются" "$F" \
        "Form.CarId=5&Form.Start=$S&Form.End=$E&$BR&Form.FullName=Тестов+Тест&Form.Phone=123&Form.Email=bad&Form.DriverLicense=7712345678&Form.AcceptTerms=true" \
        'field-validation-error[^>]*>Неверный формат e-mail'
    grep -q 'field-validation-error[^>]*>Формат: ' "$TMP/body" && ok "AutoRent: подсказка под полем телефона" || bad "AutoRent: нет подсказки под полем телефона"
    post_form "AutoRent: дата возврата раньше даты получения" "$F" \
        "Form.CarId=5&Form.Start=$E&Form.End=$S&$BR&Form.FullName=Тестов+Тест&Form.Phone=%2B79990001122&Form.Email=test%40example.ru&Form.DriverLicense=7712345678&Form.AcceptTerms=true" \
        'field-validation-error[^>]*>Дата возврата должна быть позже'
    post_form "AutoRent: несуществующий пункт выдачи не принимается" "$F" \
        "Form.CarId=5&Form.Start=$S&Form.End=$E&Form.PickupBranchId=99&Form.ReturnBranchId=1&Form.FullName=Тестов+Тест&Form.Phone=%2B79990001122&Form.Email=test%40example.ru&Form.DriverLicense=7712345678&Form.AcceptTerms=true" \
        'field-validation-error[^>]*>Выберите пункт получения'
    post_form "AutoRent: оформление брони" "$F" \
        "Form.CarId=5&Form.Start=$S&Form.End=$E&$BR&Form.FullName=Тестов+Тест+Тестович&Form.Phone=%2B79990001122&Form.Email=test%40example.ru&Form.DriverLicense=7712345678&Form.ServiceIds=1&Form.AcceptTerms=true" "AR-"
    bcode=$(grep -o 'AR-[A-Z0-9]\{6\}' "$TMP/body" | head -1)
    # Post/Redirect/Get: после отправки формы браузер оказывается на странице подтверждения
    grep -q "Бронирование оформлено" "$TMP/body" && ok "AutoRent: после брони — переход на подтверждение (PRG)" || bad "AutoRent: нет перехода на подтверждение"
    grep -q "Аэропорт Шереметьево" "$TMP/body" && ok "AutoRent: в брони сохранён пункт возврата" || bad "AutoRent: нет пункта возврата в брони"
    [ -n "$bcode" ] && get "AutoRent: поиск брони $bcode" "$B/Booking/Lookup?code=$bcode&phone=%2B79990001122" "$bcode"
    get "AutoRent: расчёт показывает, что даты заняты" "$B/Cars/Quote?id=5&start=$S&end=$E" '"available":false'
    post_form "AutoRent: занятые даты не бронируются повторно" "$F" \
        "Form.CarId=5&Form.Start=$S&Form.End=$E&$BR&Form.FullName=Другой+Клиент+Тест&Form.Phone=%2B79990003344&Form.Email=other%40example.ru&Form.DriverLicense=7712345679&Form.AcceptTerms=true" "уже забронирован"
    post_form "AutoRent: отмена брони клиентом" "$B/Booking/Lookup?code=$bcode&phone=%2B79990001122" \
        "code=$bcode&phone=%2B79990001122" "Отменена" "$B/Booking/Cancel"
    get "AutoRent: после отмены автомобиль снова свободен" "$B/Cars/Quote?id=5&start=$S&end=$E" '"available":true'
    get "AutoRent: SQL-инъекция в поиске безвредна" "$B/Cars?Search=%27%20OR%201%3D1%20--" "Найдено: 0"

    # панель управления: вход по таблице Employees (пароль — хэш PBKDF2)
    rm -f "$TMP/jar"
    code=$(curl -s -o /dev/null -w "%{http_code}" $B/Admin)
    [ "$code" = "302" ] && ok "AutoRent: админка закрыта без входа" || bad "AutoRent: админка без входа — HTTP $code"
    PASS=$(grep -o '"Password": *"[^"]*"' Проект/AutoRent/appsettings.Development.json | sed 's/.*: *"//; s/"$//')
    post_form "AutoRent: неверный пароль не принимается" $B/Account/Login "Login=admin&Password=wrong-password" "Неверный логин или пароль"
    post_form "AutoRent: вход администратора" $B/Account/Login "Login=admin&Password=$PASS" "Сводка"
    get "AutoRent: админ — бронирования" $B/Admin/Bookings "$bcode"
    bid=$(curl -s -b "$TMP/jar" "$B/Admin/Bookings?q=$bcode" | grep -o 'BookingDetails/[0-9]*' | head -1 | cut -d/ -f2)
    get "AutoRent: журнал — отмена записана как действие клиента" "$B/Admin/BookingDetails/$bid" "Отменено клиентом на сайте"
    did=$(curl -s -b "$TMP/jar" "$B/Admin/Bookings?q=AR-DEMO04" | grep -o 'BookingDetails/[0-9]*' | head -1 | cut -d/ -f2)
    post_form "AutoRent: недопустимый переход статуса отклонён" "$B/Admin/BookingDetails/$did" \
        "id=$did&status=Завершена" "недопустим" $B/Admin/SetStatus
    post_form "AutoRent: смена статуса записана в журнал" "$B/Admin/BookingDetails/$did" \
        "id=$did&status=Подтверждена&comment=Проверка+журнала" "Проверка журнала" $B/Admin/SetStatus
    post_form "AutoRent: класс с автомобилями не удаляется" $B/Admin/Cars "id=1" "Нельзя удалить класс" $B/Admin/CategoryDelete
    post_form "AutoRent: марка с автомобилями не удаляется" $B/Admin/Cars "id=10" "Нельзя удалить марку" $B/Admin/BrandDelete
    post_form "AutoRent: новая марка добавляется" $B/Admin/Cars "name=Geely&country=Китай" "Geely" $B/Admin/BrandAdd
    get "AutoRent: админ — автопарк" $B/Admin/Cars
    get "AutoRent: админ — клиенты" $B/Admin/Clients
    get "AutoRent: админ — форма автомобиля" $B/Admin/CarEdit/5
    get "AutoRent: админ — обслуживание" $B/Admin/Maintenance "Плановое ТО"
    post_form "AutoRent: ТО на даты брони не ставится" $B/Admin/Maintenance \
        "Form.CarId=14&Form.Start=$(plus 7)&Form.End=$(plus 8)&Form.Kind=Ремонт&Form.Comment=" "AR-DEMO04" $B/Admin/MaintenanceAdd
    post_form "AutoRent: постановка на ТО" $B/Admin/Maintenance \
        "Form.CarId=5&Form.Start=$S&Form.End=$E&Form.Kind=Шиномонтаж&Form.Comment=Проверка" "поставлен на обслуживание" $B/Admin/MaintenanceAdd
    get "AutoRent: после постановки на ТО даты заняты" "$B/Cars/Quote?id=5&start=$S&end=$E" '"available":false'
    get "AutoRent: админ — справочники" $B/Admin/Directories "Аэропорт Внуково"
    post_form "AutoRent: новое правило скидки" $B/Admin/Directories "minDays=14&percent=15" "Правило скидки сохранено" $B/Admin/DiscountSave
    get "AutoRent: расчёт учитывает новую скидку" "$B/Cars/Quote?id=1&start=$(plus 40)&end=$(plus 54)" '"discountPercent":15'
    get "AutoRent: админ — сотрудники" $B/Admin/Employees "admin"
    post_form "AutoRent: добавление менеджера" $B/Admin/Employees \
        "Form.FullName=Сидорова+Мария+Петровна&Form.Login=manager1&Form.Role=Менеджер&Form.Password=Manager-2026" "Сидорова Мария" $B/Admin/EmployeeAdd
    post_form "AutoRent: логин сотрудника уникален" $B/Admin/Employees \
        "Form.FullName=Другой+Сотрудник&Form.Login=manager1&Form.Role=Менеджер&Form.Password=Manager-2026" "Этот логин уже занят" $B/Admin/EmployeeAdd

    # роль «Менеджер»: нет доступа к сотрудникам и тарифам
    rm -f "$TMP/jar"
    post_form "AutoRent: вход менеджера" $B/Account/Login "Login=manager1&Password=Manager-2026" "Сводка"
    code=$(curl -s -L -b "$TMP/jar" -c "$TMP/jar" -o "$TMP/body" -w "%{http_code}" $B/Admin/Employees)
    [ "$code" = "403" ] && grep -q "Недостаточно прав" "$TMP/body" && ok "AutoRent: менеджеру закрыт раздел «Сотрудники» (403)" || bad "AutoRent: раздел «Сотрудники» для менеджера — HTTP $code"
    get "AutoRent: менеджеру доступно обслуживание" $B/Admin/Maintenance "Плановое ТО"
fi
stop_all

echo "" | tee -a "$LOG"
echo "Проверок пройдено: $pass, с ошибками: $fail" | tee -a "$LOG"
[ $fail -eq 0 ]
