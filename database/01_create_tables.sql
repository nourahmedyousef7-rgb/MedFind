--01_create_tables
USE MedFind
GO
CREATE TABLE Area (
  area_id   INT IDENTITY(1,1) PRIMARY KEY,
  name      VARCHAR(60)  NOT NULL,
  city      VARCHAR(60)  NOT NULL
);
CREATE TABLE [User] (
  user_id    INT IDENTITY(1,1) PRIMARY KEY,
  username   VARCHAR(50)  NOT NULL UNIQUE,
  password   VARCHAR(100) NOT NULL,
  role       VARCHAR(20)  NOT NULL
             CHECK (role IN ('Patient','Pharmacist','Distributor','Admin')),
  area_id    INT NULL REFERENCES Area(area_id),
  active     BIT NOT NULL DEFAULT 1,
  created_at DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
CREATE TABLE Patient (
  user_id   INT PRIMARY KEY REFERENCES [User](user_id),
  full_name VARCHAR(100) NOT NULL,
  phone     VARCHAR(20)
);
CREATE TABLE Pharmacy (
  pharmacy_id   INT IDENTITY(1,1) PRIMARY KEY,
  name          VARCHAR(100) NOT NULL,
  address       VARCHAR(200) NOT NULL,
  area_id       INT NOT NULL REFERENCES Area(area_id),
  phone         VARCHAR(20),
  opening_hours VARCHAR(60),
  approved      TINYINT NOT NULL DEFAULT 0 CHECK (approved IN (0,1,2))
);                                  -- 0 pending, 1 approved, 2 rejected
CREATE TABLE Pharmacist (
  user_id     INT PRIMARY KEY REFERENCES [User](user_id),
  full_name   VARCHAR(100) NOT NULL,
  pharmacy_id INT NOT NULL REFERENCES Pharmacy(pharmacy_id)
);
CREATE TABLE Distributor (
  user_id      INT PRIMARY KEY REFERENCES [User](user_id),
  company_name VARCHAR(100) NOT NULL,
  phone        VARCHAR(20),
  approved     TINYINT NOT NULL DEFAULT 0 CHECK (approved IN (0,1,2))
);
CREATE TABLE ActiveIngredient (
  ingredient_id INT IDENTITY(1,1) PRIMARY KEY,
  name          VARCHAR(100) NOT NULL UNIQUE
);
CREATE TABLE Medicine (
  medicine_id           INT IDENTITY(1,1) PRIMARY KEY,
  name                  VARCHAR(100) NOT NULL,
  ingredient_id         INT NOT NULL REFERENCES ActiveIngredient(ingredient_id),
  strength              VARCHAR(30)  NOT NULL,
  form                  VARCHAR(30)  NOT NULL,
  requires_prescription BIT NOT NULL DEFAULT 0,
  in_shortage           BIT NOT NULL DEFAULT 0
);
CREATE TABLE MedicineAlternative (
  medicine_id    INT NOT NULL REFERENCES Medicine(medicine_id),
  alternative_id INT NOT NULL REFERENCES Medicine(medicine_id),
  PRIMARY KEY (medicine_id, alternative_id),
  CHECK (medicine_id <> alternative_id)
);
CREATE TABLE PharmacyStock (
  pharmacy_id INT NOT NULL REFERENCES Pharmacy(pharmacy_id),
  medicine_id INT NOT NULL REFERENCES Medicine(medicine_id),
  quantity    INT NOT NULL CHECK (quantity >= 0),
  price       DECIMAL(8,2) NOT NULL CHECK (price >= 0),
  expiry_date DATE NOT NULL,
  min_qty     INT NOT NULL DEFAULT 5 CHECK (min_qty >= 0),
  PRIMARY KEY (pharmacy_id, medicine_id)
);
CREATE TABLE Reservation (
  reservation_id INT IDENTITY(1,1) PRIMARY KEY,
  patient_id     INT NOT NULL REFERENCES Patient(user_id),
  pharmacy_id    INT NOT NULL REFERENCES Pharmacy(pharmacy_id),
  medicine_id    INT NOT NULL REFERENCES Medicine(medicine_id),
  quantity       INT NOT NULL CHECK (quantity > 0),
  created_at     DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
  deadline       DATETIME2 NOT NULL,
  status         VARCHAR(10) NOT NULL DEFAULT 'Active'
                 CHECK (status IN ('Active','Collected','Cancelled','Rejected'))
);
CREATE TABLE Prescription (
  reservation_id    INT PRIMARY KEY REFERENCES Reservation(reservation_id),
  doctor_name       VARCHAR(100) NOT NULL,
  prescription_date DATE NOT NULL
);
CREATE TABLE SupplyOrder (
  order_id       INT IDENTITY(1,1) PRIMARY KEY,
  pharmacy_id    INT NOT NULL REFERENCES Pharmacy(pharmacy_id),
  distributor_id INT NOT NULL REFERENCES Distributor(user_id),
  order_date     DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
  delivery_date  DATE NULL,
  received_date  DATETIME2 NULL,
  status         VARCHAR(10) NOT NULL DEFAULT 'Pending'
       CHECK (status IN ('Pending','Accepted','Rejected','Shipped','Received'))
);
CREATE TABLE SupplyOrderItem (
  order_id    INT NOT NULL REFERENCES SupplyOrder(order_id),
  medicine_id INT NOT NULL REFERENCES Medicine(medicine_id),
  quantity    INT NOT NULL CHECK (quantity > 0),
  PRIMARY KEY (order_id, medicine_id)
);
CREATE TABLE DistributorProduct (
  distributor_id INT NOT NULL REFERENCES Distributor(user_id),
  medicine_id    INT NOT NULL REFERENCES Medicine(medicine_id),
  available_qty  INT NOT NULL CHECK (available_qty >= 0),
  PRIMARY KEY (distributor_id, medicine_id)
);
CREATE TABLE AvailabilityAlert (
  alert_id    INT IDENTITY(1,1) PRIMARY KEY,
  patient_id  INT NOT NULL REFERENCES Patient(user_id),
  medicine_id INT NOT NULL REFERENCES Medicine(medicine_id),
  area_id     INT NOT NULL REFERENCES Area(area_id),
  created_at  DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
  active      BIT NOT NULL DEFAULT 1,
  UNIQUE (patient_id, medicine_id, area_id)
);
CREATE TABLE Rating (
  reservation_id INT PRIMARY KEY REFERENCES Reservation(reservation_id),
  stars          TINYINT NOT NULL CHECK (stars BETWEEN 1 AND 5),
  comment        VARCHAR(300),
  created_at     DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
