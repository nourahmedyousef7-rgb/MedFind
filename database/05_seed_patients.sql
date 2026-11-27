-- 05_seed_patients.sql  (Nour, Member 2)
-- Patients 1000-1021, reservations, prescriptions, ratings, availability alerts,
-- and medicine alternatives. Load after 03 and 04.
-- Every sample user has the password Test@123, stored as its hash.
USE MedFind
GO

-- PATIENT ACCOUNTS
SET IDENTITY_INSERT [User] ON;
INSERT INTO [User] (user_id, username, password_hash, role, area_id) VALUES
 (1000, 'sara.m', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 1),
 (1001, 'mohamed.h', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 2),
 (1002, 'nourhan.a', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 3),
 (1003, 'ali.s', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 4),
 (1004, 'hana.f', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 5),
 (1005, 'mostafa.a', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 6),
 (1006, 'malak.t', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 7),
 (1007, 'ziad.w', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 8),
 (1008, 'habiba.e', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 9),
 (1009, 'adham.n', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 10),
 (1010, 'jana.s', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 11),
 (1011, 'seif.e', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 12),
 (1012, 'rana.m', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 1),
 (1013, 'hamza.h', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 2),
 (1014, 'lina.b', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 3),
 (1015, 'yehia.s', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 4),
 (1016, 'menna.m', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 5),
 (1017, 'marwan.s', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 6),
 (1018, 'esraa.r', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 7),
 (1019, 'fady.a', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 8),
 (1020, 'shahd.h', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 9),
 (1021, 'omar.l', 'PBKDF2$10000$AQIDBAUGBwgJCgsMDQ4PEA==$g0dS5CSnDtXgRm/3jGuIVwZRiIYQy30Ou5sdpxyUP4E=', 'Patient', 10);
SET IDENTITY_INSERT [User] OFF;
GO

INSERT INTO Patient (user_id, full_name, phone) VALUES
 (1000, 'Sara Mahmoud', '01046094290'),
 (1001, 'Mohamed Hassan', '01095153029'),
 (1002, 'Nourhan Adel', '01044970682'),
 (1003, 'Ali Samir', '01091628191'),
 (1004, 'Hana Fouad', '01118941925'),
 (1005, 'Mostafa Ashraf', '01226331285'),
 (1006, 'Malak Tawfik', '01511549722'),
 (1007, 'Ziad Wahba', '01284231009'),
 (1008, 'Habiba Emad', '01545951526'),
 (1009, 'Adham Naguib', '01115798969'),
 (1010, 'Jana Salah', '01124690326'),
 (1011, 'Seif Ezzat', '01145150991'),
 (1012, 'Rana Magdy', '01034313000'),
 (1013, 'Hamza Helmy', '01151874911'),
 (1014, 'Lina Badawy', '01281281134'),
 (1015, 'Yehia Sabry', '01148917884'),
 (1016, 'Menna Morsy', '01577120755'),
 (1017, 'Marwan Shawky', '01146308897'),
 (1018, 'Esraa Rizk', '01212437810'),
 (1019, 'Fady Aziz', '01214959258'),
 (1020, 'Shahd Hegazy', '01012474155'),
 (1021, 'Omar Lotfy', '01179019441');
GO

