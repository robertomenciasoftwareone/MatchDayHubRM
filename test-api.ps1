#!/usr/bin/env pwsh
# Test script to verify MatchDayHub API is running

$port = 5207
$protocol = "http"

Write-Host "?? Testing MatchDayHub API..." -ForegroundColor Green
Write-Host ""

# Test 1: Check if API is running
Write-Host "? Test 1: API Health Check"
try {
    $response = Invoke-WebRequest -Uri "$protocol://localhost:$port/api/matches" -UseBasicParsing -TimeoutSec 5
    Write-Host "  Status: $($response.StatusCode) OK" -ForegroundColor Green
} catch {
    Write-Host "  Status: ERROR - $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""

# Test 2: Check OpenAPI JSON
Write-Host "? Test 2: OpenAPI Specification"
try {
    $response = Invoke-WebRequest -Uri "$protocol://localhost:$port/openapi/v1.json" -UseBasicParsing -TimeoutSec 5
    if ($response.StatusCode -eq 200) {
        $json = $response.Content | ConvertFrom-Json
        Write-Host "  Status: 200 OK" -ForegroundColor Green
        Write-Host "  Title: $($json.info.title)" -ForegroundColor Cyan
        Write-Host "  Version: $($json.info.version)" -ForegroundColor Cyan
    }
} catch {
    Write-Host "  Status: ERROR - $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""

# Test 3: Check Scalar UI
Write-Host "? Test 3: Scalar UI Documentation"
try {
    $response = Invoke-WebRequest -Uri "$protocol://localhost:$port/scalar/v1" -UseBasicParsing -TimeoutSec 5
    if ($response.StatusCode -eq 200) {
        Write-Host "  Status: 200 OK" -ForegroundColor Green
        Write-Host "  Available at: $protocol://localhost:$port/" -ForegroundColor Cyan
    }
} catch {
    Write-Host "  Status: ERROR - $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""

# Test 4: List endpoints
Write-Host "? Test 4: API Endpoints"
try {
    $response = Invoke-WebRequest -Uri "$protocol://localhost:$port/openapi/v1.json" -UseBasicParsing -TimeoutSec 5
    $json = $response.Content | ConvertFrom-Json
    $endpoints = $json.paths | Get-Member -MemberType NoteProperty
    foreach ($endpoint in $endpoints) {
        Write-Host "  ?? $($endpoint.Name)" -ForegroundColor Yellow
    }
} catch {
    Write-Host "  Status: ERROR - $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Write-Host "? All tests completed!" -ForegroundColor Green
Write-Host ""
Write-Host "?? Open your browser to: $protocol://localhost:$port/" -ForegroundColor Cyan
Write-Host ""
