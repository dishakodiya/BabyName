-- Create Users table
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    UserName NVARCHAR(100) NOT NULL,
    Password NVARCHAR(255) NOT NULL,
    --Role NVARCHAR(50) NOT NULL CHECK (Role IN ('Admin', 'User')),
    Role NVARCHAR(50) NOT NULL,
    Created DATE DEFAULT GETDATE(),
    Modified DATE,
);

-- Create Categories table
CREATE TABLE Categories (
    CategoryID INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL, -- e.g., Modern, 
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    Created DATE DEFAULT GETDATE(),
    Modified DATE,

);
select * from Categories
-- Create Religion table
CREATE TABLE Religions (
    ReligionID INT PRIMARY KEY IDENTITY(1,1),
    ReligionName NVARCHAR(100) NOT NULL ,
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    Created DATE DEFAULT GETDATE(),
    Modified DATE

);
-- Create BabyNames table
CREATE TABLE BabyNames(
    NameID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Meaning NVARCHAR(255),
    Religion NVARCHAR(100),
    ReligionID INT FOREIGN KEY REFERENCES Religions(ReligionID),
    GenderName NVARCHAR(10),
    CategoryName NVARCHAR(100),
    CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    Created DATE DEFAULT GETDATE(),
    Modified DATE
);

-- Create CategorieWeisNames table
CREATE TABLE CategorieWeisNames (
    CategorieWeisNamesID INT PRIMARY KEY IDENTITY(1,1),
    NameID INT FOREIGN KEY REFERENCES BabyNames(NameID),
    Name NVARCHAR(100) NOT NULL,
    CategoryName NVARCHAR(100),
    CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    Created DATE DEFAULT GETDATE(),
    Modified DATE
)

-- Create ReligionsWeisNames table
CREATE TABLE ReligionsWeisNames (
    ReligionsWeisNamesID INT PRIMARY KEY IDENTITY(1,1),
    NameID INT FOREIGN KEY REFERENCES BabyNames(NameID),
    Name NVARCHAR(100) NOT NULL,
    Religion NVARCHAR(100),
    ReligionID INT FOREIGN KEY REFERENCES Religions(ReligionID),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    Created DATE DEFAULT GETDATE(),
    Modified DATE
)

-- Create ZodiacSigns table

CREATE TABLE ZodiacSigns (
    ZodiacSignID INT PRIMARY KEY IDENTITY(1,1),
--    SignName NVARCHAR(50) NOT NULL, -- e.g., Aries, Taurus
    Element NVARCHAR(50), -- e.g., Fire, Water
    ImageURL NVARCHAR(MAX), -- e.g., /images/zodiac/aries.png,
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    Created DATE DEFAULT GETDATE(),
    Modified DATE

);

CREATE TABLE FavoriteBabyNames (
    FavoriteID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    NameID INT NOT NULL FOREIGN KEY REFERENCES BabyNames(NameID),
    Created DATE DEFAULT GETDATE(),
    Modified DATE

);