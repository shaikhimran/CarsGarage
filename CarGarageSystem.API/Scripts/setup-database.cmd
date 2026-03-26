@echo off
REM ============================================================================
REM Car Garage System - Database Setup Script (Windows)
REM ============================================================================
REM Prerequisites: PostgreSQL installed and psql available in PATH.
REM
REM Usage:
REM   setup-database.cmd                          (default: localhost, postgres user)
REM   setup-database.cmd myhost myuser mypassword (custom connection)
REM ============================================================================

setlocal

set PGHOST=%~1
set PGUSER=%~2
set PGPASSWORD=%~3

if "%PGHOST%"=="" set PGHOST=localhost
if "%PGUSER%"=="" set PGUSER=postgres

set SCRIPT_DIR=%~dp0

echo ============================================
echo  Car Garage System - Database Setup
echo ============================================
echo  Host: %PGHOST%
echo  User: %PGUSER%
echo ============================================

echo.
echo [1/2] Creating database "CarGarageDb" (if not exists)...

REM Check if database exists by querying pg_database
psql -h %PGHOST% -U %PGUSER% -d postgres -tAc "SELECT 1 FROM pg_database WHERE datname='CarGarageDb'" 2>nul | findstr "1" >nul 2>nul
if %ERRORLEVEL% EQU 0 (
    echo       Database "CarGarageDb" already exists. Skipping creation.
) else (
    echo       Creating database "CarGarageDb"...
    psql -h %PGHOST% -U %PGUSER% -d postgres -c "CREATE DATABASE \"CarGarageDb\";"
    if %ERRORLEVEL% NEQ 0 (
        echo ERROR: Failed to create database. Check PostgreSQL connection and credentials.
        exit /b 1
    )
    echo       Database created successfully.
)

echo.
echo [2/2] Creating tables, indexes, and migration history...
echo.
psql -h %PGHOST% -U %PGUSER% -d CarGarageDb -f "%SCRIPT_DIR%init-tables.sql"
if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ERROR: Failed to create tables. Check PostgreSQL connection and credentials.
    exit /b 1
)

echo.
echo ============================================
echo  Database setup completed successfully!
echo ============================================
echo.
echo You can now run the API:
echo   cd CarGarageSystem.API
echo   dotnet run
echo.

endlocal
