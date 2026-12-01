<#
.SYNOPSIS
    Scaffolds a new Advent of Code day: AdvantOfCode/<Year>/DayNN/{DayNN.cs, example.txt, input.txt}.

.DESCRIPTION
    Never overwrites existing files. If the AOC_SESSION environment variable holds your
    adventofcode.com session cookie, the puzzle input is downloaded too; otherwise an
    empty input.txt is created for you to paste into.

.EXAMPLE
    ./scripts/New-Day.ps1                 # today's puzzle
    ./scripts/New-Day.ps1 -Year 2026 -Day 3
#>
param(
    [int]$Year = (Get-Date).Year,
    [int]$Day = (Get-Date).Day
)

$ErrorActionPreference = 'Stop'
$dd = '{0:00}' -f $Day
$dir = Join-Path $PSScriptRoot "..\AdvantOfCode\$Year\Day$dd"
New-Item -ItemType Directory -Force -Path $dir | Out-Null

$code = Join-Path $dir "Day$dd.cs"
if (-not (Test-Path $code)) {
    @"
using AdvantOfCode.Core;

namespace AdvantOfCode._$Year.Day$dd
{
    // https://adventofcode.com/$Year/day/$Day
    public class Day$dd : Solution
    {
        public override object? Part1(string input)
        {
            var lines = input.Lines();
            return null;
        }

        public override object? Part2(string input)
        {
            return null;
        }
    }
}
"@ | Set-Content -Path $code -Encoding utf8
    Write-Host "Created $code"
}

$example = Join-Path $dir 'example.txt'
if (-not (Test-Path $example)) { New-Item -ItemType File -Path $example | Out-Null }

$inputFile = Join-Path $dir 'input.txt'
if (-not (Test-Path $inputFile) -or (Get-Item $inputFile).Length -eq 0) {
    if ($env:AOC_SESSION) {
        $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
        $session.Cookies.Add((New-Object System.Net.Cookie('session', $env:AOC_SESSION, '/', '.adventofcode.com')))
        Invoke-WebRequest -Uri "https://adventofcode.com/$Year/day/$Day/input" -WebSession $session `
            -UserAgent 'AdvantOfCode personal scaffold script' -OutFile $inputFile
        Write-Host "Downloaded input to $inputFile"
    } elseif (-not (Test-Path $inputFile)) {
        New-Item -ItemType File -Path $inputFile | Out-Null
        Write-Host "Paste your puzzle input into $inputFile (or set AOC_SESSION to download it)"
    }
}

Write-Host "Run it with: dotnet run --project AdvantOfCode -- $Year $Day"
