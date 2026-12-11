# MedFind - Medicine Shortage Finder

CMPS202 database project, CHS Team 7. A Windows Forms application (C#, .NET Framework 4.8)
on SQL Server that helps patients find and reserve medicines at nearby pharmacies, helps
pharmacists manage batch stock and order from distributors, and helps distributors serve
those orders.

## Requirements

- SQL Server (Express or Developer) and SQL Server Management Studio
- Visual Studio with the .NET desktop development workload (.NET Framework 4.8)

## Folder contents

| Folder | Contents |
|---|---|
| `database/` | SQL scripts that create the database and load the sample data |
| `MedFind/` | The Visual Studio solution (`MedFind.slnx`) and source code |
| `docs/` | The schema report |

## 1. Create the database

Open each script in SSMS and run it in this order:

1. `00_reset.sql` - drops MedFind if it exists and creates an empty database
2. `01_create_tables.sql` - the 17 tables, keys, CHECK constraints and indexes
3. `02_views.sql` - the views AvailableStock, PharmacyAvailability and PharmacyRating
4. `03_seed_accounts_catalog.sql` - areas, active ingredients, medicines and the first admin
5. `04_seed_pharmacies.sql` - pharmacies, pharmacists and batch stock
6. `05_seed_patients.sql` - patients, reservations, prescriptions, ratings, alerts and alternatives
7. `06_seed_distributors.sql` - distributors, their products and supply orders

## 2. Connect the application

The application connects to `localhost` with Windows authentication. If your SQL Server has
a different name (shown in the SSMS Connect window, for example `DESKTOP-ABC123\SQLEXPRESS`),
create a file called `server.txt` in `MedFind\bin\Debug` that contains only that name.
Build the project once first so the folder exists.

## 3. Run

Open `MedFind\MedFind.slnx` in Visual Studio and press Start.

## Sample accounts

| Role | Username | Password |
|---|---|---|
| Admin (first admin) | `admin` | `Admin@123` |
| Pharmacist | `ahmed.hassan1` | `Test@123` |
| Patient | `sara.m` | `Test@123` |
| Distributor | `medico.dist` | `Test@123` |

Every sample user has the password `Test@123`. Passwords are stored as salted PBKDF2 hashes,
never as plain text. Some sample pharmacists and pharmacies are deliberately pending or
rejected, so they cannot log in until the admin approves them.
