-- =============================================
-- 实验室测试系统数据库初始化脚本
-- Laboratory Test System Database Initialization Script
-- =============================================

-- 创建数据库（如果不存在）
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'MotorTestDB')
BEGIN
    CREATE DATABASE MotorTestDB;
    PRINT 'Database MotorTestDB created successfully.';
END
ELSE
BEGIN
    PRINT 'Database MotorTestDB already exists.';
END
GO

USE MotorTestDB;
GO

-- =============================================
-- 创建测试记录表
-- Create Test Records Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='TestRecords' AND xtype='U')
BEGIN
    CREATE TABLE TestRecords (
        Id INT PRIMARY KEY IDENTITY(1,1),
        DeviceId NVARCHAR(50),
        MotorId INT NOT NULL,
        TestTime DATETIME NOT NULL DEFAULT GETDATE(),
        IsQualified BIT NOT NULL DEFAULT 0,
        AverageSpeed FLOAT DEFAULT 0,
        AverageCurrent FLOAT DEFAULT 0,
        AverageTemperature FLOAT DEFAULT 0,
        TestDuration INT DEFAULT 0,
        Remarks NVARCHAR(500)
    );
    
    CREATE INDEX IX_TestRecords_DeviceId ON TestRecords(DeviceId);
    CREATE INDEX IX_TestRecords_TestTime ON TestRecords(TestTime);
    
    PRINT 'Table TestRecords created successfully.';
END
ELSE
BEGIN
    PRINT 'Table TestRecords already exists.';
END
GO

-- =============================================
-- 创建电流数据表
-- Create Current Data Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='CurrentData' AND xtype='U')
BEGIN
    CREATE TABLE CurrentData (
        Id INT PRIMARY KEY IDENTITY(1,1),
        DeviceId NVARCHAR(50),
        MotorId INT NOT NULL,
        RecordTime DATETIME NOT NULL DEFAULT GETDATE(),
        Current FLOAT NOT NULL
    );
    
    CREATE INDEX IX_CurrentData_DeviceId ON CurrentData(DeviceId);
    CREATE INDEX IX_CurrentData_RecordTime ON CurrentData(RecordTime);
    
    PRINT 'Table CurrentData created successfully.';
END
ELSE
BEGIN
    PRINT 'Table CurrentData already exists.';
END
GO

-- =============================================
-- 创建位置数据表
-- Create Position Data Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PositionData' AND xtype='U')
BEGIN
    CREATE TABLE PositionData (
        Id INT PRIMARY KEY IDENTITY(1,1),
        DeviceId NVARCHAR(50),
        MotorId INT NOT NULL,
        RecordTime DATETIME NOT NULL DEFAULT GETDATE(),
        Position FLOAT NOT NULL,
        Speed FLOAT NOT NULL
    );
    
    CREATE INDEX IX_PositionData_DeviceId ON PositionData(DeviceId);
    CREATE INDEX IX_PositionData_RecordTime ON PositionData(RecordTime);
    
    PRINT 'Table PositionData created successfully.';
END
ELSE
BEGIN
    PRINT 'Table PositionData already exists.';
END
GO

-- =============================================
-- 创建设备日志表
-- Create Device Logs Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='DeviceLogs' AND xtype='U')
BEGIN
    CREATE TABLE DeviceLogs (
        Id INT PRIMARY KEY IDENTITY(1,1),
        DeviceId NVARCHAR(50),
        LogTime DATETIME NOT NULL DEFAULT GETDATE(),
        LogLevel NVARCHAR(20) DEFAULT 'INFO',
        Message NVARCHAR(MAX)
    );
    
    CREATE INDEX IX_DeviceLogs_DeviceId ON DeviceLogs(DeviceId);
    CREATE INDEX IX_DeviceLogs_LogTime ON DeviceLogs(LogTime);
    
    PRINT 'Table DeviceLogs created successfully.';
END
ELSE
BEGIN
    PRINT 'Table DeviceLogs already exists.';
END
GO

-- =============================================
-- 插入示例数据（可选）
-- Insert Sample Data (Optional)
-- =============================================

