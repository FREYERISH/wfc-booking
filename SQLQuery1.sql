-- WFC (Football Club) Database Schema

-- Create Database
CREATE DATABASE WFCDB;
GO

USE WFCDB;
GO

-- 1. Matches Table
CREATE TABLE Matches (
    MatchId INT PRIMARY KEY IDENTITY(1,1),
    MatchDate DATETIME NOT NULL,
    Location NVARCHAR(200) NOT NULL,
    TotalSlots INT NOT NULL,
    AvailableSlots INT NOT NULL,
    PricePerSlot DECIMAL(10,2) NOT NULL,
    Description NVARCHAR(500),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    CONSTRAINT CHK_AvailableSlots CHECK (AvailableSlots >= 0),
    CONSTRAINT CHK_TotalSlots CHECK (TotalSlots > 0)
);

-- 2. Bookings Table
CREATE TABLE Bookings (
    BookingId INT PRIMARY KEY IDENTITY(1,1),
    MatchId INT NOT NULL,
    PlayerName NVARCHAR(100) NOT NULL,
    MobileNumber NVARCHAR(15) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    NumberOfPlayers INT NOT NULL DEFAULT 1,
    TotalAmount DECIMAL(10,2) NOT NULL,
    BookingStatus NVARCHAR(20) NOT NULL, -- Pending, Confirmed, Cancelled
    PaymentStatus NVARCHAR(20) NOT NULL, -- Pending, Completed, Failed, Refunded
    RazorpayOrderId NVARCHAR(100),
    RazorpayPaymentId NVARCHAR(100),
    RazorpaySignature NVARCHAR(200),
    BookingDate DATETIME DEFAULT GETDATE(),
    ExpiryTime DATETIME, -- For temporary hold (10 minutes)
    CancellationDate DATETIME,
    CancellationReason NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MatchId) REFERENCES Matches(MatchId),
    CONSTRAINT CHK_NumberOfPlayers CHECK (NumberOfPlayers > 0)
);

-- 3. Payments Table
CREATE TABLE Payments (
    PaymentId INT PRIMARY KEY IDENTITY(1,1),
    BookingId INT NOT NULL,
    RazorpayOrderId NVARCHAR(100) NOT NULL,
    RazorpayPaymentId NVARCHAR(100),
    RazorpaySignature NVARCHAR(200),
    Amount DECIMAL(10,2) NOT NULL,
    Currency NVARCHAR(10) DEFAULT 'INR',
    PaymentStatus NVARCHAR(20) NOT NULL, -- Created, Authorized, Captured, Failed, Refunded
    PaymentMethod NVARCHAR(50),
    RefundId NVARCHAR(100),
    RefundAmount DECIMAL(10,2),
    RefundStatus NVARCHAR(20), -- Pending, Processed, Failed
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId)
);

-- 4. Waiting List Table
CREATE TABLE WaitingList (
    WaitingListId INT PRIMARY KEY IDENTITY(1,1),
    MatchId INT NOT NULL,
    PlayerName NVARCHAR(100) NOT NULL,
    MobileNumber NVARCHAR(15) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    NumberOfPlayers INT NOT NULL DEFAULT 1,
    Position INT NOT NULL, -- Queue position
    Status NVARCHAR(20) DEFAULT 'Active', -- Active, Notified, Converted, Expired
    NotifiedAt DATETIME,
    JoinedAt DATETIME DEFAULT GETDATE(),
    ExpiryTime DATETIME, -- Time until slot offer expires
    FOREIGN KEY (MatchId) REFERENCES Matches(MatchId)
);

-- 5. Admin Users Table (Simple authentication)
CREATE TABLE AdminUsers (
    AdminId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    LastLoginAt DATETIME
);

-- 6. Notifications Log Table
CREATE TABLE NotificationLogs (
    NotificationId INT PRIMARY KEY IDENTITY(1,1),
    BookingId INT,
    MatchId INT,
    NotificationType NVARCHAR(20) NOT NULL, -- Email, WhatsApp
    Recipient NVARCHAR(100) NOT NULL,
    Message NVARCHAR(MAX),
    Status NVARCHAR(20) NOT NULL, -- Sent, Failed, Pending
    SentAt DATETIME,
    ErrorMessage NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId),
    FOREIGN KEY (MatchId) REFERENCES Matches(MatchId)
);

-- Indexes for better performance
CREATE INDEX IX_Matches_MatchDate ON Matches(MatchDate);
CREATE INDEX IX_Matches_IsActive ON Matches(IsActive);
CREATE INDEX IX_Bookings_MatchId ON Bookings(MatchId);
CREATE INDEX IX_Bookings_MobileNumber ON Bookings(MobileNumber);
CREATE INDEX IX_Bookings_Email ON Bookings(Email);
CREATE INDEX IX_Bookings_BookingStatus ON Bookings(BookingStatus);
CREATE INDEX IX_Bookings_PaymentStatus ON Bookings(PaymentStatus);
CREATE INDEX IX_WaitingList_MatchId ON WaitingList(MatchId);
CREATE INDEX IX_WaitingList_Status ON WaitingList(Status);
CREATE INDEX IX_Payments_RazorpayOrderId ON Payments(RazorpayOrderId);

-- Insert default admin user (password: Admin@123 - should be hashed in application)
-- Note: This is placeholder, actual password hashing will be done in .NET Core
INSERT INTO AdminUsers (Username, PasswordHash, Email) 
VALUES ('admin', 'PLACEHOLDER_HASH', 'admin@wfc.com');

GO