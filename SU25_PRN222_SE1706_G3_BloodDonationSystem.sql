CREATE DATABASE SU25_PRN222_SE1706_G3_BloodDonationSystem
USE SU25_PRN222_SE1706_G3_BloodDonationSystem
CREATE TABLE [dbo].[System.UserAccount] (
    UserAccountID INT IDENTITY(1,1) PRIMARY KEY,
    UserName NVARCHAR(50) NOT NULL,
    [Password] NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    Phone NVARCHAR(50) NOT NULL,
    EmployeeCode NVARCHAR(50) NOT NULL,
    RoleId INT NOT NULL,
    RequestCode NVARCHAR(50) NULL,
    CreatedDate DATETIME NULL,
    ApplicationCode NVARCHAR(50) NULL,
    CreatedBy NVARCHAR(50) NULL,
    ModifiedDate DATETIME NULL,
    ModifiedBy NVARCHAR(50) NULL,
    IsActive BIT NOT NULL
);

CREATE TABLE BloodGroupHienNH (
	BloodGroupHienNHID INT PRIMARY KEY,
	BloodGroupName NVARCHAR(50)
);

CREATE TABLE BloodComponentAnNHN (
	BloodComponentAnNHNID INT PRIMARY KEY,
	BloodComponentName NVARCHAR(50)
); 

CREATE TABLE BloodDonationRegistrationHienNH (
	RegistrationHienNHID INT PRIMARY KEY,
	UserAccountID INT FOREIGN KEY REFERENCES UserAccount(UserAccountID),
	  BloodGroupHienNHID INT FOREIGN KEY REFERENCES BloodGroupHienNH(BloodGroupHienNHID),         
    BloodComponentAnNHNID INT FOREIGN KEY REFERENCES BloodComponentAnNHN(BloodComponentAnNHNID), 
	ReadyToDonateDate DATETIME,
	AmountInML INT,
	IsVaccinatedCovid19 BIT,
	HasChronicDisease BIT,
	DonationLocation NVARCHAR(100),
	BirthYear VARCHAR(5),
	Gender NVARCHAR(10),
	[Weight] DECIMAL(9,2),
	LastDonationDate DATETIME NULL,
	CreatedDate DATETIME,
	[Status] BIT
);



CREATE TABLE BloodSeekersDatTV (
    BloodSeekersDatTVID INT PRIMARY KEY IDENTITY,
    UserAccountID INT FOREIGN KEY REFERENCES [dbo].[System.UserAccount](UserAccountID),
    BloodGroupHienNHID INT FOREIGN KEY REFERENCES BloodGroupHienNH(BloodGroupHienNHID),    
    Gender NVARCHAR(20),
    Notes NVARCHAR(MAX),
    [Status] BIT,           
    DesiredSearchRadius DECIMAL(9,2),
    DateOfBirth DATE,
    IsSeeker BIT,
    RequestedDate DATETIME,
    QuantityNeeded INT
);

CREATE TABLE UserLocationsDatTV (
    UserLocationsDatTVID INT PRIMARY KEY IDENTITY,
    BloodSeekersDatTVID INT UNIQUE,
    [Address] NVARCHAR(255),
    LocationType NVARCHAR(100),
    Latitude DECIMAL(9,6),
    Longitude DECIMAL(9,6),
    
    CONSTRAINT FK_UserLocationsDatTV_BloodSeekersDatTVID
    FOREIGN KEY (BloodSeekersDatTVID)
    REFERENCES BloodSeekersDatTV(BloodSeekersDatTVID)
    ON DELETE CASCADE
);


CREATE TABLE UrgencyLevelPhatTD (
	UrgencyPhatTDID INT PRIMARY KEY,
	UrgencyName NVARCHAR(20)
);


