# MedFind - Medicine Shortage Finder

A Windows Forms application (C#, .NET Framework 4.8) on SQL Server, built as the team project for CMPS202 Introduction to Database Systems at Cairo University Faculty of Engineering (CHS Team 7, Fall 2026).

Patients search for a medicine and see which pharmacies in their area have it, along with approved alternatives that have the same active ingredient and strength. They can reserve it for pickup, or set an alert for a medicine that is out of stock and get notified when it is back. Pharmacists manage batch stock and reservations and order from distributors. Distributors serve those orders, and admins run the catalog, approvals, and reports.

<!-- Add a screenshot of the search screen here, e.g. ![Search screen](docs/search.png) -->

## Features

- **Guest:** search by brand name or active ingredient, filter by area, see availability, price range, pharmacy rating, and alternatives
- **Patient:** reserve for pickup (held 24 hours), view and cancel reservations, availability alerts with notifications, rate a pharmacy after collecting
- **Pharmacist:** register a new pharmacy or join an existing one; stock kept per batch with its own price and expiry date; collect or reject reservations; order from distributors and receive deliveries as new batches; low-stock and expiry warnings
- **Distributor:** product list, accept or reject orders, ship, order history and on-time rate
- **Admin:** medicine catalog, shortage flags and alternatives, approvals, account management, areas, and five reports with charts

## Design

- 17 tables and 3 views (`AvailableStock`, `PharmacyAvailability`, `PharmacyRating`)
- Stock is stored per batch, and each reservation takes from the batch that expires first and has enough boxes free
- Multi-step operations (sign up, reserve, collect, order, receive, ship) run as transactions
- Three layers: forms, one controller per module holding its SQL, and a shared `Db` class with parameterized queries
- Passwords stored as salted PBKDF2 (SHA-256) hashes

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

## Team

| Member | Part |
|---|---|
| Kareem Mohamed | Accounts and administration, database scripts, shared data layer |
| Nour Ahmed | Patient module, availability alerts, ratings, alternatives, areas, most-reserved report |
| Mohamed Hatem | Pharmacist module |
| Eyad Desoky | Distributor module and reports |
