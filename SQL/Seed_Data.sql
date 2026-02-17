USE ArcaneAcademy;
GO

-- Insert the 10 magical courses
INSERT INTO Spells (Subject, Difficulty_Level)
VALUES
('Svartkonstförsvar', 5),
('Alkemins Grunder', 3),
('Stjärntydning', 4),
('Elementär Eldmagi', 6),
('Telepati & Tankeläsning', 8),
('Örtlära & Brygder', 2),
('Portalkonst', 7),
('Nekromanti (Förbjuden)', 10),
('Drakridning', 9),
('Tidsmanipulation', 10);
GO

-- Insert sample mages (using the correct house names from the UI)
INSERT INTO Mages (Name, House, Mana_Level)
VALUES
('Lesthis Rowford', 'Earthshroud', 75),
('Atrecus Falkstork', 'Stormweaver', 81),
('Jehinna Revertall', 'Shadowmere', 78),
('Elara Brightveil', 'Sunfire', 92),
('Dorian Mistwalker', 'Aetherion', 64);
GO

-- Enroll some mages in courses
INSERT INTO ClassRoster (Mage_Id, Spell_Id)
VALUES
(1, 6),  -- Lesthis -> Örtlära & Brygder
(1, 2),  -- Lesthis -> Alkemins Grunder
(2, 4),  -- Atrecus -> Elementär Eldmagi
(3, 1),  -- Jehinna -> Svartkonstförsvar
(3, 8),  -- Jehinna -> Nekromanti (Förbjuden)
(4, 3),  -- Elara -> Stjärntydning
(5, 7);  -- Dorian -> Portalkonst
GO