CREATE TABLE EmergencyRequestPhatTD (
    EmergencyRequestPhatTDID NVARCHAR(50) PRIMARY KEY,
    RequesterID INT FOREIGN KEY REFERENCES UserAccount(UserAccountID),         
    BloodGroupHienNHID INT FOREIGN KEY REFERENCES BloodGroupHienNH(BloodGroupHienNHID),         
    BloodComponentAnNHNID INT FOREIGN KEY REFERENCES BloodComponentAnNHN(BloodComponentAnNHNID), 
    QuantityNeeded INT,
    UrgencyPhatTDID INT FOREIGN KEY REFERENCES UrgencyLevelPhatTD(UrgencyPhatTDID),      
    HospitalName NVARCHAR(255),
    HospitalAddress NVARCHAR(255),
    ContactPhone NVARCHAR(20),
    AdditionalNotes NVARCHAR(MAX),
    [Status] nvarchar(255),
	IsDelete bit, 
    RequestAt DATETIME,
    LastUpdateAt DATETIME
);


CREATE TABLE BloodInventoryNguyenTT (
    InventoryNguyenTTID INT PRIMARY KEY IDENTITY(1,1),
    BloodGroupHienNHID INT FOREIGN KEY REFERENCES BloodGroupHienNH(BloodGroupHienNHID),           
    BloodComponentAnNHNID INT FOREIGN KEY REFERENCES BloodComponentAnNHN(BloodComponentAnNHNID),
    BloodQuantity INT,
    ImportDate DATE,
    ExpiryDate DATE,
    IsAvailableBlood BIT,
    Note NVARCHAR(255)
);

CREATE TABLE BloodStorageLogNguyenTT (
    LogNguyenTTID INT PRIMARY KEY IDENTITY(1,1),
    UserAccountID INT FOREIGN KEY REFERENCES UserAccount(UserAccountID),      
    InventoryID INT FOREIGN KEY REFERENCES BloodInventoryNguyenTT(InventoryNguyenTTID),
    Quantity INT,
    ActionType NVARCHAR(10),    
    ActionDate DATE,
    Note NVARCHAR(255)
);

CREATE TABLE BloodRequestAnNHN (
    BloodRequestAnNHNID INT PRIMARY KEY IDENTITY(1,1),
    UserAccountID INT FOREIGN KEY REFERENCES UserAccount(UserAccountID),
    BloodGroupHienNHID INT FOREIGN KEY REFERENCES BloodGroupHienNH(BloodGroupHienNHID),
    BloodComponentAnNHNID INT FOREIGN KEY REFERENCES BloodComponentAnNHN(BloodComponentAnNHNID),
    Quantity INT,
    RequestDate DATETIME,
    Status NVARCHAR(50),
    Note NVARCHAR(100),
    MatchedDonorID INT FOREIGN KEY REFERENCES UserAccount(UserAccountID),
    DeliveryAddress NVARCHAR(50)
);

CREATE TABLE BloodCompatibilityRulesAnNHN (
    RuleID INT PRIMARY KEY IDENTITY(1,1),
    RecipientBloodType NVARCHAR(100),
    BloodComponentAnNHNID INT FOREIGN KEY REFERENCES BloodComponentAnNHN(BloodComponentAnNHNID),
    CompatibleBloodType NVARCHAR(100)
);

-- Không đụng vào
SET IDENTITY_INSERT UserAccount ON;

INSERT INTO UserAccount (
    UserAccountID, UserName, [Password], FullName, Email, Phone, EmployeeCode,
    RoleId, RequestCode, CreatedDate, ApplicationCode, CreatedBy, ModifiedDate, ModifiedBy, IsActive
) VALUES 
(1, N'acc', N'@a', N'Accountant', N'Accountant@', N'0913652742', N'000001', 2, NULL, NULL, NULL, NULL, NULL, NULL, 1),
(2, N'auditor', N'@a', N'Internal Auditor', N'InternalAuditor@', N'0972224568', N'000002', 3, NULL, NULL, NULL, NULL, NULL, NULL, 1),
(3, N'chiefacc', N'@a', N'Chief Accountant', N'ChiefAccountant@', N'0902927373', N'000003', 1, NULL, NULL, NULL, NULL, NULL, NULL, 1);

SET IDENTITY_INSERT UserAccount OFF;




