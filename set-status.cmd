@echo off
rem AStatus 状态更新脚本 (CMD)
rem 用法: set-status.cmd working "正在编译项目"
setlocal
if "%~1"=="" (
  echo 用法: %~nx0 ^<idle^|working^|waiting^|error^> [消息]
  exit /b 1
)
set "STATUS=%~1"
set "MSG=%~2"
if "%MSG%"=="" set "MSG=%STATUS%"
powershell -NoProfile -ExecutionPolicy Bypass -Command ^
  "$d=Join-Path $env:USERPROFILE '.astatus'; New-Item -ItemType Directory -Force -Path $d | Out-Null; $p=[ordered]@{status='%STATUS%';message='%MSG%';updatedAt=(Get-Date -Format 'HH:mm:ss')} | ConvertTo-Json -Compress; [IO.File]::WriteAllText((Join-Path $d 'status.json'), $p, (New-Object Text.UTF8Encoding($false)))"
endlocal
