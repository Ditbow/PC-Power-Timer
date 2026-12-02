@echo off
chcp 65001 > nul
title Таймер питания ПК

set "STATE_FILE=%TEMP%\pc_timer_state.txt"
set "COLOR_FILE=%TEMP%\pc_timer_color.txt"

set "CUR_COLOR=0B"
if exist "%COLOR_FILE%" set /p CUR_COLOR=<"%COLOR_FILE%"
color %CUR_COLOR%

set "ACTION=SHUTDOWN"
set "ACT_NAME=Выключение ПК"

:MENU
set "ACTIVE_INFO="
set "SAVED_END="
set "SAVED_CODE="
set "SAVED_ACT="
set "REM_SEC="

if not exist "%STATE_FILE%" goto DRAW_MENU

for /f "tokens=1,2,3 delims=;" %%a in ('type "%STATE_FILE%"') do (
    set "SAVED_END=%%a"
    set "SAVED_CODE=%%b"
    set "SAVED_ACT=%%c"
)

if defined SAVED_END (
    for /f "delims=" %%i in ('powershell -NoProfile -Command "$now=[int][double]::Parse((Get-Date -UFormat %%s)); $diff=%SAVED_END% - $now; if($diff -gt 0){ $diff } else { 0 }"') do set "REM_SEC=%%i"
)

if not defined REM_SEC goto CLEAR_STATE
if %REM_SEC% LEQ 0 goto CLEAR_STATE

for /f "delims=" %%i in ('powershell -NoProfile -Command "(Get-Date).AddSeconds(%REM_SEC%).ToString('HH:mm:ss  [dd.MM.yyyy]')"') do set "ACTIVE_INFO=%%i"
goto DRAW_MENU

:CLEAR_STATE
del "%STATE_FILE%" >nul 2>&1
set "ACTIVE_INFO="

:DRAW_MENU
cls
echo ===========================================================
echo              ТАЙМЕР УПРАВЛЕНИЯ ПИТАНИЕМ ПК
echo ===========================================================
echo   Текущее действие: [%ACT_NAME%]
if defined ACTIVE_INFO (
    echo -----------------------------------------------------------
    echo   [!] ТАЙМЕР АКТИВЕН: %SAVED_ACT% в %ACTIVE_INFO%
    echo   [R] Вернуться к экрану обратного отсчета
)
echo -----------------------------------------------------------
echo.
echo   БЫСТРЫЙ ВЫБОР:
echo   [1] 5 минут                 [5] 2 часа (120 мин)
echo   [2] 10 минут                [6] 3 часа (180 мин)
echo   [3] 30 минут                [7] 4 часа (240 мин)
echo   [4] 1 час (60 мин)          [8] 5 часов (300 мин)
echo.
echo   ДОПОЛНИТЕЛЬНО И НАСТРОЙКИ:
echo   [9] Ввести точное время (ЧЧ:ММ)
echo   [M] Ввести свое время (минуты / секунды)
echo   [A] Сменить действие (Выкл / Рестарт / Сон / BIOS)
echo   [C] Сменить цвет текста
echo   [0] ОТМЕНИТЬ активный таймер
echo.
echo ===========================================================

set "choice="
set /p "choice=Ваш выбор: "

if not defined choice (
    echo Выберите действие!
    timeout /t 1 >nul
    goto MENU
)

if /i "%choice%"=="R" if defined ACTIVE_INFO goto RESUME_TIMER
if "%choice%"=="1" set /a SEC=300 & goto START_TIMER
if "%choice%"=="2" set /a SEC=600 & goto START_TIMER
if "%choice%"=="3" set /a SEC=1800 & goto START_TIMER
if "%choice%"=="4" set /a SEC=3600 & goto START_TIMER
if "%choice%"=="5" set /a SEC=7200 & goto START_TIMER
if "%choice%"=="6" set /a SEC=10800 & goto START_TIMER
if "%choice%"=="7" set /a SEC=14400 & goto START_TIMER
if "%choice%"=="8" set /a SEC=18000 & goto START_TIMER
if "%choice%"=="9" goto EXACT_TIME
if /i "%choice%"=="M" goto CUSTOM_TIME
if /i "%choice%"=="A" goto CHANGE_ACTION
if /i "%choice%"=="C" goto CHANGE_COLOR
if "%choice%"=="0" (
    shutdown -a >nul 2>&1
    del "%STATE_FILE%" >nul 2>&1
    echo Активный таймер отменен!
    timeout /t 2 >nul
    goto MENU
)
echo Неверный ввод! Выберите действие из списка.
timeout /t 2 >nul
goto MENU