INSERT INTO BloodSeekersDatTV 
(BloodSeekersDatTVID, UserAccountID, BloodGroupHienNHID, Gender, Notes, [Status], DesiredSearchRadius, DateOfBirth, IsSeeker, RequestedDate, QuantityNeeded)
VALUES 
(1, 1, 1, N'Male', N'Urgent need due to traffic accident.', 1, 10.0, '1990-01-01', 1, GETDATE(), 500),
(2, 2, 5, N'Female', N'Patient requires transfusion due to severe anemia.', 1, 5.5, '1985-06-15', 1, GETDATE(), 300),
(3, 3, 7, N'Male', N'Child with internal bleeding, requires support.', 0, 20.0, '2000-03-20', 1, GETDATE(), 450);


INSERT INTO UserLocationsDatTV 
(UserLocationsDatTVID, BloodSeekersDatTVID, [Address], LocationType, Latitude, Longitude)
VALUES
(1, 1, N'Cho Ray Hospital, District 5, Ho Chi Minh City', N'Hospital', 10.762622, 106.660172),
(2, 2, N'Bach Mai Hospital, Hanoi', N'Hospital', 21.002221, 105.841171),
(3, 3, N'Hue Central Hospital', N'Hospital', 16.463713, 107.590866);



-- Bảng lưu trữ ID tạm thời
DECLARE @SeekerIDs TABLE (BloodSeekersDatTVID INT);

INSERT INTO BloodSeekersDatTV (
    UserAccountID, BloodGroupHienNHID, Gender, Notes, [Status],
    DesiredSearchRadius, DateOfBirth, IsSeeker, RequestedDate, QuantityNeeded
)
OUTPUT INSERTED.BloodSeekersDatTVID INTO @SeekerIDs
VALUES (2, 2, N'Nữ', N'Đang cần máu tại TP.HCM', 1, 8.5, '1990-06-15', 1, GETDATE(), 1);

-- 3
INSERT INTO BloodSeekersDatTV (
    UserAccountID, BloodGroupHienNHID, Gender, Notes, [Status],
    DesiredSearchRadius, DateOfBirth, IsSeeker, RequestedDate, QuantityNeeded
)
OUTPUT INSERTED.BloodSeekersDatTVID INTO @SeekerIDs
VALUES (3, 3, N'Nam', N'Tham gia chiến dịch hiến máu', 0, 10.0, '1988-11-10', 0, GETDATE(), 0);

-- 4
INSERT INTO BloodSeekersDatTV (
    UserAccountID, BloodGroupHienNHID, Gender, Notes, [Status],
    DesiredSearchRadius, DateOfBirth, IsSeeker, RequestedDate, QuantityNeeded
)
OUTPUT INSERTED.BloodSeekersDatTVID INTO @SeekerIDs
VALUES (2, 3, N'Nữ', N'Cần máu O+', 1, 15.0, '1992-01-01', 1, GETDATE(), 3);

-- 5
INSERT INTO BloodSeekersDatTV (
    UserAccountID, BloodGroupHienNHID, Gender, Notes, [Status],
    DesiredSearchRadius, DateOfBirth, IsSeeker, RequestedDate, QuantityNeeded
)
OUTPUT INSERTED.BloodSeekersDatTVID INTO @SeekerIDs
VALUES (3, 2, N'Khác', N'Máu hiếm, cần hỗ trợ gấp', 1, 20.0, '1985-12-30', 1, GETDATE(), 4);


-- Lặp qua từng ID vừa chèn để chèn location

DECLARE @i INT = 1, @id INT;

WHILE @i <= 3
BEGIN
    SELECT @id = (SELECT BloodSeekersDatTVID FROM (
        SELECT BloodSeekersDatTVID, ROW_NUMBER() OVER (ORDER BY BloodSeekersDatTVID) AS rn
        FROM @SeekerIDs
    ) AS temp WHERE rn = @i);

    INSERT INTO UserLocationsDatTV (
        BloodSeekersDatTVID, [Address], LocationType, Latitude, Longitude
    )
    VALUES (
        @id,
        CONCAT(N'Địa chỉ mẫu số ', @i),
        N'Nhà riêng',
        21.0 + @i * 0.01,    -- ví dụ thay đổi chút theo từng người
        105.8 + @i * 0.01
    );

    SET @i = @i + 1;
END
