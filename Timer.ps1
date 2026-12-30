param(
  [string]$Lang = "EN",
  [switch]$Worker,
  [long]$EndEpoch = 0,
  [string]$Action = "SHUTDOWN"
)
$ErrorActionPreference = "Stop"
$scriptPath = $PSCommandPath
$root = Split-Path -Parent $scriptPath
$state = Join-Path $env:TEMP "pc_power_timer_v11_$env:USERNAME.json"
$cfg = Join-Path $env:APPDATA "PCPowerTimer"
$colorFile = Join-Path $cfg "color.txt"
New-Item -ItemType Directory -Force -Path $cfg | Out-Null
$L = @{
 RU=@("ТАЙМЕР ПИТАНИЯ ПК","Текущее действие","Выключение","Перезагрузка","Сон","Перезагрузка в BIOS/UEFI","Быстрый выбор","5 мин","10 мин","30 мин","1 час","2 часа","3 часа","4 часа","5 часов","Указать время (ЧЧ:ММ)","Своё время (M=минуты, S=секунды)","Сменить действие","Цвет текста","Отменить таймер","Выбор","Введите время ЧЧ:ММ","Введите M или S, затем число (например M 25)","Ошибка ввода. Попробуйте ещё раз.","Таймер запущен","Осталось","Выполнить","Таймер отменён","Нажмите Enter для меню","Таймер уже активен","Ошибка","Таймер завершён","Выполнить действие сейчас?","Да","Нет","Цвет изменён","BIOS/UEFI требует права администратора.","Не удалось запустить действие")
 EN=@("PC POWER TIMER","Current action","Shutdown","Restart","Sleep","Restart to BIOS/UEFI","Quick presets","5 min","10 min","30 min","1 hour","2 hours","3 hours","4 hours","5 hours","Set exact time (HH:MM)","Custom duration (M=minutes, S=seconds)","Change action","Text color","Cancel timer","Choice","Enter time HH:MM","Enter M or S followed by a number (e.g. M 25)","Invalid input. Try again.","Timer started","Remaining","Execute","Timer cancelled","Press Enter for menu","A timer is already active","Error","Timer finished","Execute action now?","Yes","No","Color changed","BIOS/UEFI requires administrator rights.","Could not start the action")
 ES=@("TEMPORIZADOR DE ENERGÍA","Acción actual","Apagar","Reiniciar","Suspender","Reiniciar a BIOS/UEFI","Preajustes","5 min","10 min","30 min","1 hora","2 horas","3 horas","4 horas","5 horas","Fijar hora (HH:MM)","Duración personalizada (M=minutos, S=segundos)","Cambiar acción","Color del texto","Cancelar temporizador","Opción","Introduzca HH:MM","Introduzca M o S y un número (ej. M 25)","Entrada no válida. Inténtelo de nuevo.","Temporizador iniciado","Restante","Ejecutar","Temporizador cancelado","Pulse Enter para volver","Ya hay un temporizador activo","Error","Temporizador finalizado","¿Ejecutar la acción ahora?","Sí","No","Color cambiado","BIOS/UEFI requiere permisos de administrador.","No se pudo ejecutar la acción")
 ZH=@("电脑电源定时器","当前操作","关机","重启","睡眠","重启进入 BIOS/UEFI","快捷预设","5 分钟","10 分钟","30 分钟","1 小时","2 小时","3 小时","4 小时","5 小时","指定时间 (HH:MM)","自定义时长 (M=分钟，S=秒)","更改操作","文字颜色","取消定时器","选择","请输入 HH:MM","输入 M 或 S 和数字（例如 M 25）","输入无效，请重试。","定时器已启动","剩余时间","执行","定时器已取消","按 Enter 返回菜单","已有定时器运行","错误","定时结束","现在执行操作吗？","是","否","颜色已更改","BIOS/UEFI 需要管理员权限。","无法执行操作")
 JA=@("PC 電源タイマー","現在の動作","シャットダウン","再起動","スリープ","BIOS/UEFI で再起動","クイック設定","5 分","10 分","30 分","1 時間","2 時間","3 時間","4 時間","5 時間","時刻を指定 (HH:MM)","時間を指定 (M=分、S=秒)","動作を変更","文字色","タイマーを解除","選択","時刻 HH:MM を入力","M または S と数値を入力（例 M 25）","入力が正しくありません。","タイマー開始","残り時間","実行","タイマーを解除しました","Enter キーでメニューへ","タイマーは既に動作中","エラー","タイマー終了","今すぐ実行しますか？","はい","いいえ","色を変更しました","BIOS/UEFI には管理者権限が必要です。","操作を実行できません")
}
if (-not $L.ContainsKey($Lang)) { $Lang="EN" }
$t=$L[$Lang]
function Show-Notice([string]$msg) {
 try {
  Add-Type -AssemblyName System.Windows.Forms
  Add-Type -AssemblyName System.Drawing
  $n=New-Object System.Windows.Forms.NotifyIcon
  $n.Icon=[System.Drawing.SystemIcons]::Information; $n.Visible=$true
  $n.ShowBalloonTip(4500,"PC Power Timer",$msg,[System.Windows.Forms.ToolTipIcon]::Info)
  Start-Sleep -Seconds 5; $n.Dispose()
 } catch {}
}
if ($Worker) {
 while ($true) {
  $left=$EndEpoch-[DateTimeOffset]::UtcNow.ToUnixTimeSeconds()
  if ($left -le 0) { break }
  if ($left -eq 300) { Show-Notice "$($t[25]): 5 min" }
  if ($left -eq 60) { Show-Notice "$($t[25]): 1 min" }
  Start-Sleep -Seconds ([Math]::Min(1,$left))
 }
 try {
  switch ($Action) {
   "SHUTDOWN" { & shutdown.exe /s /t 0 }
   "RESTART" { & shutdown.exe /r /t 0 }
   "SLEEP" { Add-Type -AssemblyName System.Windows.Forms; [System.Windows.Forms.Application]::SetSuspendState([System.Windows.Forms.PowerState]::Suspend,$false,$false) }
   "BIOS" { if (-not ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) { Show-Notice $t[36]; exit 2 }; & shutdown.exe /r /fw /t 0 }
  }
 } finally { Remove-Item $state -Force -ErrorAction SilentlyContinue }
 exit
}
$actions=@("SHUTDOWN","RESTART","SLEEP","BIOS"); $names=@($t[2],$t[3],$t[4],$t[5]); $idx=0
$presets=@(300,600,1800,3600,7200,10800,14400,18000)
$colors=@("0B","0A","0E","0F","0D","0C")
if (Test-Path $colorFile) { $c=Get-Content $colorFile -Raw; if($c -match '^[0-9A-Fa-f]{2}$'){ cmd /c "color $c" } }
function Get-Active { if(Test-Path $state){ try{$s=Get-Content $state -Raw|ConvertFrom-Json; if([long]$s.end -gt [DateTimeOffset]::UtcNow.ToUnixTimeSeconds()){return $s}}catch{}; Remove-Item $state -Force -ErrorAction SilentlyContinue }; return $null }
function Start-Timer([long]$seconds,[string]$act) {
 if (Get-Active) { Write-Host $t[29]; Read-Host; return }
 if($seconds -lt 1 -or $seconds -gt 31536000){Write-Host $t[23]; Read-Host; return}
 $end=[DateTimeOffset]::UtcNow.ToUnixTimeSeconds()+$seconds
 $p=Start-Process -FilePath "powershell.exe" -WindowStyle Hidden -PassThru -ArgumentList @("-NoProfile","-ExecutionPolicy","Bypass","-File", $scriptPath,"-Lang",$Lang,"-Worker","-EndEpoch",$end,"-Action",$act)
 @{pid=$p.Id;end=$end;action=$act}|ConvertTo-Json|Set-Content -Encoding UTF8 $state
 Write-Host "$($t[24]): $($names[[array]::IndexOf($actions,$act)])"
 Read-Host $t[27]
}
while($true){
 Clear-Host
 Write-Host "=================================================="
 Write-Host " $($t[0])"
 Write-Host "=================================================="
 Write-Host "$($t[1]): $($names[$idx])"
 $active=Get-Active
 if($active){$remain=[Math]::Max(0,[long]$active.end-[DateTimeOffset]::UtcNow.ToUnixTimeSeconds()); Write-Host "$($t[28]): $([TimeSpan]::FromSeconds($remain).ToString('hh\:mm\:ss'))"}
 Write-Host ""
 Write-Host "1-8  $($t[6]): $($t[7]), $($t[8]), $($t[9]), $($t[10]), $($t[11]), $($t[12]), $($t[13]), $($t[14])"
 Write-Host "9    $($t[15])"
 Write-Host "M    $($t[16])"
 Write-Host "A    $($t[17])"
 Write-Host "C    $($t[18])"
 Write-Host "0    $($t[19])"
 $choice=(Read-Host $t[20]).Trim()
 if($choice -match '^[1-8]$'){Start-Timer $presets[[int]$choice-1] $actions[$idx];continue}
 switch($choice.ToUpperInvariant()){
  "9" {
   $v=Read-Host $t[21]; $dt=[datetime]::MinValue
   $ok=[datetime]::TryParseExact($v,@("H:mm","HH:mm"),[Globalization.CultureInfo]::InvariantCulture,[Globalization.DateTimeStyles]::None,[ref]$dt)
   if($ok){$target=(Get-Date).Date.Add($dt.TimeOfDay);if($target -le (Get-Date)){$target=$target.AddDays(1)};Start-Timer ([long][Math]::Ceiling(($target-(Get-Date)).TotalSeconds)) $actions[$idx]}else{Write-Host $t[23];Start-Sleep 2}
  }
  "M" {
   $v=Read-Host $t[22];if($v -match '^\s*([mMsS])\s+([0-9]{1,7})\s*$'){$n=[long]$Matches[2];if($n -gt 0 -and $n -le 525600){$sec=$n;if($Matches[1] -match '[mM]'){$sec*=60};Start-Timer $sec $actions[$idx]}else{Write-Host $t[23];Start-Sleep 2}}else{Write-Host $t[23];Start-Sleep 2}
  }
  "A" {$idx=($idx+1)%4}
  "C" {Write-Host "1-6";$n=Read-Host;if($n -match '^[1-6]$'){$c=$colors[[int]$n-1];Set-Content -Encoding ASCII $colorFile $c;cmd /c "color $c";Write-Host $t[35];Start-Sleep 1}}
  "0" {if($active){Stop-Process -Id ([int]$active.pid) -Force -ErrorAction SilentlyContinue;Remove-Item $state -Force -ErrorAction SilentlyContinue;Write-Host $t[26]}else{Write-Host $t[23]};Start-Sleep 1}
  default {Write-Host $t[23];Start-Sleep 1}
 }
}