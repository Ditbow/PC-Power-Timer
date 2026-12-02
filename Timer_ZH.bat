@echo off
chcp 65001 > nul
title PC Power Timer (ZH)

set "STATE_FILE=%TEMP%\pc_timer_state.txt"
set "COLOR_FILE=%TEMP%\pc_timer_color.txt"

set "CUR_COLOR=0B"
if exist "%COLOR_FILE%" set /p CUR_COLOR=<"%COLOR_FILE%"
color %CUR_COLOR%

set "ACTION=SHUTDOWN"
set "ACT_NAME=关闭电脑"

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

for /f "delims=" %%i in ('powershell -NoProfile -Command "(Get-Date).AddSeconds(%REM_SEC%).ToString('HH:mm:ss  [yyyy-MM-dd]')"') do set "ACTIVE_INFO=%%i"
goto DRAW_MENU

:CLEAR_STATE
del "%STATE_FILE%" >nul 2>&1
set "ACTIVE_INFO="

:DRAW_MENU
cls
echo ===========================================================
echo                  电脑电源定时器 PRO
echo ===========================================================
echo   当前操作: [%ACT_NAME%]
if defined ACTIVE_INFO (
    echo -----------------------------------------------------------
    echo   [!] 定时器运行中: %SAVED_ACT% @ %ACTIVE_INFO%
    echo   [R] 返回倒计时界面
)
echo -----------------------------------------------------------
echo.
echo   快速选择:
echo   [1] 5 分钟                  [5] 2 小时 (120 分钟)
echo   [2] 10 分钟                 [6] 3 小时 (180 分钟)
echo   [3] 30 分钟                 [7] 4 小时 (240 分钟)
echo   [4] 1 小时 (60 分钟)        [8] 5 小时 (300 分钟)
echo.
echo   更多与设置:
echo   [9] 输入准确时间 (HH:MM)
echo   [M] 自定义时间 (分钟 / 秒)
echo   [A] 更改操作 (关机 / 重启 / 睡眠 / BIOS)
echo   [C] 更改文字颜色
echo   [0] 取消当前定时器
echo.
echo ===========================================================

set "choice="
set /p "choice=请选择: "

if not defined choice (
    echo 请选择一个操作！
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
    echo 当前定时器已取消！
    timeout /t 2 >nul
    goto MENU
)
echo 输入无效！请从列表中选择操作。
timeout /t 2 >nul
goto MENU

:CHANGE_ACTION
if "%ACTION%"=="SHUTDOWN" (
    set "ACTION=RESTART"
    set "ACT_NAME=重启电脑"
    goto MENU
)
if "%ACTION%"=="RESTART" (
    set "ACTION=SLEEP"
    set "ACT_NAME=睡眠模式"
    goto MENU
)
if "%ACTION%"=="SLEEP" (
    set "ACTION=BIOS"
    set "ACT_NAME=重启进入 BIOS"
    goto MENU
)
set "ACTION=SHUTDOWN"
set "ACT_NAME=关闭电脑"
goto MENU

:CHANGE_COLOR
cls
echo ===========================================================
echo                     选择文字颜色
echo ===========================================================
echo   [1] 青色 (默认)
echo   [2] 绿色
echo   [3] 黄色
echo   [4] 白色
echo   [5] 紫色
echo   [6] 红色
echo   [0] 返回主菜单
echo ===========================================================
set "col="
set /p "col=请选择颜色: "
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
echo                     时间换算示例
echo ===========================================================
echo   1 分钟  = 60 秒      ^|   15 分钟 = 900 秒
echo   5 分钟  = 300 秒     ^|   30 分钟 = 1800 秒
echo   10 分钟 = 600 秒     ^|   1 小时  = 3600 秒
echo -----------------------------------------------------------
echo   [0] 返回主菜单
echo ===========================================================
echo.
set "unit="
set /p "unit=输入单位: [M] 分钟 或 [S] 秒 (输入 0 返回): "
if not defined unit goto CUSTOM_TIME
set "unit=%unit: =%"
if "%unit%"=="0" goto MENU

