-- =====================================================
-- 02_schema.sql
-- Lumina Hotel - Hotel Reservation and Management System
-- MySQL / MariaDB (XAMPP), InnoDB, 3NF
-- Safe to re-run: it never drops anything and never duplicates seed data.
-- Default logins:  admin / admin123    frontdesk / front123
-- =====================================================
CREATE DATABASE IF NOT EXISTS hotel_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE hotel_db;

-- -----------------------------------------------------
-- USERS (Hotel Manager = Admin, Front Desk)
-- password_hash format: PBKDF2$iterations$saltBase64$hashBase64
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS users (
    user_id        INT AUTO_INCREMENT PRIMARY KEY,
    username       VARCHAR(50)  NOT NULL UNIQUE,
    password_hash  VARCHAR(255) NOT NULL,
    full_name      VARCHAR(100) NOT NULL,
    role           ENUM('Admin','FrontDesk') NOT NULL,
    is_active      TINYINT(1)   NOT NULL DEFAULT 1,
    created_at     DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- -----------------------------------------------------
-- CORPORATE CLIENTS and GUESTS
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS corporate_clients (
    corporate_id   INT AUTO_INCREMENT PRIMARY KEY,
    company_name   VARCHAR(150) NOT NULL UNIQUE,
    contact_person VARCHAR(100),
    email          VARCHAR(100),
    phone          VARCHAR(30),
    address        VARCHAR(255),
    tin            VARCHAR(30)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS guests (
    guest_id       INT AUTO_INCREMENT PRIMARY KEY,
    full_name      VARCHAR(120) NOT NULL,
    email          VARCHAR(100),
    phone          VARCHAR(30),
    address        VARCHAR(255),
    nationality    VARCHAR(50),
    date_of_birth  DATE NULL,
    id_type        VARCHAR(40),
    id_number      VARCHAR(60),
    guest_type     ENUM('Regular','VIP','Corporate','TravelAgency') NOT NULL DEFAULT 'Regular',
    corporate_id   INT NULL,
    created_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_guest_corp FOREIGN KEY (corporate_id) REFERENCES corporate_clients(corporate_id)
        ON DELETE SET NULL,
    INDEX idx_guest_name  (full_name),
    INDEX idx_guest_phone (phone)
) ENGINE=InnoDB;

-- -----------------------------------------------------
-- ROOM TYPES, AMENITIES, ROOMS
-- (rates live only in room_rates, so there is no duplicated base_rate here)
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS room_types (
    room_type_id    INT AUTO_INCREMENT PRIMARY KEY,
    type_name       ENUM('Single','Double','Twin','Suite','Deluxe','Presidential') NOT NULL UNIQUE,
    description     VARCHAR(255),
    max_occupancy   INT NOT NULL,
    included_guests INT NOT NULL            -- guests covered by the nightly rate; more = extra guest fee
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS amenities (
    amenity_id     INT AUTO_INCREMENT PRIMARY KEY,
    amenity_name   VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS rooms (
    room_id        INT AUTO_INCREMENT PRIMARY KEY,
    room_number    VARCHAR(10) NOT NULL UNIQUE,
    room_type_id   INT NOT NULL,
    floor          INT NOT NULL,
    building       VARCHAR(30) NOT NULL DEFAULT 'Main',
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

CREATE TABLE IF NOT EXISTS room_amenities (
    room_id        INT NOT NULL,
    amenity_id     INT NOT NULL,
    PRIMARY KEY (room_id, amenity_id),
    CONSTRAINT fk_ra_room    FOREIGN KEY (room_id)    REFERENCES rooms(room_id)    ON DELETE CASCADE,
    CONSTRAINT fk_ra_amenity FOREIGN KEY (amenity_id) REFERENCES amenities(amenity_id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS room_blocks (                 -- maintenance blocks
    block_id       INT AUTO_INCREMENT PRIMARY KEY,
    room_id        INT NOT NULL,
    start_date     DATE NOT NULL,
    end_date       DATE NOT NULL,                        -- inclusive last blocked night
    reason         VARCHAR(255),
    created_by     INT NOT NULL,
    created_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT chk_block_dates CHECK (end_date >= start_date),
    CONSTRAINT fk_rb_room FOREIGN KEY (room_id)    REFERENCES rooms(room_id) ON DELETE CASCADE,
    CONSTRAINT fk_rb_user FOREIGN KEY (created_by) REFERENCES users(user_id),
    INDEX idx_rb_room_dates (room_id, start_date, end_date)
) ENGINE=InnoDB;

-- -----------------------------------------------------
-- RATE PLANS and EFFECTIVE-DATED RATES (RateConfiguration)
-- Current rate = newest effective_from that is on or before the date.
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS rate_plans (
    rate_plan_id   INT AUTO_INCREMENT PRIMARY KEY,
    plan_name      VARCHAR(50) NOT NULL UNIQUE            -- Standard, Corporate
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS room_rates (
    rate_id          INT AUTO_INCREMENT PRIMARY KEY,
    room_type_id     INT NOT NULL,
    rate_plan_id     INT NOT NULL,
    base_rate        DECIMAL(10,2) NOT NULL,              -- weekday night (Sun-Thu)
    weekend_rate     DECIMAL(10,2) NOT NULL,              -- Fri and Sat nights
    extra_guest_fee  DECIMAL(10,2) NOT NULL DEFAULT 0.00, -- per extra guest per night
    effective_from   DATE NOT NULL,
    UNIQUE KEY uq_type_plan_date (room_type_id, rate_plan_id, effective_from),
    CONSTRAINT chk_rate_positive CHECK (base_rate > 0 AND weekend_rate > 0 AND extra_guest_fee >= 0),
    CONSTRAINT fk_rr_type FOREIGN KEY (room_type_id) REFERENCES room_types(room_type_id),
    CONSTRAINT fk_rr_plan FOREIGN KEY (rate_plan_id) REFERENCES rate_plans(rate_plan_id)
) ENGINE=InnoDB;

-- -----------------------------------------------------
-- RESERVATIONS
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS reservations (
    reservation_id   INT AUTO_INCREMENT PRIMARY KEY,
    booking_ref      VARCHAR(20) NOT NULL UNIQUE,         -- e.g. RSV-20261208-0001
    guest_id         INT NOT NULL,
    corporate_id     INT NULL,                            -- set when booked for / billed to a company
    rate_plan_id     INT NOT NULL,
    check_in_date    DATE NOT NULL,
    check_out_date   DATE NOT NULL,
    adults           INT NOT NULL DEFAULT 1,
    children         INT NOT NULL DEFAULT 0,
    special_requests VARCHAR(255),
    status           ENUM('Confirmed','PendingPayment','CheckedIn','CheckedOut',
                          'Cancelled','NoShow') NOT NULL DEFAULT 'PendingPayment',
    is_walk_in       TINYINT(1) NOT NULL DEFAULT 0,
    id_verified      TINYINT(1) NOT NULL DEFAULT 0,
    actual_check_in  DATETIME NULL,
    actual_check_out DATETIME NULL,
    cancelled_at     DATETIME NULL,
    created_by       INT NOT NULL,
    created_at       DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT chk_res_dates  CHECK (check_out_date > check_in_date),
    CONSTRAINT chk_res_guests CHECK (adults >= 1 AND children >= 0),
    CONSTRAINT fk_res_guest FOREIGN KEY (guest_id)     REFERENCES guests(guest_id),
    CONSTRAINT fk_res_corp  FOREIGN KEY (corporate_id) REFERENCES corporate_clients(corporate_id) ON DELETE SET NULL,
    CONSTRAINT fk_res_plan  FOREIGN KEY (rate_plan_id) REFERENCES rate_plans(rate_plan_id),
    CONSTRAINT fk_res_user  FOREIGN KEY (created_by)   REFERENCES users(user_id),
    INDEX idx_res_dates  (check_in_date, check_out_date),
    INDEX idx_res_status (status)
) ENGINE=InnoDB;

-- one reservation can hold several rooms; rates are locked at booking time
CREATE TABLE IF NOT EXISTS reservation_rooms (
    reservation_room_id INT AUTO_INCREMENT PRIMARY KEY,
    reservation_id      INT NOT NULL,
    room_id             INT NOT NULL,
    weekday_rate        DECIMAL(10,2) NOT NULL,
    weekend_rate        DECIMAL(10,2) NOT NULL,
    extra_guest_fee     DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    key_number          VARCHAR(20) NULL,                 -- room key card assigned at check-in
    UNIQUE KEY uq_res_room (reservation_id, room_id),
    CONSTRAINT fk_rres_res  FOREIGN KEY (reservation_id) REFERENCES reservations(reservation_id) ON DELETE CASCADE,
    CONSTRAINT fk_rres_room FOREIGN KEY (room_id)        REFERENCES rooms(room_id),
    INDEX idx_rres_room (room_id)
) ENGINE=InnoDB;

-- -----------------------------------------------------
-- BILLING: extra charges, payments, invoices
-- Room-night charges are calculated from reservation_rooms, not stored here.
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS charges (
    charge_id      INT AUTO_INCREMENT PRIMARY KEY,
    reservation_id INT NOT NULL,
    description    VARCHAR(150) NOT NULL,
    category       ENUM('Service','Minibar','Laundry','Restaurant','LateCheckout','EarlyCheckout','Other')
                   NOT NULL DEFAULT 'Service',
    amount         DECIMAL(10,2) NOT NULL,
    charged_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_by     INT NOT NULL,
    CONSTRAINT chk_charge_positive CHECK (amount > 0),
    CONSTRAINT fk_ch_res  FOREIGN KEY (reservation_id) REFERENCES reservations(reservation_id) ON DELETE CASCADE,
    CONSTRAINT fk_ch_user FOREIGN KEY (created_by)     REFERENCES users(user_id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS payments (
    payment_id      INT AUTO_INCREMENT PRIMARY KEY,
    reservation_id  INT NOT NULL,
    amount          DECIMAL(10,2) NOT NULL,               -- amount applied to the bill (always positive)
    method          ENUM('Cash','CreditCard','DebitCard','GCash','BankTransfer') NOT NULL,
    payment_type    ENUM('Deposit','Partial','Full','Refund') NOT NULL DEFAULT 'Partial',
    amount_tendered DECIMAL(10,2) NULL,                   -- cash handed over
    change_given    DECIMAL(10,2) NOT NULL DEFAULT 0.00,  -- amount_tendered - amount
    reference_no    VARCHAR(50),
    paid_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    received_by     INT NOT NULL,
    CONSTRAINT chk_pay_positive CHECK (amount > 0),
    CONSTRAINT fk_pay_res  FOREIGN KEY (reservation_id) REFERENCES reservations(reservation_id),
    CONSTRAINT fk_pay_user FOREIGN KEY (received_by)    REFERENCES users(user_id),
    INDEX idx_pay_date (paid_at)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS invoices (
    invoice_id     INT AUTO_INCREMENT PRIMARY KEY,
    invoice_no     VARCHAR(25) NOT NULL UNIQUE,
    reservation_id INT NOT NULL,
    invoice_type   ENUM('OfficialReceipt','CompanyBilling') NOT NULL DEFAULT 'OfficialReceipt',
    subtotal       DECIMAL(10,2) NOT NULL,                -- total minus VAT
    tax            DECIMAL(10,2) NOT NULL DEFAULT 0.00,   -- VAT portion (rates are VAT-inclusive)
    total          DECIMAL(10,2) NOT NULL,
    issued_at      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    issued_by      INT NOT NULL,
    CONSTRAINT fk_inv_res  FOREIGN KEY (reservation_id) REFERENCES reservations(reservation_id),
    CONSTRAINT fk_inv_user FOREIGN KEY (issued_by)      REFERENCES users(user_id)
) ENGINE=InnoDB;

-- -----------------------------------------------------
-- SYSTEM SETTINGS (key / value)
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS settings (
    setting_key    VARCHAR(50)  NOT NULL PRIMARY KEY,
    setting_value  VARCHAR(500) NOT NULL DEFAULT ''
) ENGINE=InnoDB;

-- =====================================================
-- SEED DATA (INSERT IGNORE + unique keys = no duplicates on re-run)
-- =====================================================
INSERT IGNORE INTO users (username, password_hash, full_name, role) VALUES
('admin',     'PBKDF2$100000$pIklIm4F9/IAeYa0WegRDw==$w+3AHvBpm0NOHv1Hz3Ca+K01B68n4b+r0u1Ol44XtRE=', 'Hotel Manager',    'Admin'),
('frontdesk', 'PBKDF2$100000$hEqqN8MLy+wNBS9wVJ9lRg==$2uN99HtoEH/W2EAn39qLVDmeeZr25aM3qvX5Md+e5Wc=', 'Front Desk Staff', 'FrontDesk');

INSERT IGNORE INTO room_types (type_name, description, max_occupancy, included_guests) VALUES
('Single',       'One bed room',           1, 1),
('Double',       'Two person room',        2, 2),
('Twin',         'Two single beds',        2, 2),
('Suite',        'Suite with living area', 4, 2),
('Deluxe',       'Deluxe room',            3, 2),
('Presidential', 'Top tier suite',         6, 4);

INSERT IGNORE INTO amenities (amenity_name) VALUES
('AC'),('TV'),('WiFi'),('Mini-bar'),('Bathtub'),('Balcony'),('Safe');

INSERT IGNORE INTO rate_plans (plan_name) VALUES ('Standard'),('Corporate');

-- Standard rates; Corporate = Standard x 0.85 (15% off). Managers can edit later in the Rates page.
INSERT IGNORE INTO room_rates (room_type_id, rate_plan_id, base_rate, weekend_rate, extra_guest_fee, effective_from)
SELECT rt.room_type_id, rp.rate_plan_id,
       ROUND(b.base_rate    * f.factor, 2),
       ROUND(b.weekend_rate * f.factor, 2),
       b.extra_fee,
       '2026-01-01'
FROM room_types rt
JOIN (SELECT 'Single' AS n, 1500.00 AS base_rate, 1700.00 AS weekend_rate,  300.00 AS extra_fee
      UNION ALL SELECT 'Double',       2500.00,  2800.00,  300.00
      UNION ALL SELECT 'Twin',         2500.00,  2800.00,  300.00
      UNION ALL SELECT 'Suite',        5000.00,  5600.00,  800.00
      UNION ALL SELECT 'Deluxe',       4000.00,  4500.00,  500.00
      UNION ALL SELECT 'Presidential',12000.00, 13500.00, 1000.00) b ON b.n = rt.type_name
JOIN (SELECT 'Standard' AS p, 1.00 AS factor
      UNION ALL SELECT 'Corporate', 0.85) f
JOIN rate_plans rp ON rp.plan_name = f.p;

INSERT IGNORE INTO rooms (room_number, room_type_id, floor, building, bed_config, max_occupancy, view_type, status)
SELECT v.rn, rt.room_type_id, v.fl, 'Main', v.bed, v.occ, v.vw, 'Available'
FROM (SELECT '101' AS rn, 'Single' AS tn, 1 AS fl, 'Queen' AS bed, 1 AS occ, 'Garden' AS vw
      UNION ALL SELECT '102','Single',      1,'Queen',1,'Garden'
      UNION ALL SELECT '103','Double',      1,'Queen',2,'City'
      UNION ALL SELECT '201','Twin',        2,'Twin', 2,'City'
      UNION ALL SELECT '202','Twin',        2,'Twin', 2,'Garden'
      UNION ALL SELECT '203','Deluxe',      2,'King', 3,'Sea'
      UNION ALL SELECT '301','Suite',       3,'King', 4,'Sea'
      UNION ALL SELECT '302','Suite',       3,'King', 4,'City'
      UNION ALL SELECT '401','Presidential',4,'King', 6,'Sea') v
JOIN room_types rt ON rt.type_name = v.tn;

-- every room: AC, TV, WiFi
INSERT IGNORE INTO room_amenities (room_id, amenity_id)
SELECT r.room_id, a.amenity_id FROM rooms r
JOIN amenities a ON a.amenity_name IN ('AC','TV','WiFi');

-- Deluxe, Suite, Presidential: Mini-bar and Safe; Suite and Presidential: Bathtub
INSERT IGNORE INTO room_amenities (room_id, amenity_id)
SELECT r.room_id, a.amenity_id FROM rooms r
JOIN room_types rt ON rt.room_type_id = r.room_type_id
JOIN amenities a ON a.amenity_name IN ('Mini-bar','Safe')
WHERE rt.type_name IN ('Deluxe','Suite','Presidential');

INSERT IGNORE INTO room_amenities (room_id, amenity_id)
SELECT r.room_id, a.amenity_id FROM rooms r
JOIN room_types rt ON rt.room_type_id = r.room_type_id
JOIN amenities a ON a.amenity_name = 'Bathtub'
WHERE rt.type_name IN ('Suite','Presidential');

INSERT IGNORE INTO corporate_clients (company_name, contact_person, email, phone) VALUES
('Sample Corp', 'Juan Dela Cruz', 'hr@samplecorp.com', '09171234567');

INSERT INTO guests (full_name, email, phone, nationality, id_type, id_number, guest_type)
SELECT 'Maria Santos', 'maria@email.com', '09181234567', 'Filipino', 'Driver''s License', 'N01-23-456789', 'Regular'
FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM guests);

INSERT IGNORE INTO settings (setting_key, setting_value) VALUES
('HotelName',            'Lumina Hotel'),
('Address',              '123 Sample Street, Sample City'),
('Phone',                '+63 82 555 0100'),
('Email',                'frontdesk@luminahotel.com'),
('Tin',                  '123-456-789-000'),
('CheckInTime',          '14:00'),
('CheckOutTime',         '12:00'),
('VatRate',              '12'),
('DefaultPaymentMethod', 'Cash'),
('FreeCancelDays',       '2'),
('ReceiptFooter',        'Thank you for staying with us!'),
('LateCheckoutGraceHours','3'),
('LateCheckoutPartialPct','50'),
('SmtpHost',             ''),
('SmtpPort',             '587'),
('SmtpUser',             ''),
('SmtpPassword',         ''),
('SmtpUseSsl',           '1'),
('SmtpFrom',             '');