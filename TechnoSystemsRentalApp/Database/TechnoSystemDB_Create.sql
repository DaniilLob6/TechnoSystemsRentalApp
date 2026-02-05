CREATE DATABASE TechnoSystemDB;
GO

USE TechnoSystemDB;
GO

CREATE TABLE Role (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE [User] (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    RoleId INT NOT NULL,
    Login NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    RegistrationDate DATE DEFAULT GETDATE(),
    CONSTRAINT FK_User_Role FOREIGN KEY (RoleId) REFERENCES Role(Id)
);
GO

CREATE TABLE RequestStatus (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE Service (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50),
    Description NVARCHAR(500)
);
GO

CREATE TABLE Tarif (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    ServiceId INT NOT NULL,
    MonthCount INT NOT NULL,
    Date DATE NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    BasePrice DECIMAL(18,2) NULL,
    UserLimit INT,
    FreeLicense INT,
    Image NVARCHAR(200),
    Description NVARCHAR(500),
    IsActive BIT DEFAULT 1,
    CONSTRAINT FK_Tarif_Service FOREIGN KEY (ServiceId) REFERENCES Service(Id)
);
GO

CREATE TABLE Request (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TarifId INT NOT NULL,
    UserId INT NOT NULL,
    Date DATE NOT NULL,
    RequestStatusId INT NOT NULL,
    LicenseCount INT NOT NULL,
    FullPrice DECIMAL(18,2) NOT NULL,
    Comment NVARCHAR(500),
    CreatedDate DATETIME DEFAULT GETDATE(),
    ModifiedDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Request_Tarif FOREIGN KEY (TarifId) REFERENCES Tarif(Id),
    CONSTRAINT FK_Request_User FOREIGN KEY (UserId) REFERENCES [User](Id),
    CONSTRAINT FK_Request_Status FOREIGN KEY (RequestStatusId) REFERENCES RequestStatus(Id)
);
GO

CREATE TABLE PaymentWay (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE PaymentStatus (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE Payment (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Date DATE NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    PaymentWayId INT NOT NULL,
    PaymentStatusId INT NOT NULL,
    RequestId INT NULL,
    TransactionNumber NVARCHAR(50),
    CONSTRAINT FK_Payment_User FOREIGN KEY (UserId) REFERENCES [User](Id),
    CONSTRAINT FK_Payment_Way FOREIGN KEY (PaymentWayId) REFERENCES PaymentWay(Id),
    CONSTRAINT FK_Payment_Status FOREIGN KEY (PaymentStatusId) REFERENCES PaymentStatus(Id),
    CONSTRAINT FK_Payment_Request FOREIGN KEY (RequestId) REFERENCES Request(Id)
);
GO