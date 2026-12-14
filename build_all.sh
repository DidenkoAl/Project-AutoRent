#!/bin/bash
# Сборка и тесты всех лабораторных по «Проектированию интернет-приложений 2».
# Запуск в Терминале:  bash ~/Downloads/ПИП2/build_all.sh
# Результат пишется в файл build_log.txt рядом со скриптом.

cd "$(dirname "$0")" || exit 1

# dotnet может быть установлен в домашнюю папку и не прописан в PATH
if ! command -v dotnet >/dev/null 2>&1; then
    for d in "$HOME/.dotnet" "/usr/local/share/dotnet" "/opt/homebrew/bin"; do
        if [ -x "$d/dotnet" ]; then export PATH="$d:$PATH"; break; fi
    done
fi
if ! command -v dotnet >/dev/null 2>&1; then
    echo "Не найден dotnet. Установите .NET 8 SDK: https://dotnet.microsoft.com/download" | tee build_log.txt
    exit 1
fi

LOG="$PWD/build_log.txt"
: > "$LOG"
echo "Сборка: $(date)" | tee -a "$LOG"
echo "dotnet SDK: $(dotnet --version)" | tee -a "$LOG"
echo "" | tee -a "$LOG"

ok=0
fail=0
while IFS= read -r proj; do
    echo "=== $proj" >> "$LOG"
    # ошибки компиляции пишутся и в лог, и на экран (на GitHub они станут аннотациями)
    dotnet build "$proj" -nologo -v q -clp:ErrorsOnly 2>&1 | tee -a "$LOG" | grep -E "error|ошибка"
    st=${PIPESTATUS[0]}
    if [ "$st" -eq 0 ]; then
        echo "OK    $proj" | tee -a "$LOG"
        ok=$((ok + 1))
    else
        echo "ОШИБКА $proj" | tee -a "$LOG"
        fail=$((fail + 1))
    fi
done < <(find Часть_1 Часть_2 Проект -name "*.csproj" -not -path "*/bin/*" -not -path "*/obj/*" 2>/dev/null | sort)

echo "" | tee -a "$LOG"
echo "Собрано: $ok, с ошибками: $fail" | tee -a "$LOG"

echo "" | tee -a "$LOG"
echo "=== Модульные тесты (ЛР 8, часть 1)" | tee -a "$LOG"
for sln in "Часть_1/Ч1_ЛР_8_Диденко/SolutionDemoBankAccount/SolutionDemoBankAccount.sln" \
           "Часть_1/Ч1_ЛР_8_Диденко/CarRentalSolution.sln"; do
    if [ -f "$sln" ]; then
        echo "--- $sln" >> "$LOG"
        dotnet test "$sln" -nologo -v q > test_out.tmp 2>&1
        code=$?
        grep -E "Passed!|Failed!|Пройден|Не пройден|error|Failed |Ошибка" test_out.tmp | tee -a "$LOG"
        rm -f test_out.tmp
        [ $code -ne 0 ] && fail=$((fail + 1))
    fi
done

echo ""
echo "Готово. Лог: $LOG"
[ $fail -eq 0 ]