:CHANGE_ACTION
if "%ACTION%"=="SHUTDOWN" (
    set "ACTION=RESTART"
    set "ACT_NAME=Перезагрузка ПК"
    goto MENU
)
if "%ACTION%"=="RESTART" (
    set "ACTION=SLEEP"
    set "ACT_NAME=Спящий режим"
    goto MENU
)
if "%ACTION%"=="SLEEP" (
    set "ACTION=BIOS"
    set "ACT_NAME=Перезагрузка в BIOS"
    goto MENU
)
set "ACTION=SHUTDOWN"
set "ACT_NAME=Выключение ПК"
goto MENU

:CHANGE_COLOR
cls
echo ===========================================================
echo                     ВЫБОР ЦВЕТА ТЕКСТА
echo ===========================================================
echo   [1] Голубой (по умолчанию)
echo   [2] Зеленый (Матрица)
echo   [3] Желтый
echo   [4] Белый
echo   [5] Фиолетовый
echo   [6] Красный
echo   [0] Назад в главное меню
echo ===========================================================
set "col="
set /p "col=Выберите цвет: "
if not defined col goto CHANGE_COLOR
if "%col%"=="0" goto MENU
if "%col%"=="1" set "CUR_COLOR=0B"
if "%col%"=="2" set "CUR_COLOR=0A"
if "%col%"=="3" set "CUR_COLOR=0E"
if "%col%"=="4" set "CUR_COLOR=0F"
if "%col%"=="5" set "CUR_COLOR=0D"
if "%col%"=="6" set "CUR_COLOR=0C"
color %CUR_COLOR%
echo %CUR_COLOR%>"%COLOR_FILE%"
goto MENU

:CUSTOM_TIME
cls
echo ===========================================================
echo                   ШПАРГАЛКА ПО ВРЕМЕНИ
echo ===========================================================
echo   1 мин  = 60 сек      ^|   15 мин = 900 сек
echo   5 мин  = 300 сек     ^|   30 мин = 1800 сек
echo   10 мин = 600 сек     ^|   1 час  = 3600 сек
echo -----------------------------------------------------------
echo   [0] Назад в главное меню
echo ===========================================================
echo.
set "unit="
set /p "unit=Ввести в [M] минутах или [S] секундах (или 0 для выхода): "
if not defined unit goto CUSTOM_TIME
set "unit=%unit: =%"
if "%unit%"=="0" goto MENU

set "val="
set /p "val=Введите число (или 0 для выхода): "
if not defined val goto CUSTOM_TIME
set "val=%val: =%"
if "%val%"=="0" goto MENU

set /a SEC=0
if /i "%unit%"=="S" (
    set /a SEC=%val% 2>nul
) else if /i "%unit%"=="M" (
    set /a SEC=%val%*60 2>nul
) else (
    echo Ошибка: выберите M ^(минуты^) или S ^(секунды^)!
    timeout /t 2 >nul
    goto CUSTOM_TIME
)

if %SEC% LEQ 0 (
    echo Ошибка: введите положительное число!
    timeout /t 2 >nul
    goto CUSTOM_TIME
)
goto START_TIMER

:EXACT_TIME
cls
echo ===========================================================
echo   Текущее время: %TIME:~0,5%
echo   [0] Назад в главное меню
echo ===========================================================
echo.
set "SEC="
set "target="
set /p "target=Введите время срабатывания (ЧЧ:ММ, например 23:45): "
if not defined target goto EXACT_TIME
if "%target%"=="0" goto MENU

