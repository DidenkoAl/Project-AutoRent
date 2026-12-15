#!/bin/bash
# Снимки экрана веб-приложения AutoRent для отчёта.
# Запуск:  bash ~/Downloads/ПИП2/Проект/screenshots.sh
# Нужен установленный Google Chrome (или Chromium / Edge / Brave).
# Скрипт запускает приложение, открывает страницы в Chrome без окна (headless)
# и сохраняет PNG в папку Проект/Скриншоты. Затем приложение останавливается.

cd "$(dirname "$0")/AutoRent" || exit 1
OUT="$(cd .. && pwd)/Скриншоты"
mkdir -p "$OUT"
LOG="$OUT/screenshots_log.txt"
: > "$LOG"

if ! command -v dotnet >/dev/null 2>&1; then
    for d in "$HOME/.dotnet" "/usr/local/share/dotnet"; do
        [ -x "$d/dotnet" ] && export PATH="$d:$PATH" && break
    done
fi

CHROME=""
for c in "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome" \
         "/Applications/Chromium.app/Contents/MacOS/Chromium" \
         "/Applications/Microsoft Edge.app/Contents/MacOS/Microsoft Edge" \
         "/Applications/Brave Browser.app/Contents/MacOS/Brave Browser" \
         "$HOME/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"; do
    [ -x "$c" ] && CHROME="$c" && break
done
# Linux (в том числе сборка на GitHub Actions)
if [ -z "$CHROME" ]; then
    for c in google-chrome google-chrome-stable chromium chromium-browser microsoft-edge; do
        command -v "$c" >/dev/null 2>&1 && CHROME="$(command -v "$c")" && break
    done
fi
if [ -z "$CHROME" ]; then
    echo "Не найден Chrome/Edge/Brave — установите Google Chrome." | tee -a "$LOG"
    exit 1
fi

PORT=5299
BASE="http://localhost:$PORT"
export ASPNETCORE_ENVIRONMENT=Development
export ASPNETCORE_URLS="$BASE"
export Admin__AllowDemoLogin=true

echo "Запуск приложения..." | tee -a "$LOG"
dotnet run --no-launch-profile >> "$LOG" 2>&1 &
APP_PID=$!
trap 'kill $APP_PID 2>/dev/null; pkill -f "net8.0/AutoRent" 2>/dev/null' EXIT

for i in $(seq 1 120); do
    curl -s -o /dev/null "$BASE/" && break
    sleep 1
done
if ! curl -s -o /dev/null "$BASE/"; then
    echo "Приложение не запустилось, см. $LOG" | tee -a "$LOG"
    exit 1
fi

PROFILE="$(mktemp -d)"
# русская локаль браузера: даты в полях ввода в формате ДД.ММ.ГГГГ
export LANG=ru_RU.UTF-8 LANGUAGE=ru_RU:ru
# дата через N дней (macOS: date -v, Linux: date -d)
plus() { date -v+"$1"d +%Y-%m-%d 2>/dev/null || date -d "+$1 days" +%Y-%m-%d; }
S1=$(plus 2)
E1=$(plus 9)
E2=$(plus 5)

shot() {   # имя  высота  адрес
    "$CHROME" --headless=new --disable-gpu ${CI:+--no-sandbox} --lang=ru-RU --accept-lang=ru-RU,ru --hide-scrollbars --no-first-run --no-default-browser-check \
        --user-data-dir="$PROFILE" --window-size=1440,"$2" --virtual-time-budget=4000 \
        --screenshot="$OUT/$1.png" "$BASE$3" >> "$LOG" 2>&1
    echo "  $1.png" | tee -a "$LOG"
}

echo "Снимки:" | tee -a "$LOG"
shot 01_Главная                1750 "/"
shot 02_Каталог                1500 "/Cars"
shot 03_Каталог_фильтр_даты    1100 "/Cars?CategoryId=4&Start=$S1&End=$E2&Sort=price"
shot 04_Карточка_автомобиля    1350 "/Cars/Details/5?start=$S1&end=$E1"
shot 05_Оформление_брони       1500 "/Booking/Create?carId=5&start=$S1&end=$E1&services=1&services=4"
shot 06_Подтверждение          1150 "/Booking/Success?code=AR-DEMO04"
shot 07_Мои_бронирования       1150 "/Booking/Lookup?code=AR-DEMO04&phone=%2B79161234567"
shot 08_Условия_аренды         1350 "/Home/Terms"
shot 09_Вход_администратора     700 "/Account/Login"
shot 16_Ошибка_404              800 "/Cars/Details/999"
# вход администратора (только локально) и страницы панели
"$CHROME" --headless=new --disable-gpu ${CI:+--no-sandbox} --no-first-run --user-data-dir="$PROFILE" --dump-dom "$BASE/Account/DemoLogin?returnUrl=/Admin" > /dev/null 2>> "$LOG"
shot 10_Админ_Сводка            950 "/Admin"
shot 11_Админ_Бронирования      950 "/Admin/Bookings"
shot 12_Админ_Бронь            1150 "/Admin/BookingDetails/1"
shot 13_Админ_Автопарк         2500 "/Admin/Cars"
shot 14_Админ_Форма_автомобиля 1050 "/Admin/CarEdit/5"
shot 15_Админ_Клиенты           700 "/Admin/Clients"
shot 17_Админ_Обслуживание       850 "/Admin/Maintenance"
shot 18_Админ_Справочники       1500 "/Admin/Directories"
shot 19_Админ_Сотрудники         700 "/Admin/Employees"

rm -rf "$PROFILE"
echo "Готово: $OUT" | tee -a "$LOG"
