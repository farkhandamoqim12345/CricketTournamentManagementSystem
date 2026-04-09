CREATE DATABASE CricketDB;
GO

USE CricketDB;
GO

CREATE TABLE Users (
    UserId   INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(100),
    CreatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE Teams (
    TeamId    INT IDENTITY(1,1) PRIMARY KEY,
    TeamName  NVARCHAR(100) NOT NULL,
    Coach     NVARCHAR(100),
    CreatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE Players (
    PlayerId     INT IDENTITY(1,1) PRIMARY KEY,
    PlayerName   NVARCHAR(100) NOT NULL,
    Role         NVARCHAR(50),
    BattingStyle NVARCHAR(50),
    BowlingStyle NVARCHAR(50),
    TeamId       INT FOREIGN KEY REFERENCES Teams(TeamId),
    CreatedAt    DATETIME DEFAULT GETDATE()
);
GO

-- Default admin
INSERT INTO Users (Username, Password, FullName)
VALUES ('admin', 'admin123', 'Administrator');

-- Test team
INSERT INTO Teams (TeamName, Coach)
VALUES ('Pakistan XI', 'Waqar Younis');
GO