-- RESERVATIONS: each points to a real batch from 04 (pharmacy_id, medicine_id, batch_no).
-- Past ones are spread over Aug-Nov 2026 with a 24-hour deadline. Three are Active with
-- a passed deadline, so they show as Expired. The last three are Active right now:
-- their created_at is the moment the file is run and their deadline is a day later.
SET IDENTITY_INSERT Reservation ON;
INSERT INTO Reservation (reservation_id, patient_id, pharmacy_id, medicine_id, batch_no, quantity,
                         created_at, deadline, status) VALUES
 (1, 1005, 11, 38, 1, 1, '2026-08-05 13:45', '2026-08-06 13:45', 'Collected'),
 (2, 1010, 19, 23, 1, 3, '2026-08-08 16:45', '2026-08-09 16:45', 'Collected'),
 (3, 1015, 8, 35, 1, 3, '2026-08-11 18:30', '2026-08-12 18:30', 'Collected'),
 (4, 1020, 15, 32, 1, 1, '2026-08-14 13:30', '2026-08-15 13:30', 'Collected'),
 (5, 1003, 8, 16, 1, 2, '2026-08-17 12:45', '2026-08-18 12:45', 'Collected'),
 (6, 1008, 15, 8, 1, 1, '2026-08-20 12:00', '2026-08-21 12:00', 'Collected'),
 (7, 1013, 3, 1, 1, 1, '2026-08-23 14:45', '2026-08-24 14:45', 'Collected'),
 (8, 1018, 12, 7, 1, 3, '2026-08-26 11:45', '2026-08-27 11:45', 'Collected'),
 (9, 1001, 3, 1, 1, 3, '2026-08-29 14:15', '2026-08-30 14:15', 'Collected'),
 (10, 1006, 12, 8, 1, 1, '2026-09-01 10:45', '2026-09-02 10:45', 'Collected'),
 (11, 1011, 20, 9, 1, 1, '2026-09-03 14:45', '2026-09-04 14:45', 'Collected'),
 (12, 1016, 9, 2, 1, 3, '2026-09-06 15:30', '2026-09-07 15:30', 'Collected'),
 (13, 1021, 18, 5, 1, 2, '2026-09-09 13:00', '2026-09-10 13:00', 'Collected'),
 (14, 1004, 9, 38, 1, 1, '2026-09-12 15:15', '2026-09-13 15:15', 'Collected'),
 (15, 1009, 18, 5, 1, 2, '2026-09-15 16:00', '2026-09-16 16:00', 'Collected'),
 (16, 1014, 5, 36, 1, 1, '2026-09-18 18:15', '2026-09-19 18:15', 'Collected'),
 (17, 1019, 14, 12, 1, 2, '2026-09-21 10:00', '2026-09-22 10:00', 'Collected'),
 (18, 1002, 5, 12, 1, 3, '2026-09-24 12:45', '2026-09-25 12:45', 'Collected'),
 (19, 1007, 13, 9, 1, 2, '2026-09-27 16:00', '2026-09-28 16:00', 'Collected'),
 (20, 1012, 1, 30, 1, 3, '2026-09-30 13:00', '2026-10-01 13:00', 'Collected'),
 (21, 1017, 11, 36, 1, 2, '2026-10-02 12:45', '2026-10-03 12:45', 'Collected'),
 (22, 1000, 1, 16, 2, 2, '2026-10-05 17:15', '2026-10-06 17:15', 'Collected'),
 (23, 1005, 11, 11, 1, 1, '2026-10-08 19:15', '2026-10-09 19:15', 'Collected'),
 (24, 1010, 19, 23, 1, 3, '2026-10-11 18:45', '2026-10-12 18:45', 'Collected'),
 (25, 1015, 8, 16, 1, 3, '2026-10-14 18:15', '2026-10-15 18:15', 'Cancelled'),
 (26, 1020, 16, 12, 1, 3, '2026-10-17 18:00', '2026-10-18 18:00', 'Cancelled'),
 (27, 1003, 8, 34, 1, 1, '2026-10-20 13:00', '2026-10-21 13:00', 'Cancelled'),
 (28, 1008, 15, 8, 1, 1, '2026-10-23 12:30', '2026-10-24 12:30', 'Cancelled'),
 (29, 1013, 4, 33, 1, 3, '2026-10-26 17:00', '2026-10-27 17:00', 'Cancelled'),
 (30, 1018, 12, 7, 1, 2, '2026-10-29 18:15', '2026-10-30 18:15', 'Cancelled'),
 (31, 1001, 3, 36, 1, 1, '2026-10-31 10:45', '2026-11-01 10:45', 'Rejected'),
 (32, 1006, 12, 30, 1, 3, '2026-11-03 18:00', '2026-11-04 18:00', 'Rejected'),
 (33, 1011, 20, 23, 1, 2, '2026-11-06 11:45', '2026-11-07 11:45', 'Rejected'),
 (34, 1016, 9, 13, 1, 3, '2026-11-09 14:15', '2026-11-10 14:15', 'Rejected'),
 (35, 1021, 18, 19, 1, 3, '2026-11-12 13:15', '2026-11-13 13:15', 'Active'),
 (36, 1004, 9, 8, 1, 2, '2026-11-15 17:45', '2026-11-16 17:45', 'Active'),
 (37, 1009, 17, 14, 1, 1, '2026-11-18 17:30', '2026-11-19 17:30', 'Active'),
 (38, 1000, 1, 16, 2, 2, GETDATE(), GETDATE() + 1, 'Active'),
 (39, 1003, 1, 1, 1, 2, GETDATE(), GETDATE() + 1, 'Active'),
 (40, 1007, 2, 17, 1, 2, GETDATE(), GETDATE() + 1, 'Active');
SET IDENTITY_INSERT Reservation OFF;
GO

-- PRESCRIPTIONS: recorded when a prescription-only medicine was collected
INSERT INTO Prescription (reservation_id, doctor_name, prescription_date) VALUES
 (1, 'Dr. Sameh Zaki', '2026-08-01'),
 (3, 'Dr. Nevine Kamel', '2026-08-07'),
 (4, 'Dr. Hesham Fawzy', '2026-08-09'),
 (5, 'Dr. Amira Lotfy', '2026-08-14'),
 (6, 'Dr. Hesham Fawzy', '2026-08-16'),
 (10, 'Dr. Hesham Fawzy', '2026-08-29'),
 (11, 'Dr. Nevine Kamel', '2026-09-02'),
 (14, 'Dr. Ayman Shaker', '2026-09-08'),
 (17, 'Dr. Sameh Zaki', '2026-09-17'),
 (18, 'Dr. Amira Lotfy', '2026-09-22'),
 (19, 'Dr. Hesham Fawzy', '2026-09-22'),
 (20, 'Dr. Hesham Fawzy', '2026-09-28'),
 (22, 'Dr. Ayman Shaker', '2026-10-02'),
 (23, 'Dr. Sameh Zaki', '2026-10-06');
GO

