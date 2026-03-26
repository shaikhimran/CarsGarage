-- ============================================================================
-- Car Garage System - Database Creation Script (PostgreSQL)
-- ============================================================================
-- Safe to run repeatedly. If the database already exists, CREATE will
-- simply raise a notice and continue.
--
-- Usage:  psql -U postgres -d postgres -f init-db.sql
-- ============================================================================

-- Check if database exists; if not, this script's wrapper will create it.
-- PostgreSQL does not support CREATE DATABASE IF NOT EXISTS natively,
-- so the wrapper scripts (setup-database.cmd / .sh) handle the logic.

SELECT CASE
    WHEN EXISTS (SELECT 1 FROM pg_database WHERE datname = 'CarGarageDb')
    THEN 'Database "CarGarageDb" already exists. Ready to proceed.'
    ELSE 'Database "CarGarageDb" does NOT exist. The wrapper script will create it.'
END AS database_status;