set "val="
set /p "val=请输入数字 (输入 0 返回): "
if not defined val goto CUSTOM_TIME
set "val=%val: =%"
if "%val%"=="0" goto MENU

set /a SEC=0
if /i "%unit%"=="S" (
    set /a SEC=%val% 2>nul
) else if /i "%unit%"=="M" (
    set /a SEC=%val%*60 2>nul
) else (
    echo 错误：请输入 M ^(分钟^) 或 S ^(秒^)！
    timeout /t 2 >nul
    goto CUSTOM_TIME
)

if %SEC% LEQ 0 (
    echo 错误：请输入大于 0 的数字！
    timeout /t 2 >nul
    goto CUSTOM_TIME
)
goto START_TIMER

:EXACT_TIME
cls
echo ===========================================================
echo   当前电脑时间: %TIME:~0,5%
echo   [0] 返回主菜单
echo ===========================================================
echo.
set "SEC="
set "target="
set /p "target=输入目标时间 (HH:MM, 例如 23:45): "
if not defined target goto EXACT_TIME
if "%target%"=="0" goto MENU

for /f "delims=" %%i in ('powershell -NoProfile -Command "$t=[DateTime]::ParseExact('%target%','H:mm',$null); if($t -le (Get-Date)){$t=$t.AddDays(1)}; [int]($t-(Get-Date)).TotalSeconds"') do set "SEC=%%i"
if not defined SEC (
    echo 时间格式错误！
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
for /f "delims=" %%i in ('powershell -NoProfile -Command "(Get-Date).AddSeconds(%SEC%).ToString('HH:mm:ss  [yyyy-MM-dd]')"') do set "END_TIME=%%i"

cls
echo ===========================================================
echo   定时器运行中！
echo   如需取消，请打开菜单并按。
echo   (关闭此窗口后系统定时器仍将继续运行)
echo ===========================================================
echo   当前操作     : %ACT_NAME%
echo   预计执行时间 : %END_TIME%
echo -----------------------------------------------------------
echo.

set "NOTIF5=0"
set "NOTIF1=0"

:LOOP
if %SEC% LEQ 0 goto EXECUTE

if %SEC% LEQ 300 if "%NOTIF5%"=="0" (
    set "NOTIF5=1"
    start /b powershell -NoProfile -Command "Add-Type -AssemblyName System.Windows.Forms; $n=New-Object System.Windows.Forms.NotifyIcon; $n.Icon=[System.Drawing.SystemIcons]::Warning; $n.Visible=$true; $n.ShowBalloonTip(5000,'电脑定时器','距离执行操作还有 5 分钟！','Warning')"
)

if %SEC% LEQ 60 if "%NOTIF1%"=="0" (
    set "NOTIF1=1"
    start /b powershell -NoProfile -Command "Add-Type -AssemblyName System.Windows.Forms; $n=New-Object System.Windows.Forms.NotifyIcon; $n.Icon=[System.Drawing.SystemIcons]::Warning; $n.Visible=$true; $n.ShowBalloonTip(5000,'电脑定时器','注意！距离执行操作还有 1 分钟！','Warning')"
)

set /a H=SEC/3600
set /a M=(SEC%%3600)/60
set /a S=SEC%%60
if %H% LSS 10 set "H=0%H%"
if %M% LSS 10 set "M=0%M%"
if %S% LSS 10 set "S=0%S%"

<nul set /p "=  剩余时间: %H%:%M%:%S%   "
echo.
powershell -NoProfile -Command "[Console]::SetCursorPosition(0, [Console]::CursorTop - 1)" >nul 2>&1
timeout /t 1 /nobreak >nul
set /a SEC-=1
goto LOOP

:EXECUTE
del "%STATE_FILE%" >nul 2>&1
echo.
echo.
echo 正在执行操作...
if "%ACTION%"=="SLEEP" powershell -NoProfile -Command "Add-Type -AssemblyName System.Windows.Forms; [System.Windows.Forms.Application]::SetSuspendState('Suspend', $false, $false)"
if "%ACTION%"=="BIOS" shutdown /r /fw /t 0
exit
