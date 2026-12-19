# AStatus 状态更新脚本
# 用法:
#   .\set-status.ps1 -Status working -Message "正在编译项目"
#   .\set-status.ps1 -Status waiting -Message "等待用户确认方案"
param(
    [Parameter(Mandatory = $true)]
    [ValidateSet('idle', 'working', 'waiting', 'error')]
    [string]$Status,

    [string]$Message = "",

    [string]$UpdatedAt = (Get-Date -Format "HH:mm:ss")
)

$dir = Join-Path $env:USERPROFILE ".astatus"
if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }

$payload = [ordered]@{
    status    = $Status
    message   = $Message
    updatedAt = $UpdatedAt
} | ConvertTo-Json -Compress

$file = Join-Path $dir "status.json"
[System.IO.File]::WriteAllText($file, $payload, (New-Object System.Text.UTF8Encoding($false)))
Write-Host "AStatus 状态已更新: $Status - $Message ($UpdatedAt)"
