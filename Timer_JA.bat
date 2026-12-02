@echo off
chcp 65001 > nul
title PC Power Timer (JA)

set "STATE_FILE=%TEMP%\pc_timer_state.txt"
set "COLOR_FILE=%TEMP%\pc_timer_color.txt"

set "CUR_COLOR=0B"
if exist "%COLOR_FILE%" set /p CUR_COLOR=<"%COLOR_FILE%"
color %CUR_COLOR%

set "ACTION=SHUTDOWN"
set "ACT_NAME=シャットダウン"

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

for /f "delims=" %%i in ('powershell -NoProfile -Command "(Get-Date).AddSeconds(%REM_SEC%).ToString('HH:mm:ss  [yyyy/MM/dd]')"') do set "ACTIVE_INFO=%%i"
goto DRAW_MENU

:CLEAR_STATE
del "%STATE_FILE%" >nul 2>&1
set "ACTIVE_INFO="

:DRAW_MENU
cls
echo ===========================================================
echo                  PC 電源タイマー PRO
echo ===========================================================
echo   現在の動作: [%ACT_NAME%]
if defined ACTIVE_INFO (
    echo -----------------------------------------------------------
    echo   [!] タイマー作動中: %SAVED_ACT% @ %ACTIVE_INFO%
    echo   [R] カウントダウン画面に戻る
)
echo -----------------------------------------------------------
echo.
echo   クイック選択:
echo   [1] 5 分                    [5] 2 時間 (120 分)
echo   [2] 10 分                   [6] 3 時間 (180 分)
echo   [3] 30 分                   [7] 4 時間 (240 分)
echo   [4] 1 時間 (60 分)          [8] 5 時間 (300 分)
echo.
echo   その他・設定:
echo   [9] 時刻を指定 (HH:MM)
echo   [M] カスタム時間 (分 / 秒)
echo   [A] 動作を変更 (シャットダウン / 再起動 / スリープ / BIOS)
echo   [C] 文字色を変更
echo   [0] 作動中のタイマーを解除
echo.
echo ===========================================================

set "choice="
set /p "choice=選択してください: "

if not defined choice (
    echo 動作を選択してください！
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
    echo 作動中のタイマーを解除しました！
    timeout /t 2 >nul
    goto MENU
)
echo 無効な入力です！リストから選択してください。
timeout /t 2 >nul
goto MENU

:CHANGE_ACTION
if "%ACTION%"=="SHUTDOWN" (
    set "ACTION=RESTART"
    set "ACT_NAME=再起動"
    goto MENU
)
if "%ACTION%"=="RESTART" (
    set "ACTION=SLEEP"
    set "ACT_NAME=スリープ"
    goto MENU
)
if "%ACTION%"=="SLEEP" (
    set "ACTION=BIOS"
    set "ACT_NAME=BIOS で再起動"
    goto MENU
)
set "ACTION=SHUTDOWN"
set "ACT_NAME=シャットダウン"
goto MENU

:CHANGE_COLOR
cls
echo ===========================================================
echo                     文字色の選択
echo ===========================================================
echo   [1] シアン (デフォルト)
echo   [2] グリーン
echo   [3] イエロー
echo   [4] ホワイト
echo   [5] マゼンタ
echo   [6] レッド
echo   [0] メインメニューに戻る
echo ===========================================================
set "col="
set /p "col=色を選択: "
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
echo                     時間換算の例
echo ===========================================================
echo   1 分  = 60 秒      ^|   15 分 = 900 秒
echo   5 分  = 300 秒     ^|   30 分 = 1800 秒
echo   10 分 = 600 秒     ^|   1 時間 = 3600 秒
echo -----------------------------------------------------------
echo   [0] メインメニューに戻る
echo ===========================================================
echo.
set "unit="
set /p "unit=単位を選択: [M] 分 または [S] 秒 (0 で戻る): "
if not defined unit goto CUSTOM_TIME
set "unit=%unit: =%"
if "%unit%"=="0" goto MENU

