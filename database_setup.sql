-- =============================================
-- TechCore Solutions - Employee & Payroll System
-- IT15 Lab Exam - Bajo
-- Run this in phpMyAdmin if not using EF migrations
-- =============================================

CREATE DATABASE IF NOT EXISTS techcore_payroll
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE techcore_payroll;

-- Employees Table
CREATE TABLE IF NOT EXISTS `Employees` (
    `EmployeeId` INT AUTO_INCREMENT PRIMARY KEY,
    `FirstName`  VARCHAR(50)     NOT NULL,
    `LastName`   VARCHAR(50)     NOT NULL,
    `Position`   VARCHAR(100)    NOT NULL,
    `Department` VARCHAR(100)    NOT NULL,
    `DailyRate`  DECIMAL(10, 2)  NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Payrolls Table
CREATE TABLE IF NOT EXISTS `Payrolls` (
    `PayrollId`  INT AUTO_INCREMENT PRIMARY KEY,
    `EmployeeId` INT            NOT NULL,
    `Date`       DATETIME(6)    NOT NULL,
    `DaysWorked` DECIMAL(5, 1)  NOT NULL,
    `GrossPay`   DECIMAL(12, 2) NOT NULL,
    `Deduction`  DECIMAL(10, 2) NOT NULL,
    `NetPay`     DECIMAL(12, 2) NOT NULL,
    CONSTRAINT `FK_Payrolls_Employees`
        FOREIGN KEY (`EmployeeId`) REFERENCES `Employees` (`EmployeeId`)
        ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- EF Core Migrations History Table
CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId`    VARCHAR(150) NOT NULL PRIMARY KEY,
    `ProductVersion` VARCHAR(32)  NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO `__EFMigrationsHistory` VALUES
  ('20250101000000_InitialCreate', '8.0.0');

-- Sample Data (optional)
INSERT INTO `Employees` (FirstName, LastName, Position, Department, DailyRate) VALUES
  ('Juan', 'Dela Cruz', 'Software Engineer', 'Information Technology', 800.00),
  ('Maria', 'Santos',   'HR Specialist',     'Human Resources',        650.00),
  ('Pedro', 'Reyes',    'Accountant',         'Finance',                700.00);