-- RATINGS: only on Collected reservations, at most one each
INSERT INTO Rating (reservation_id, stars, comment, created_at) VALUES
 (1, 4, 'Fast service', '2026-08-06 15:45'),
 (2, 4, 'Friendly pharmacist', '2026-08-09 18:45'),
 (3, 5, NULL, '2026-08-12 20:30'),
 (4, 4, 'Had it ready when I arrived', '2026-08-15 15:30'),
 (5, 4, 'A bit crowded', '2026-08-18 14:45'),
 (6, 3, NULL, '2026-08-21 14:00'),
 (7, 4, 'Good prices', '2026-08-24 16:45'),
 (8, 4, 'Waited a while', '2026-08-27 13:45'),
 (9, 4, 'Very helpful', '2026-08-30 16:15'),
 (10, 4, NULL, '2026-09-02 12:45'),
 (11, 4, 'Clean and organised', '2026-09-04 16:45'),
 (12, 5, 'Will come back', '2026-09-07 17:30'),
 (13, 5, 'Fast service', '2026-09-10 15:00'),
 (14, 5, 'Friendly pharmacist', '2026-09-13 17:15'),
 (15, 5, NULL, '2026-09-16 18:00'),
 (16, 4, 'Had it ready when I arrived', '2026-09-19 20:15'),
 (17, 5, 'A bit crowded', '2026-09-22 12:00'),
 (18, 4, NULL, '2026-09-25 14:45'),
 (19, 5, 'Good prices', '2026-09-28 18:00'),
 (20, 4, 'Waited a while', '2026-10-01 15:00'),
 (21, 3, 'Very helpful', '2026-10-03 14:45');
GO

-- AVAILABILITY ALERTS
-- 1-10: active, and the medicine is now in stock in that area (they appear as notifications)
-- 11-17: active, still waiting (nobody in the area has the medicine)
-- 18-20: dismissed by the patient
-- 21-24: fulfilled, they led to a reservation (reservation_id set)
SET IDENTITY_INSERT AvailabilityAlert ON;
INSERT INTO AvailabilityAlert (alert_id, patient_id, medicine_id, area_id, created_at, active,
                               reservation_id) VALUES
 (1, 1000, 16, 1, '2026-11-03 18:00', 1, NULL),
 (2, 1001, 34, 2, '2026-11-04 18:00', 1, NULL),
 (3, 1002, 1, 3, '2026-11-05 18:00', 1, NULL),
 (4, 1004, 26, 5, '2026-11-06 18:00', 1, NULL),
 (5, 1005, 26, 6, '2026-11-07 18:00', 1, NULL),
 (6, 1008, 8, 9, '2026-11-08 18:00', 1, NULL),
 (7, 1009, 12, 10, '2026-11-09 18:00', 1, NULL),
 (8, 1012, 17, 1, '2026-11-10 18:00', 1, NULL),
 (9, 1013, 34, 2, '2026-11-11 18:00', 1, NULL),
 (10, 1016, 13, 5, '2026-11-12 18:00', 1, NULL),
 (11, 1003, 29, 4, '2026-11-09 12:00', 1, NULL),
 (12, 1006, 3, 7, '2026-11-10 12:00', 1, NULL),
 (13, 1010, 29, 11, '2026-11-11 12:00', 1, NULL),
 (14, 1011, 31, 12, '2026-11-12 12:00', 1, NULL),
 (15, 1014, 10, 3, '2026-11-13 12:00', 1, NULL),
 (16, 1015, 3, 4, '2026-11-14 12:00', 1, NULL),
 (17, 1017, 29, 6, '2026-11-15 12:00', 1, NULL),
 (18, 1018, 5, 7, '2026-10-19 09:30', 0, NULL),
 (19, 1019, 14, 8, '2026-10-20 09:30', 0, NULL),
 (20, 1020, 24, 9, '2026-10-21 09:30', 0, NULL),
 (21, 1005, 38, 6, '2026-08-02 13:45', 0, 1),
 (22, 1010, 23, 11, '2026-08-05 16:45', 0, 2),
 (23, 1015, 35, 4, '2026-08-08 18:30', 0, 3),
 (24, 1020, 32, 9, '2026-08-11 13:30', 0, 4);
SET IDENTITY_INSERT AvailabilityAlert OFF;
GO

-- MEDICINE ALTERNATIVES: same active ingredient and strength, stored both ways
INSERT INTO MedicineAlternative (medicine_id, alternative_id) VALUES
 (1, 2),
 (2, 1),
 (1, 3),
 (3, 1),
 (2, 3),
 (3, 2),
 (5, 6),
 (6, 5),
 (8, 9),
 (9, 8),
 (10, 11),
 (11, 10),
 (12, 13),
 (13, 12),
 (14, 15),
 (15, 14),
 (16, 17),
 (17, 16),
 (18, 19),
 (19, 18),
 (20, 21),
 (21, 20),
 (22, 23),
 (23, 22),
 (24, 25),
 (25, 24),
 (26, 27),
 (27, 26),
 (29, 30),
 (30, 29),
 (31, 32),
 (32, 31),
 (34, 35),
 (35, 34),
 (36, 37),
 (37, 36);
GO
