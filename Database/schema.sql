-- =====================================================
-- Hotel Reservation and Management System
-- MySQL / MariaDB (XAMPP) - 3NF
-- =====================================================
DROP DATABASE IF EXISTS hotel_db;
CREATE DATABASE hotel_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE hotel_db;

-- -----------------------------------------------------
-- USERS (HotelManager / FrontDeskStaff)
-- -----------------------------------------------------
CREATE TABLE users (
    user_id        INT AUTO_INCREMENT PRIMARY KEY,
    username       VARCHAR(50)  NOT NULL UNIQUE,
    password_hash  VARCHAR(64)  NOT NULL,              -- SHA-256 hex
    full_name      VARCHAR(100) NOT NULL,
    role           ENUM('Admin','FrontDesk') NOT NULL,
    is_active      TINYINT(1)   NOT NULL DEFAULT 1,
    created_at     DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- -----------------------------------------------------
-- GUESTS and CORPORATE CLIENTS
-- -----------------------------------------------------
CREATE TABLE corporate_clients (
    corporate_id   INT AUTO_INCREMENT PRIMARY KEY,
    company_name   VARCHAR(150) NOT NULL,
    contact_person VARCHAR(100),
    email          VARCHAR(100),
    phone          VARCHAR(30),
    address        VARCHAR(255),
    tin            VARCHAR(30)
) ENGINE=InnoDB;

CREATE TABLE guests (
    guest_id       INT AUTO_INCREMENT PRIMARY KEY,
    first_name     VARCHAR(60)  NOT NULL,
    last_name      VARCHAR(60)  NOT NULL,
    email          VARCHAR(100),
    phone          VARCHAR(30),
    address        VARCHAR(255),
    nationality    VARCHAR(50),
    date_of_birth  DATE,
    id_type        VARCHAR(40),
    id_number      VARCHAR(60),
    guest_type     ENUM('Regular','VIP','Corporate','TravelAgency') NOT NULL DEFAULT 'Regular',
    corporate_id   INT NULL,
    created_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_guest_corp FOREIGN KEY (corporate_id) REFERENCES corporate_clients(corporate_id)
        ON DELETE SET NULL,
    INDEX idx_guest_name (last_name, first_name)
) ENGINE=InnoDB;

-- -----------------------------------------------------
-- ROOM TYPES, AMENITIES, ROOMS
-- -----------------------------------------------------
CREATE TABLE room_types (
    room_type_id   INT AUTO_INCREMENT PRIMARY KEY,
    type_name      ENUM('Single','Double','Twin','Suite','Deluxe','Presidential') NOT NULL UNIQUE,
    description    VARCHAR(255),
    max_occupancy  INT NOT NULL,
    base_rate      DECIMAL(10,2) NOT NULL              -- base rate per night
) ENGINE=InnoDB;

CREATE TABLE amenities (
    amenity_id     INT AUTO_INCREMENT PRIMARY KEY,
    amenity_name   VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB;

CREATE TABLE rooms (
    room_id        INT AUTO_INCREMENT PRIMARY KEY,
    room_number    VARCHAR(10) NOT NULL UNIQUE,
    room_type_id   INT NOT NULL,
    floor          INT NOT NULL,
    building       VARCHAR(30) DEFAULT 'Main',
    bed_config     ENUM('King','Queen','Twin') NOT NULL,
    max_occupancy  INT NOT NULL,
    view_type      ENUM('City','Garden','Sea') NOT NULL DEFAULT 'City',
    status         ENUM('Available','Occupied','Reserved','UnderMaintenance',
                        'OutOfService','CleaningInProgress','ReadyForCheckIn')
                   NOT NULL DEFAULT 'Available',
    image_path     VARCHAR(255),
    CONSTRAINT fk_room_type FOREIGN KEY (room_type_id) REFERENCES room_types(room_type_id),
    INDEX idx_room_status (status)
) ENGINE=InnoDB;

CREATE TABLE room_amenities (
    room_id        INT NOT NULL,
    amenity_id     INT NOT NULL,
    PRIMARY KEY (room_id, amenity_id),
    CONSTRAINT fk_ra_room    FOREIGN KEY (room_id)    REFERENCES rooms(room_id)    ON DELETE CASCADE,
    CONSTRAINT fk_ra_amenity FOREIGN KEY (amenity_id) REFERENCES amenities(amenity_id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE room_blocks (                              -- maintenance blocks
    block_id       INT AUTO_INCREMENT PRIMARY KEY,
    room_id        INT NOT NULL,
    start_date     DATE NOT NULL,
    end_date       DATE NOT NULL,
    reason         VARCHAR(255),
    created_by     INT NOT NULL,
    CONSTRAINT fk_rb_room FOREIGN KEY (room_id)    REFERENCES rooms(room_id) ON DELETE CASCADE,
    CONSTRAINT fk_rb_user FOREIGN KEY (created_by) REFERENCES users(user_id)
) ENGINE=InnoDB;

-- -----------------------------------------------------
-- RATE PLANS (RateConfiguration)
-- -----------------------------------------------------
CREATE TABLE rate_plans (
    rate_plan_id   INT AUTO_INCREMENT PRIMARY KEY,
    plan_name      VARCHAR(50) NOT NULL UNIQUE,         -- Standard, Corporate
    discount_pct   DECIMAL(5,2) NOT NULL DEFAULT 0.00   -- % off base rate
) ENGINE=InnoDB;

CREATE TABLE room_rates (
    rate_id        INT AUTO_INCREMENT PRIMARY KEY,
    room_type_id   INT NOT NULL,
    rate_plan_id   INT NOT NULL,
    rate_per_night DECIMAL(10,2) NOT NULL,
    UNIQUE KEY uq_type_plan (room_type_id, rate_plan_id),
    CONSTRAINT fk_rr_type FOREIGN KEY (room_type_id) REFERENCES room_types(room_type_id),
    CONSTRAINT fk_rr_plan FOREIGN KEY (rate_plan_id) REFERENCES rate_plans(rate_plan_id)
) ENGINE=InnoDB;

-- -----------------------------------------------------
-- RESERVATIONS
-- -----------------------------------------------------
CREATE TABLE reservations (
    reservation_id   INT AUTO_INCREMENT PRIMARY KEY,
    booking_ref      VARCHAR(20) NOT NULL UNIQUE,       -- e.g. HRS-20261204-0001
    guest_id         INT NOT NULL,
    rate_plan_id     INT NOT NULL,
    check_in_date    DATE NOT NULL,
    check_out_date   DATE NOT NULL,
    adults           INT NOT NULL DEFAULT 1,
    children         INT NOT NULL DEFAULT 0,
    special_requests VARCHAR(255),
    status           ENUM('Confirmed','PendingPayment','CheckedIn','CheckedOut',
                          'Cancelled','NoShow') NOT NULL DEFAULT 'PendingPayment',
    is_walk_in       TINYINT(1) NOT NULL DEFAULT 0,
    actual_check_in  DATETIME NULL,
    actual_check_out DATETIME NULL,
    created_by       INT NOT NULL,
    created_at       DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT chk_dates CHECK (check_out_date > check_in_date),
    CONSTRAINT fk_res_guest FOREIGN KEY (guest_id)     REFERENCES guests(guest_id),
    CONSTRAINT fk_res_plan  FOREIGN KEY (rate_plan_id) REFERENCES rate_plans(rate_plan_id),
    CONSTRAINT fk_res_user  FOREIGN KEY (created_by)   REFERENCES users(user_id),
    INDEX idx_res_dates (check_in_date, check_out_date),
    INDEX idx_res_status (status)
) ENGINE=InnoDB;

-- one reservation can book multiple rooms
CREATE TABLE reservation_rooms (
    reservation_room_id INT AUTO_INCREMENT PRIMARY KEY,
    reservation_id      INT NOT NULL,
    room_id             INT NOT NULL,
    rate_per_night      DECIMAL(10,2) NOT NULL,         -- rate locked at booking time
    UNIQUE KEY uq_res_room (reservation_id, room_id),
    CONSTRAINT fk_rres_res  FOREIGN KEY (reservation_id) REFERENCES reservations(reservation_id) ON DELETE CASCADE,
    CONSTRAINT fk_rres_room FOREIGN KEY (room_id)        REFERENCES rooms(room_id),
    INDEX idx_rres_room (room_id)
) ENGINE=InnoDB;

-- -----------------------------------------------------
-- BILLING: additional charges, payments, invoices
-- -----------------------------------------------------
CREATE TABLE charges (                                  -- folio items (services, late checkout, etc.)
    charge_id      INT AUTO_INCREMENT PRIMARY KEY,
    reservation_id INT NOT NULL,
    description    VARCHAR(150) NOT NULL,
    category       ENUM('Service','Minibar','LateCheckout','EarlyCheckout','Other') NOT NULL DEFAULT 'Service',
    amount         DECIMAL(10,2) NOT NULL,
    charged_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_ch_res FOREIGN KEY (reservation_id) REFERENCES reservations(reservation_id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE payments (
    payment_id     INT AUTO_INCREMENT PRIMARY KEY,
    reservation_id INT NOT NULL,
    amount         DECIMAL(10,2) NOT NULL,
    method         ENUM('Cash','CreditCard','DebitCard','GCash','BankTransfer') NOT NULL,
    payment_type   ENUM('Deposit','Partial','Full','Refund') NOT NULL DEFAULT 'Partial',
    amount_tendered DECIMAL(10,2) NULL,                 -- for change calculation
    reference_no   VARCHAR(50),
    paid_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    received_by    INT NOT NULL,
    CONSTRAINT fk_pay_res  FOREIGN KEY (reservation_id) REFERENCES reservations(reservation_id),
    CONSTRAINT fk_pay_user FOREIGN KEY (received_by)    REFERENCES users(user_id),
    INDEX idx_pay_date (paid_at)
) ENGINE=InnoDB;

CREATE TABLE invoices (
    invoice_id     INT AUTO_INCREMENT PRIMARY KEY,
    invoice_no     VARCHAR(20) NOT NULL UNIQUE,
    reservation_id INT NOT NULL,
    invoice_type   ENUM('OfficialReceipt','CompanyBilling') NOT NULL DEFAULT 'OfficialReceipt',
    subtotal       DECIMAL(10,2) NOT NULL,
    tax            DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    total          DECIMAL(10,2) NOT NULL,
    issued_at      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_inv_res FOREIGN KEY (reservation_id) REFERENCES reservations(reservation_id)
) ENGINE=InnoDB;

-- =====================================================
-- SEED DATA
-- =====================================================
-- Default logins: admin / admin123   and   frontdesk / front123
-- (SHA-256 hashes; your C# PasswordHasher must produce lowercase hex SHA-256)
INSERT INTO users (username, password_hash, full_name, role) VALUES
('admin',     SHA2('admin123',256), 'Hotel Manager',  'Admin'),
('frontdesk', SHA2('front123',256), 'Front Desk Staff','FrontDesk');

INSERT INTO room_types (type_name, description, max_occupancy, base_rate) VALUES
('Single',       'One bed room',           1, 1500.00),
('Double',       'Two person room',        2, 2500.00),
('Twin',         'Two single beds',        2, 2500.00),
('Suite',        'Suite with living area', 4, 5000.00),
('Deluxe',       'Deluxe room',            3, 4000.00),
('Presidential', 'Top tier suite',         6, 12000.00);

INSERT INTO amenities (amenity_name) VALUES
('AC'),('TV'),('WiFi'),('Mini-bar'),('Bathtub'),('Balcony'),('Safe');

INSERT INTO rate_plans (plan_name, discount_pct) VALUES
('Standard', 0.00),
('Corporate', 15.00);

-- Rates per room type per plan
INSERT INTO room_rates (room_type_id, rate_plan_id, rate_per_night)
SELECT rt.room_type_id, rp.rate_plan_id,
       ROUND(rt.base_rate * (1 - rp.discount_pct/100), 2)
FROM room_types rt CROSS JOIN rate_plans rp;

INSERT INTO rooms (room_number, room_type_id, floor, bed_config, max_occupancy, view_type, status) VALUES
('101', 1, 1, 'Queen', 1, 'Garden', 'Available'),
('102', 1, 1, 'Queen', 1, 'Garden', 'Available'),
('103', 2, 1, 'Queen', 2, 'City',   'Available'),
('201', 3, 2, 'Twin',  2, 'City',   'Available'),
('202', 3, 2, 'Twin',  2, 'Garden', 'Available'),
('203', 5, 2, 'King',  3, 'Sea',    'Available'),
('301', 4, 3, 'King',  4, 'Sea',    'Available'),
('302', 4, 3, 'King',  4, 'City',   'Available'),
('401', 6, 4, 'King',  6, 'Sea',    'Available');

-- every room gets AC, TV, WiFi
INSERT INTO room_amenities (room_id, amenity_id)
SELECT r.room_id, a.amenity_id FROM rooms r
JOIN amenities a ON a.amenity_name IN ('AC','TV','WiFi');

INSERT INTO corporate_clients (company_name, contact_person, email, phone) VALUES
('Sample Corp', 'Juan Dela Cruz', 'hr@samplecorp.com', '09171234567');

INSERT INTO guests (first_name, last_name, email, phone, nationality, id_type, id_number, guest_type) VALUES
('Maria', 'Santos', 'maria@email.com', '09181234567', 'Filipino', 'Driver License', 'N01-23-456789', 'Regular');