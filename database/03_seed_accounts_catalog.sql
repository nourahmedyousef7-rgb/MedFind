USE MedFind
GO

--AREAS
SET IDENTITY_INSERT Area ON;
INSERT INTO Area(area_id,name,city) VALUES
(1,'Dokki','Giza'),
(2,'Mohandeseen','Giza'),
(3,'Nasr City','Cairo'),
(4,'Maadi','Cairo'),
(5,'Zamalek','Cairo'),
(6,'Shubra','Cairo'),
(7,'Agouza','Giza'),
(8,'Heliopolis','Cairo'),
(9,'Haram','Giza'),
(10,'6th of October','Giza'),
(11,'Downtown','Cairo'),
(12,'New Cairo','Cairo');
SET IDENTITY_INSERT Area OFF;
GO

--ACTIVE INGREDIENTS
SET IDENTITY_INSERT ActiveIngredient ON;
INSERT INTO ActiveIngredient(ingredient_id,name) VALUES
(1,'Paracetamol'),
(2,'Ibuprofen'),
(3,'Amoxicillin'),
(4,'Amoxicillin + Clavulanic acid'),
(5,'Azithromycin'),
(6,'Metformin'),
(7,'Bisoprolol'),
(8,'Amlodipine'),
(9,'Atorvastatin'),
(10,'Omeprazole'),
(11,'Diclofenac'),
(12,'Cetirizine'),
(13,'Salbutamol'),
(14,'Insulin glargine'),
(15,'Levothyroxine'),
(16,'Losartan + Hydrochlorothiazide'),
(17,'Ciprofloxacin'),
(18,'Pantoprazole'),
(19,'Clarithromycin'),
(20,'Sitagliptin + Metformin');
SET IDENTITY_INSERT ActiveIngredient OFF;
GO

--MEDICINES
SET IDENTITY_INSERT Medicine ON;
INSERT INTO Medicine(medicine_id, name,ingredient_id,strength,form,requires_prescription,in_shortage) VALUES
 (1,  'Panadol',     1,  '500 mg',     'Tablet',  0, 0),
 (2,  'Cetal',       1,  '500 mg',     'Tablet',  0, 0),
 (3,  'Abimol',      1,  '500 mg',     'Tablet',  0, 1),
 (4,  'Panadol',     1,  '1000 mg',    'Tablet',  0, 0),
 (5,  'Brufen',      2,  '400 mg',     'Tablet',  0, 0),
 (6,  'Advil',       2,  '400 mg',     'Tablet',  0, 0),
 (7,  'Brufen',      2,  '600 mg',     'Tablet',  0, 0),
 (8,  'Amoxil',      3,  '500 mg',     'Capsule', 1, 0),
 (9,  'Hiconcil',    3,  '500 mg',     'Capsule', 1, 0),
 (10, 'Augmentin',   4,  '1 g',        'Tablet',  1, 1),
 (11, 'Hibiotic',    4,  '1 g',        'Tablet',  1, 0),
 (12, 'Zithromax',   5,  '500 mg',     'Tablet',  1, 0),
 (13, 'Azithrocin',  5,  '500 mg',     'Tablet',  1, 0),
 (14, 'Glucophage',  6,  '500 mg',     'Tablet',  1, 0),
 (15, 'Cidophage',   6,  '500 mg',     'Tablet',  1, 0),
 (16, 'Concor',      7,  '5 mg',       'Tablet',  1, 0),
 (17, 'Bisocor',     7,  '5 mg',       'Tablet',  1, 0),
 (18, 'Norvasc',     8,  '5 mg',       'Tablet',  1, 0),
 (19, 'Amlor',       8,  '5 mg',       'Capsule', 1, 0),
 (20, 'Lipitor',     9,  '20 mg',      'Tablet',  1, 0),
 (21, 'Tarden',      9,  '20 mg',      'Tablet',  1, 0),
 (22, 'Losec',       10, '20 mg',      'Capsule', 0, 0),
 (23, 'Risek',       10, '20 mg',      'Capsule', 0, 0),
 (24, 'Cataflam',    11, '50 mg',      'Tablet',  0, 0),
 (25, 'Voltaren',    11, '50 mg',      'Tablet',  0, 0),
 (26, 'Zyrtec',      12, '10 mg',      'Tablet',  0, 0),
 (27, 'Alerid',      12, '10 mg',      'Tablet',  0, 0),
 (28, 'Ventolin',    13, '100 mcg',    'Inhaler', 0, 0),
 (29, 'Lantus',      14, '100 IU/mL',  'Pen',     1, 1),
 (30, 'Basaglar',    14, '100 IU/mL',  'Pen',     1, 0),
 (31, 'Eltroxin',    15, '100 mcg',    'Tablet',  1, 1),
 (32, 'Euthyrox',    15, '100 mcg',    'Tablet',  1, 0),
 (33, 'Cozaar Plus', 16, '50/12.5 mg', 'Tablet',  1, 0),
 (34, 'Ciprofar',    17, '500 mg',     'Tablet',  1, 0),
 (35, 'Ciproxin',    17, '500 mg',     'Tablet',  1, 0),
 (36, 'Controloc',   18, '40 mg',      'Tablet',  0, 0),
 (37, 'Pantozol',    18, '40 mg',      'Tablet',  0, 0),
 (38, 'Klacid',      19, '500 mg',     'Tablet',  1, 0),
 (39, 'Janumet',     20, '50/500 mg',  'Tablet',  1, 0);
 SET IDENTITY_INSERT Medicine OFF;
 GO

 -- REORDER LEVELS (low-stock threshold per medicine; the rest keep the default 5)
UPDATE Medicine SET reorder_level = 15 WHERE medicine_id IN (1, 2, 4, 5, 6, 7);          -- common painkillers
UPDATE Medicine SET reorder_level = 10 WHERE medicine_id IN (14, 15, 16, 17, 18, 19, 20, 21,
                                                             29, 30, 31, 32, 33, 39);      -- chronic medicines
GO

 -- ADMINS (first admin only; password Admin@123, stored as its PBKDF2 hash)
SET IDENTITY_INSERT [User] ON;
INSERT INTO [User] (user_id, username, password_hash, role) VALUES
 (1, 'admin', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$GKP4+wiBqheRLm/5t9mhnv0QNaYDJnz8msfJiQNEr+8=', 'Admin');
SET IDENTITY_INSERT [User] OFF;
GO