set "val="
set /p "val=数値を入力 (0 で戻る): "
if not defined val goto CUSTOM_TIME
set "val=%val: =%"
if "%val%"=="0" goto MENU

set /a SEC=0
if /i "%unit%"=="S" (
    set /a SEC=%val% 2>nul
) else if /i "%unit%"=="M" (
    set /a SEC=%val%*60 2>nul
) else (
    echo エラー：M ^(分^) または S ^(秒^) を入力してください！
    timeout /t 2 >nul
    goto CUSTOM_TIME
)

if %SEC% LEQ 0 (
    echo エラー：0より大きい値を入力してください！
    timeout /t 2 >nul
    goto CUSTOM_TIME
)
goto START_TIMER

:EXACT_TIME
cls
echo ===========================================================
echo   現在のPC時刻: %TIME:~0,5%
echo   [0] メインメニューに戻る
echo ===========================================================
echo.
set "SEC="
set "target="
set /p "target=実行時刻を入力 (HH:MM, 例: 23:45): "
if not defined target goto EXACT_TIME
if "%target%"=="0" goto MENU

for /f "delims=" %%i in ('powershell -NoProfile -Command "$t=[DateTime]::ParseExact('%target%','H:mm',$null); if($t -le (Get-Date)){$t=$t.AddDays(1)}; [int]($t-(Get-Date)).TotalSeconds"') do set "SEC=%%i"
if not defined SEC (
    echo 時刻の形式エラー！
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
for /f "delims=" %%i in ('powershell -NoProfile -Command "(Get-Date).AddSeconds(%SEC%).ToString('HH:mm:ss  [yyyy/MM/dd]')"') do set "END_TIME=%%i"

cls
echo ===========================================================
echo   タイマー作動中！
echo   解除するにはメニューを開いて [0] を押してください。
echo   (ウィンドウを閉じてもシステムタイマーは継続します)
echo ===========================================================
echo   動作         : %ACT_NAME%
echo   実行予定時刻 : %END_TIME%
echo -----------------------------------------------------------
echo.

set "NOTIF5=0"
set "NOTIF1=0"

:LOOP
if %SEC% LEQ 0 goto EXECUTE

if %SEC% LEQ 300 if "%NOTIF5%"=="0" (
    set "NOTIF5=1"
    start /b powershell -NoProfile -Command "Add-Type -AssemblyName System.Windows.Forms; $n=New-Object System.Windows.Forms.NotifyIcon; $n.Icon=[System.Drawing.SystemIcons]::Warning; $n.Visible=$true; $n.ShowBalloonTip(5000,'PC電源タイマー','実行まで残り 5 分です！','Warning')"
)

if %SEC% LEQ 60 if "%NOTIF1%"=="0" (
    set "NOTIF1=1"
    start /b powershell -NoProfile -Command "Add-Type -AssemblyName System.Windows.Forms; $n=New-Object System.Windows.Forms.NotifyIcon; $n.Icon=[System.Drawing.SystemIcons]::Warning; $n.Visible=$true; $n.ShowBalloonTip(5000,'PC電源タイマー','警告！実行まで残り 1 分です！','Warning')"
)

set /a H=SEC/3600
set /a M=(SEC%%3600)/60
set /a S=SEC%%60
if %H% LSS 10 set "H=0%H%"
if %M% LSS 10 set "M=0%M%"
if %S% LSS 10 set "S=0%S%"

<nul set /p "=  残り時間: %H%:%M%:%S%   "
echo.
powershell -NoProfile -Command "[Console]::SetCursorPosition(0, [Console]::CursorTop - 1)" >nul 2>&1
timeout /t 1 /nobreak >nul
set /a SEC-=1
goto LOOP

:EXECUTE
del "%STATE_FILE%" >nul 2>&1
echo.
echo.
echo 動作を実行中...
if "%ACTION%"=="SLEEP" powershell -NoProfile -Command "Add-Type -AssemblyName System.Windows.Forms; [System.Windows.Forms.Application]::SetSuspendState('Suspend', $false, $false)"
if "%ACTION%"=="BIOS" shutdown /r /fw /t 0
exit
