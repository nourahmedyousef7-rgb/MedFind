-- 01_create_tables.sql
-- Written in the style of Lecture 4: columns first, then PRIMARY KEY and FOREIGN KEY.
-- Approval columns: 0 pending, 1 approved, 2 rejected.
USE MedFind
GO

CREATE TABLE Area (
    area_id     INTEGER IDENTITY(1,1),
    name        VARCHAR(60)  NOT NULL,
    city        VARCHAR(60)  NOT NULL,
    PRIMARY KEY (area_id) );

CREATE TABLE [User] (
    user_id         INTEGER IDENTITY(1,1),
    username        VARCHAR(50)  NOT NULL UNIQUE,
    password_hash   VARCHAR(100) NOT NULL,          -- PBKDF2 string from PasswordHasher
    role            VARCHAR(20)  NOT NULL,
    area_id         INTEGER,                        -- NULL for admins
    active          BIT          NOT NULL DEFAULT 1,
    created_at      DATETIME     NOT NULL DEFAULT GETDATE(),
    PRIMARY KEY (user_id),
    FOREIGN KEY (area_id) REFERENCES Area(area_id),
    CHECK (role IN ('Patient', 'Pharmacist', 'Distributor', 'Admin')) );

CREATE TABLE Patient (
    user_id     INTEGER      NOT NULL,
    full_name   VARCHAR(100) NOT NULL,
    phone       VARCHAR(20),
    PRIMARY KEY (user_id),
    FOREIGN KEY (user_id) REFERENCES [User](user_id) );

CREATE TABLE Pharmacy (
    pharmacy_id     INTEGER IDENTITY(1,1),
    name            VARCHAR(100) NOT NULL,
    address         VARCHAR(200) NOT NULL,
    area_id         INTEGER      NOT NULL,
    phone           VARCHAR(20),
    opening_hours   VARCHAR(60),
    approved        INTEGER      NOT NULL DEFAULT 0,
    PRIMARY KEY (pharmacy_id),
    FOREIGN KEY (area_id) REFERENCES Area(area_id),
    CHECK (approved IN (0, 1, 2)) );

CREATE TABLE Pharmacist (
    user_id         INTEGER      NOT NULL,
    full_name       VARCHAR(100) NOT NULL,
    pharmacy_id     INTEGER      NOT NULL,
    approved        INTEGER      NOT NULL DEFAULT 0,
    PRIMARY KEY (user_id),
    FOREIGN KEY (user_id) REFERENCES [User](user_id),
    FOREIGN KEY (pharmacy_id) REFERENCES Pharmacy(pharmacy_id),
    CHECK (approved IN (0, 1, 2)) );

CREATE TABLE Distributor (
    user_id         INTEGER      NOT NULL,
    company_name    VARCHAR(100) NOT NULL,
    phone           VARCHAR(20),
    approved        INTEGER      NOT NULL DEFAULT 0,
    PRIMARY KEY (user_id),
    FOREIGN KEY (user_id) REFERENCES [User](user_id),
    CHECK (approved IN (0, 1, 2)) );

CREATE TABLE ActiveIngredient (
    ingredient_id   INTEGER IDENTITY(1,1),
    name            VARCHAR(100) NOT NULL UNIQUE,
    PRIMARY KEY (ingredient_id) );

CREATE TABLE Medicine (
    medicine_id             INTEGER IDENTITY(1,1),
    name                    VARCHAR(100) NOT NULL,
    ingredient_id           INTEGER      NOT NULL,
    strength                VARCHAR(30)  NOT NULL,
    form                    VARCHAR(30)  NOT NULL,
    requires_prescription   BIT          NOT NULL DEFAULT 0,
    in_shortage             BIT          NOT NULL DEFAULT 0,
    reorder_level           INTEGER      NOT NULL DEFAULT 5,
    PRIMARY KEY (medicine_id),
    FOREIGN KEY (ingredient_id) REFERENCES ActiveIngredient(ingredient_id),
    CHECK (reorder_level >= 0) );

CREATE TABLE MedicineAlternative (
    medicine_id     INTEGER NOT NULL,
    alternative_id  INTEGER NOT NULL,
    PRIMARY KEY (medicine_id, alternative_id),
    FOREIGN KEY (medicine_id) REFERENCES Medicine(medicine_id),
    FOREIGN KEY (alternative_id) REFERENCES Medicine(medicine_id),
    CHECK (medicine_id <> alternative_id) );

-- Weak entity: owners Pharmacy and Medicine, partial key batch_no
CREATE TABLE BatchStock (
    pharmacy_id     INTEGER       NOT NULL,
    medicine_id     INTEGER       NOT NULL,
    batch_no        INTEGER       NOT NULL,
    quantity        INTEGER       NOT NULL,
    price           DECIMAL(8,2)  NOT NULL,
    expiry_date     DATE          NOT NULL,
    PRIMARY KEY (pharmacy_id, medicine_id, batch_no),
    FOREIGN KEY (pharmacy_id) REFERENCES Pharmacy(pharmacy_id),
    FOREIGN KEY (medicine_id) REFERENCES Medicine(medicine_id),
    CHECK (batch_no > 0),
    CHECK (quantity >= 0),
    CHECK (price >= 0) );