for /f "delims=" %%i in ('powershell -NoProfile -Command "$t=[DateTime]::ParseExact('%target%','H:mm',$null); if($t -le (Get-Date)){$t=$t.AddDays(1)}; [int]($t-(Get-Date)).TotalSeconds"') do set "SEC=%%i"
if not defined SEC (
    echo Ошибка формата времени!
    timeout /t 2 >nul
    goto EXACT_TIME
)
goto START_TIMER

:RESUME_TIMER
set "SEC=%REM_SEC%"
set "ACTION=%SAVED_CODE%"
set "ACT_NAME=%SAVED_ACT%"
goto SHOW_COUNTDOWN

:START_TIMER
shutdown -a >nul 2>&1
if "%ACTION%"=="SHUTDOWN" shutdown -s -t %SEC% >nul 2>&1
if "%ACTION%"=="RESTART" shutdown -r -t %SEC% >nul 2>&1

for /f "delims=" %%i in ('powershell -NoProfile -Command "[int][double]::Parse((Get-Date -UFormat %%s)) + %SEC%"') do set "END_UNIX=%%i"
echo %END_UNIX%;%ACTION%;%ACT_NAME%>"%STATE_FILE%"

:SHOW_COUNTDOWN
for /f "delims=" %%i in ('powershell -NoProfile -Command "(Get-Date).AddSeconds(%SEC%).ToString('HH:mm:ss  [dd.MM.yyyy]')"') do set "END_TIME=%%i"

cls
echo ===========================================================
echo   ТАЙМЕР ЗАПУЩЕН!
echo   Для отмены таймера откройте меню и нажмите.
echo   (Окно можно закрыть — системный таймер продолжит работу)
echo ===========================================================
echo   Действие             : %ACT_NAME%
echo   Время срабатывания   : %END_TIME%
echo -----------------------------------------------------------
echo.

set "NOTIF5=0"
set "NOTIF1=0"

:LOOP
if %SEC% LEQ 0 goto EXECUTE

if %SEC% LEQ 300 if "%NOTIF5%"=="0" (
    set "NOTIF5=1"
    start /b powershell -NoProfile -Command "Add-Type -AssemblyName System.Windows.Forms; $n=New-Object System.Windows.Forms.NotifyIcon; $n.Icon=[System.Drawing.SystemIcons]::Warning; $n.Visible=$true; $n.ShowBalloonTip(5000,'Таймер ПК','Осталось 5 минут до выполнения действия!','Warning')"
)

if %SEC% LEQ 60 if "%NOTIF1%"=="0" (
    set "NOTIF1=1"
    start /b powershell -NoProfile -Command "Add-Type -AssemblyName System.Windows.Forms; $n=New-Object System.Windows.Forms.NotifyIcon; $n.Icon=[System.Drawing.SystemIcons]::Warning; $n.Visible=$true; $n.ShowBalloonTip(5000,'Таймер ПК','Внимание! Осталась 1 минута!','Warning')"
)

set /a H=SEC/3600
set /a M=(SEC%%3600)/60
set /a S=SEC%%60
if %H% LSS 10 set "H=0%H%"
if %M% LSS 10 set "M=0%M%"
if %S% LSS 10 set "S=0%S%"

<nul set /p "=  Осталось времени: %H%:%M%:%S%   "
echo.
powershell -NoProfile -Command "[Console]::SetCursorPosition(0, [Console]::CursorTop - 1)" >nul 2>&1
timeout /t 1 /nobreak >nul
set /a SEC-=1
goto LOOP

:EXECUTE
del "%STATE_FILE%" >nul 2>&1
echo.
echo.
echo Выполняю действие...
if "%ACTION%"=="SLEEP" powershell -NoProfile -Command "Add-Type -AssemblyName System.Windows.Forms; [System.Windows.Forms.Application]::SetSuspendState('Suspend', $false, $false)"
if "%ACTION%"=="BIOS" shutdown /r /fw /t 0
exit
