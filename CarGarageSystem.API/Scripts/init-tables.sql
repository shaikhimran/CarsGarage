-- ============================================================================
-- Car Garage System - Tables, Indexes & Seed Script (PostgreSQL)
-- ============================================================================
-- Run against 'CarGarageDb' database.
-- IDEMPOTENT - safe to execute repeatedly. Uses IF NOT EXISTS everywhere.
--
-- Usage:  psql -U postgres -d CarGarageDb -f init-tables.sql
-- ============================================================================


-- ============================================================================
-- TABLE: Users
-- ============================================================================
CREATE TABLE IF NOT EXISTS "Users" (
    "Id"            SERIAL          PRIMARY KEY,
    "Username"      VARCHAR(50)     NOT NULL,
    "Email"         VARCHAR(100)    NOT NULL,
    "PasswordHash"  TEXT            NOT NULL,
    "Role"          VARCHAR(20)     NOT NULL DEFAULT 'User',
    "CreatedAt"     TIMESTAMPTZ     NOT NULL DEFAULT NOW()
);


-- ============================================================================
-- TABLE: Customers
-- ============================================================================
CREATE TABLE IF NOT EXISTS "Customers" (
    "Id"                    SERIAL          PRIMARY KEY,
    "FirstName"             VARCHAR(50)     NOT NULL,
    "LastName"              VARCHAR(50)     NOT NULL,
    "Email"                 VARCHAR(100)    NOT NULL,
    "Phone"                 VARCHAR(15)     NOT NULL,
    "Address"               VARCHAR(200)    NOT NULL DEFAULT '',
    "VehicleRegistration"   VARCHAR(20)     NOT NULL,
    "CarMake"               VARCHAR(50)     NOT NULL,
    "CarModel"              VARCHAR(50)     NOT NULL,
    "CarYear"               INTEGER         NOT NULL,
    "CreatedAt"             TIMESTAMPTZ     NOT NULL DEFAULT NOW(),
    "UpdatedAt"             TIMESTAMPTZ     NOT NULL DEFAULT NOW()
);


-- ============================================================================
-- INDEXES: Users
-- ============================================================================
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Users_Username"
    ON "Users" ("Username");

CREATE UNIQUE INDEX IF NOT EXISTS "IX_Users_Email"
    ON "Users" ("Email");


-- ============================================================================
-- INDEXES: Customers
-- ============================================================================
CREATE INDEX IF NOT EXISTS "IX_Customers_Email"
    ON "Customers" ("Email");

CREATE INDEX IF NOT EXISTS "IX_Customers_VehicleRegistration"
    ON "Customers" ("VehicleRegistration");

CREATE INDEX IF NOT EXISTS "IX_Customers_LastName_FirstName"
    ON "Customers" ("LastName", "FirstName");


-- ============================================================================
-- ADD MISSING COLUMNS (safe ALTER for future schema changes)
-- ============================================================================
-- Pattern: Add a column only if it doesn't already exist.
-- Uncomment and modify as needed when schema evolves.
--
-- DO $$
-- BEGIN
--     IF NOT EXISTS (
--         SELECT 1 FROM information_schema.columns
--         WHERE table_name = 'Customers' AND column_name = 'NewColumn'
--     ) THEN
--         ALTER TABLE "Customers" ADD COLUMN "NewColumn" VARCHAR(100);
--     END IF;
-- END $$;


-- ============================================================================
-- SEED DATA: Default admin user (password: Admin@123)
-- ============================================================================
-- The hash below is a valid BCrypt hash of "Admin@123".
-- BCrypt.Net.BCrypt.HashPassword("Admin@123") produces this format.
-- IMPORTANT: Always store BCrypt hashes, NEVER plain-text passwords.
INSERT INTO "Users" ("Username", "Email", "PasswordHash", "Role", "CreatedAt")
SELECT 'admin', 'admin@cargarage.com',
       '$2a$11$AL48Fe2l3G2DUxxYhEe7SuWzM5ZmCJKlzTrdcdrrbn.r2/h5ksxuC',
       'Admin', NOW()
WHERE NOT EXISTS (
    SELECT 1 FROM "Users" WHERE "Username" = 'admin'
);


-- ============================================================================
-- EF CORE MIGRATION HISTORY (keeps EF migrations in sync)
-- ============================================================================
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId"       VARCHAR(150)    NOT NULL,
    "ProductVersion"    VARCHAR(32)     NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
SELECT '20260326145641_InitialCreate', '10.0.5'
WHERE NOT EXISTS (
    SELECT 1 FROM "__EFMigrationsHistory"
    WHERE "MigrationId" = '20260326145641_InitialCreate'
);


-- ============================================================================
-- VERIFICATION: Show what was created
-- ============================================================================
SELECT '--- Tables ---' AS info;
SELECT tablename FROM pg_tables
WHERE schemaname = 'public'
ORDER BY tablename;

SELECT '--- Users columns ---' AS info;
SELECT column_name, data_type, character_maximum_length, is_nullable, column_default
FROM information_schema.columns
WHERE table_schema = 'public' AND table_name = 'Users'
ORDER BY ordinal_position;

SELECT '--- Customers columns ---' AS info;
SELECT column_name, data_type, character_maximum_length, is_nullable, column_default
FROM information_schema.columns
WHERE table_schema = 'public' AND table_name = 'Customers'
ORDER BY ordinal_position;

SELECT '--- Indexes ---' AS info;
SELECT indexname, tablename
FROM pg_indexes
WHERE schemaname = 'public'
ORDER BY tablename, indexname;

SELECT '=== CarGarageDb initialization complete! ===' AS result;
