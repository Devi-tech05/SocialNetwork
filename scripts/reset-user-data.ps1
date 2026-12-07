<#
Deletes ALL user-related rows (users, profiles, messages, outboxes...) from the local Auth/Profile/Messaging SQL Server databases.
Usage: .\scripts\reset-user-data.ps1 [-AuthConnectionString ..] [-ProfileConnectionString ..] [-MessagingConnectionString ..] [-Yes] [-Force]
Defaults come from each Api's appsettings.Development.json (or appsettings.json). Schema, __EFMigrationsHistory and auth.Roles are kept.
Refuses non-local servers without -Force; asks for confirmation without -Yes. Dev use only.
#>
[CmdletBinding()]
param(
    [string]$AuthConnectionString,
    [string]$ProfileConnectionString,
    [string]$MessagingConnectionString,
    [switch]$Yes,
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot

# Tables per database in FK-safe order (children first). Roles is seed/lookup data -> not touched.
$databases = @(
    @{ Name = 'Auth'; Key = 'AuthDb'; Api = 'src\Auth\SocialNetwork.Auth.Api'; Param = 'AuthConnectionString'
       Tables = @('[auth].[UserRoles]', '[auth].[Sessions]', '[auth].[Users]', '[auth].[PendingRegistrations]', '[auth].[OutboxMessages]') },
    @{ Name = 'Profile'; Key = 'ProfileDb'; Api = 'src\Profile\SocialNetwork.Profile.Api'; Param = 'ProfileConnectionString'
       Tables = @('[profile].[InboxMessages]', '[profile].[OutboxMessages]', '[profile].[Profiles]') },
    @{ Name = 'Messaging'; Key = 'MessagingDb'; Api = 'src\Messaging\SocialNetwork.Messaging.Api'; Param = 'MessagingConnectionString'
       Tables = @('[dbo].[Message]', '[dbo].[Conversation]', '[dbo].[FriendPairReplica]', '[dbo].[UserStatusReplica]', '[dbo].[OutboxMessage]') }
)
# Message.Id is bigint identity (not int), so no identity reseed is done anywhere.

function Get-DefaultConnectionString($db) {
    foreach ($file in 'appsettings.Development.json', 'appsettings.json') {
        $path = Join-Path (Join-Path $repoRoot $db.Api) $file
        if (-not (Test-Path $path)) { continue }
        $json = Get-Content $path -Raw | ConvertFrom-Json
        $value = $json.ConnectionStrings.($db.Key)
        if ($value) { return $value }
    }
    return $null
}

function Test-LocalServer([string]$dataSource) {
    $server = $dataSource -replace '^(tcp|np):', ''
    $server = ($server -split ',')[0]
    $hostPart = ($server -split '\\')[0].Trim()
    if ($server -like '(localdb)*') { return $true }
    $localNames = @('localhost', '127.0.0.1', '::1', '.', '(local)', $env:COMPUTERNAME)
    if ($localNames -contains $hostPart) { return $true }
    if (Get-Command docker -ErrorAction SilentlyContinue) {
        $containers = & docker ps -a --format '{{.Names}}' 2>$null
        if ($containers -contains $hostPart) { return $true }
    }
    return $false
}

if (-not ('System.Data.SqlClient.SqlConnection' -as [type])) {
    try { Add-Type -AssemblyName System.Data.SqlClient } catch { }
}
if (-not ('System.Data.SqlClient.SqlConnection' -as [type])) {
    throw 'System.Data.SqlClient is not available in this PowerShell. Run the script with Windows PowerShell 5.1 (powershell.exe).'
}

# Resolve connection strings, check servers, print counts.
foreach ($db in $databases) {
    $cs = (Get-Variable -Name $db.Param).Value
    if (-not $cs) { $cs = Get-DefaultConnectionString $db }
    if (-not $cs) { throw "No connection string for $($db.Name). Pass -$($db.Param)." }
    $builder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder($cs)
    $db.ConnectionString = $builder.ConnectionString
    $db.Server = $builder.DataSource
    $db.Database = $builder.InitialCatalog

    if (-not (Test-LocalServer $builder.DataSource) -and -not $Force) {
        throw "Refusing to run: $($db.Name) server '$($builder.DataSource)' is not local. Use -Force to override."
    }
}

Write-Host ''
Write-Host 'The following data will be DELETED:' -ForegroundColor Yellow
foreach ($db in $databases) {
    Write-Host ("[{0}] server={1} database={2}" -f $db.Name, $db.Server, $db.Database) -ForegroundColor Cyan
    $conn = New-Object System.Data.SqlClient.SqlConnection($db.ConnectionString)
    $conn.Open()
    try {
        foreach ($table in $db.Tables) {
            $cmd = $conn.CreateCommand()
            $cmd.CommandText = "SELECT COUNT_BIG(*) FROM $table"
            Write-Host ("    {0,-35} {1,10} rows" -f $table, $cmd.ExecuteScalar())
        }
    }
    finally { $conn.Dispose() }
}
Write-Host ''

if (-not $Yes) {
    $answer = Read-Host "Type 'yes' to delete the rows listed above"
    if ($answer -ne 'yes') { Write-Host 'Aborted. Nothing was deleted.'; return }
}

# Delete: one transaction per database.
foreach ($db in $databases) {
    $conn = New-Object System.Data.SqlClient.SqlConnection($db.ConnectionString)
    $conn.Open()
    try {
        $tx = $conn.BeginTransaction()
        try {
            foreach ($table in $db.Tables) {
                $cmd = $conn.CreateCommand()
                $cmd.Transaction = $tx
                $cmd.CommandText = "DELETE FROM $table"
                $deleted = $cmd.ExecuteNonQuery()
                Write-Host ("[{0}] {1}: deleted {2}" -f $db.Name, $table, $deleted)
            }
            $tx.Commit()
        }
        catch {
            $tx.Rollback()
            throw "[$($db.Name)] failed, rolled back: $($_.Exception.Message)"
        }
    }
    finally { $conn.Dispose() }
}

Write-Host 'Done.' -ForegroundColor Green