-- 示例测试记录
INSERT INTO TestRecords (DeviceId, MotorId, TestTime, IsQualified, AverageSpeed, AverageCurrent, AverageTemperature, TestDuration, Remarks)
VALUES 
    ('DEVICE001', 1, GETDATE(), 1, 1500.5, 2.3, 35.2, 5000, '标准测试'),
    ('DEVICE001', 2, GETDATE(), 1, 1480.2, 2.1, 33.8, 5000, '标准测试'),
    ('DEVICE002', 1, GETDATE(), 0, 1200.0, 3.5, 45.0, 5000, '过热警告');

PRINT 'Sample data inserted.';
GO

-- =============================================
-- 创建存储过程：查询设备测试历史
-- Create Stored Procedure: Query Device Test History
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GetDeviceTestHistory]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[sp_GetDeviceTestHistory];
GO

CREATE PROCEDURE sp_GetDeviceTestHistory
    @DeviceId NVARCHAR(50) = NULL,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL,
    @IsQualified BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id,
        DeviceId,
        MotorId,
        TestTime,
        IsQualified,
        AverageSpeed,
        AverageCurrent,
        AverageTemperature,
        TestDuration,
        Remarks
    FROM TestRecords
    WHERE 
        (@DeviceId IS NULL OR DeviceId = @DeviceId) AND
        (@StartDate IS NULL OR TestTime >= @StartDate) AND
        (@EndDate IS NULL OR TestTime <= @EndDate) AND
        (@IsQualified IS NULL OR IsQualified = @IsQualified)
    ORDER BY TestTime DESC;
END
GO

PRINT 'Stored procedure sp_GetDeviceTestHistory created.';
GO

-- =============================================
-- 创建视图：设备测试统计
-- Create View: Device Test Statistics
-- =============================================
IF EXISTS (SELECT * FROM sys.views WHERE object_id = OBJECT_ID(N'[dbo].[vw_DeviceTestStatistics]'))
    DROP VIEW [dbo].[vw_DeviceTestStatistics];
GO

CREATE VIEW vw_DeviceTestStatistics AS
SELECT 
    DeviceId,
    COUNT(*) AS TotalTests,
    SUM(CASE WHEN IsQualified = 1 THEN 1 ELSE 0 END) AS QualifiedTests,
    SUM(CASE WHEN IsQualified = 0 THEN 1 ELSE 0 END) AS UnqualifiedTests,
    AVG(AverageSpeed) AS AvgSpeed,
    AVG(AverageCurrent) AS AvgCurrent,
    AVG(AverageTemperature) AS AvgTemperature,
    MIN(TestTime) AS FirstTestTime,
    MAX(TestTime) AS LastTestTime
FROM TestRecords
GROUP BY DeviceId;
GO

PRINT 'View vw_DeviceTestStatistics created.';
GO

-- =============================================
-- 权限设置（根据需要调整）
-- Permission Settings (Adjust as needed)
-- =============================================
-- GRANT SELECT, INSERT, UPDATE, DELETE ON TestRecords TO [YourAppUser];
-- GRANT SELECT, INSERT ON CurrentData TO [YourAppUser];
-- GRANT SELECT, INSERT ON PositionData TO [YourAppUser];
-- GRANT SELECT, INSERT ON DeviceLogs TO [YourAppUser];
-- GRANT EXECUTE ON sp_GetDeviceTestHistory TO [YourAppUser];
-- GRANT SELECT ON vw_DeviceTestStatistics TO [YourAppUser];

PRINT '==============================================';
PRINT 'Database initialization completed successfully!';
PRINT '==============================================';
PRINT 'Database: MotorTestDB';
PRINT 'Tables: TestRecords, CurrentData, PositionData, DeviceLogs';
PRINT 'Stored Procedures: sp_GetDeviceTestHistory';
PRINT 'Views: vw_DeviceTestStatistics';
PRINT '==============================================';
GO

-- 查询测试（验证安装）
SELECT 'TestRecords' AS TableName, COUNT(*) AS RecordCount FROM TestRecords
UNION ALL
SELECT 'CurrentData', COUNT(*) FROM CurrentData
UNION ALL
SELECT 'PositionData', COUNT(*) FROM PositionData
UNION ALL
SELECT 'DeviceLogs', COUNT(*) FROM DeviceLogs;
GO
