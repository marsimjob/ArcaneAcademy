CREATE DATABASE ArcaneAcademy;
GO
USE ArcaneAcademy;
GO

-- The Students of the Arts
CREATE TABLE Mages (
    Mage_Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    House NVARCHAR(50) NOT NULL, -- e.g., 'Shadowflame', 'Starweaver'
    Mana_Level INT DEFAULT 100
);

-- The Ancient Studies
CREATE TABLE Spells (
    Spell_Id INT IDENTITY(1,1) PRIMARY KEY,
    Subject NVARCHAR(100) NOT NULL UNIQUE, -- e.g., 'Alchemy', 'Dark Arts'
    Difficulty_Level INT CHECK (Difficulty_Level BETWEEN 1 AND 10)
);

-- The Enrollment Scroll (Junction Table)
CREATE TABLE ClassRoster (
    Enrollment_Id INT IDENTITY(1,1) PRIMARY KEY,
    Mage_Id INT NOT NULL,
    Spell_Id INT NOT NULL,
    CONSTRAINT FK_Mage FOREIGN KEY (Mage_Id) REFERENCES Mages(Mage_Id),
    CONSTRAINT FK_Spell FOREIGN KEY (Spell_Id) REFERENCES Spells(Spell_Id),
    CONSTRAINT UQ_Single_Study UNIQUE (Mage_Id, Spell_Id)
);
GO