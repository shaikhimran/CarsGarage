#!/bin/bash
# ============================================================================
# Car Garage System - Database Setup Script (Linux/Mac/Git Bash)
# ============================================================================
# Prerequisites: PostgreSQL installed and psql available in PATH.
#
# Usage:
#   ./setup-database.sh                              (default: localhost, postgres user)
#   ./setup-database.sh myhost myuser mypassword     (custom connection)
# ============================================================================

PGHOST="${1:-localhost}"
PGUSER="${2:-postgres}"
export PGPASSWORD="${3:-}"

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"

echo "============================================"
echo " Car Garage System - Database Setup"
echo "============================================"
echo " Host: $PGHOST"
echo " User: $PGUSER"
echo "============================================"

echo ""
echo "[1/2] Creating database \"CarGarageDb\" (if not exists)..."

# Check if database exists
DB_EXISTS=$(psql -h "$PGHOST" -U "$PGUSER" -d postgres -tAc "SELECT 1 FROM pg_database WHERE datname='CarGarageDb'" 2>/dev/null)

if [ "$DB_EXISTS" = "1" ]; then
    echo "      Database \"CarGarageDb\" already exists. Skipping creation."
else
    echo "      Creating database \"CarGarageDb\"..."
    psql -h "$PGHOST" -U "$PGUSER" -d postgres -c 'CREATE DATABASE "CarGarageDb";'
    if [ $? -ne 0 ]; then
        echo "ERROR: Failed to create database. Check PostgreSQL connection and credentials."
        exit 1
    fi
    echo "      Database created successfully."
fi

echo ""
echo "[2/2] Creating tables, indexes, and migration history..."
echo ""
psql -h "$PGHOST" -U "$PGUSER" -d CarGarageDb -f "$SCRIPT_DIR/init-tables.sql"
if [ $? -ne 0 ]; then
    echo "ERROR: Failed to create tables."
    exit 1
fi

echo ""
echo "============================================"
echo " Database setup completed successfully!"
echo "============================================"
echo ""
echo "You can now run the API:"
echo "  cd CarGarageSystem.API"
echo "  dotnet run"
echo ""