CREATE TABLE Reservation (
    reservation_id  INTEGER IDENTITY(1,1),
    patient_id      INTEGER      NOT NULL,
    pharmacy_id     INTEGER      NOT NULL,
    medicine_id     INTEGER      NOT NULL,
    batch_no        INTEGER      NOT NULL,
    quantity        INTEGER      NOT NULL,
    created_at      DATETIME     NOT NULL DEFAULT GETDATE(),
    deadline        DATETIME     NOT NULL,
    status          VARCHAR(10)  NOT NULL DEFAULT 'Active',
    PRIMARY KEY (reservation_id),
    FOREIGN KEY (patient_id) REFERENCES Patient(user_id),
    FOREIGN KEY (pharmacy_id, medicine_id, batch_no)                -- "reserves from"
        REFERENCES BatchStock(pharmacy_id, medicine_id, batch_no),
    CHECK (quantity > 0),
    CHECK (status IN ('Active', 'Collected', 'Cancelled', 'Rejected')) );

-- Weak entity: owner Reservation
CREATE TABLE Prescription (
    reservation_id      INTEGER      NOT NULL,
    doctor_name         VARCHAR(100) NOT NULL,
    prescription_date   DATE         NOT NULL,
    PRIMARY KEY (reservation_id),
    FOREIGN KEY (reservation_id) REFERENCES Reservation(reservation_id) );

CREATE TABLE SupplyOrder (
    order_id        INTEGER IDENTITY(1,1),
    pharmacy_id     INTEGER      NOT NULL,
    distributor_id  INTEGER      NOT NULL,
    order_date      DATETIME     NOT NULL DEFAULT GETDATE(),
    delivery_date   DATE,
    received_date   DATETIME,
    status          VARCHAR(10)  NOT NULL DEFAULT 'Pending',
    PRIMARY KEY (order_id),
    FOREIGN KEY (pharmacy_id) REFERENCES Pharmacy(pharmacy_id),
    FOREIGN KEY (distributor_id) REFERENCES Distributor(user_id),
    CHECK (status IN ('Pending', 'Accepted', 'Rejected', 'Shipped', 'Received')) );

CREATE TABLE SupplyOrderItem (
    order_id        INTEGER NOT NULL,
    medicine_id     INTEGER NOT NULL,
    quantity        INTEGER NOT NULL,
    PRIMARY KEY (order_id, medicine_id),
    FOREIGN KEY (order_id) REFERENCES SupplyOrder(order_id),
    FOREIGN KEY (medicine_id) REFERENCES Medicine(medicine_id),
    CHECK (quantity > 0) );

CREATE TABLE DistributorProduct (
    distributor_id  INTEGER NOT NULL,
    medicine_id     INTEGER NOT NULL,
    available_qty   INTEGER NOT NULL,
    PRIMARY KEY (distributor_id, medicine_id),
    FOREIGN KEY (distributor_id) REFERENCES Distributor(user_id),
    FOREIGN KEY (medicine_id) REFERENCES Medicine(medicine_id),
    CHECK (available_qty >= 0) );

CREATE TABLE AvailabilityAlert (
    alert_id        INTEGER IDENTITY(1,1),
    patient_id      INTEGER      NOT NULL,
    medicine_id     INTEGER      NOT NULL,
    area_id         INTEGER      NOT NULL,
    created_at      DATETIME     NOT NULL DEFAULT GETDATE(),
    active          BIT          NOT NULL DEFAULT 1,
    reservation_id  INTEGER,                                        -- "leads to", NULL until used
    PRIMARY KEY (alert_id),
    FOREIGN KEY (patient_id) REFERENCES Patient(user_id),
    FOREIGN KEY (medicine_id) REFERENCES Medicine(medicine_id),
    FOREIGN KEY (area_id) REFERENCES Area(area_id),
    FOREIGN KEY (reservation_id) REFERENCES Reservation(reservation_id) );

-- Weak entity: owner Reservation
CREATE TABLE Rating (
    reservation_id  INTEGER      NOT NULL,
    stars           INTEGER      NOT NULL,
    comment         VARCHAR(300),
    created_at      DATETIME     NOT NULL DEFAULT GETDATE(),
    PRIMARY KEY (reservation_id),
    FOREIGN KEY (reservation_id) REFERENCES Reservation(reservation_id),
    CHECK (stars >= 1 AND stars <= 5) );
GO

-- Two rules that a plain UNIQUE can't express, because UNIQUE in SQL Server
-- allows only one NULL and would also count old, inactive alerts:
-- one ACTIVE alert per patient, medicine, and area
CREATE UNIQUE INDEX UQ_Alert_Active
    ON AvailabilityAlert(patient_id, medicine_id, area_id) WHERE active = 1;

-- "leads to" is 1:1: one reservation can't be linked to two alerts
CREATE UNIQUE INDEX UQ_Alert_Reservation
    ON AvailabilityAlert(reservation_id) WHERE reservation_id IS NOT NULL;
GO
