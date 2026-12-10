
-- =====================================================
-- HOTEL MANAGEMENT SYSTEM DATABASE
-- DATABASE: hotel_db
-- =====================================================

CREATE DATABASE IF NOT EXISTS hotel_db
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE hotel_db;

-- =====================================================
-- 1. USERS
-- =====================================================

CREATE TABLE IF NOT EXISTS users (
    user_id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    full_name VARCHAR(100) NOT NULL,
    role VARCHAR(20) NOT NULL,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CHECK (role IN ('Admin', 'FrontDesk'))
) ENGINE=InnoDB;

-- =====================================================
-- 2. CORPORATE CLIENTS
-- =====================================================

CREATE TABLE IF NOT EXISTS corporate_clients (
    corporate_id INT AUTO_INCREMENT PRIMARY KEY,
    company_name VARCHAR(150) NOT NULL UNIQUE,
    contact_person VARCHAR(100),
    email VARCHAR(100),
    phone VARCHAR(30),
    address VARCHAR(255),
    tin VARCHAR(30)
) ENGINE=InnoDB;

-- =====================================================
-- 3. GUESTS
-- =====================================================

CREATE TABLE IF NOT EXISTS guests (
    guest_id INT AUTO_INCREMENT PRIMARY KEY,
    full_name VARCHAR(120) NOT NULL,
    email VARCHAR(100),
    phone VARCHAR(30),
    address VARCHAR(255),
    nationality VARCHAR(50),
    date_of_birth DATE NULL,
    id_type VARCHAR(40),
    id_number VARCHAR(60),
    guest_type VARCHAR(20) NOT NULL DEFAULT 'Regular',
    corporate_id INT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT chk_guest_type
        CHECK (guest_type IN (
            'Regular','VIP','Corporate','TravelAgency'
        )),

    CONSTRAINT fk_guest_corp
        FOREIGN KEY (corporate_id)
        REFERENCES corporate_clients(corporate_id)
        ON DELETE SET NULL
) ENGINE=InnoDB;

-- =====================================================
-- 4. ROOM TYPES
-- =====================================================

CREATE TABLE IF NOT EXISTS room_types (
    room_type_id INT AUTO_INCREMENT PRIMARY KEY,
    type_name VARCHAR(30) NOT NULL UNIQUE,
    description VARCHAR(255),
    max_occupancy INT NOT NULL,
    included_guests INT NOT NULL
) ENGINE=InnoDB;

-- =====================================================
-- 5. RATE PLANS
-- =====================================================

CREATE TABLE IF NOT EXISTS rate_plans (
    rate_plan_id INT AUTO_INCREMENT PRIMARY KEY,
    plan_name VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- =====================================================
-- 6. VIEW TYPES
-- =====================================================

CREATE TABLE IF NOT EXISTS view_types (
    view_type_id INT AUTO_INCREMENT PRIMARY KEY,
    view_name VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- =====================================================
-- 7. BED CONFIGURATIONS
-- =====================================================

CREATE TABLE IF NOT EXISTS bed_configurations (
    bed_configuration_id INT AUTO_INCREMENT PRIMARY KEY,
    configuration_name VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- =====================================================
-- 8. ROOM STATUS
-- =====================================================

CREATE TABLE IF NOT EXISTS room_status (
    room_status_id INT AUTO_INCREMENT PRIMARY KEY,
    status_name VARCHAR(50) NOT NULL UNIQUE,
    description VARCHAR(255)
) ENGINE=InnoDB;

-- =====================================================
-- 9. AMENITIES
-- =====================================================

CREATE TABLE IF NOT EXISTS amenities (
    amenity_id INT AUTO_INCREMENT PRIMARY KEY,
    amenity_name VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- =====================================================
-- 10. ROOMS
-- =====================================================

CREATE TABLE IF NOT EXISTS rooms (
    room_id INT AUTO_INCREMENT PRIMARY KEY,
    room_number VARCHAR(10) NOT NULL UNIQUE,
    room_type_id INT NOT NULL,
    floor INT NOT NULL,
    building VARCHAR(30) NOT NULL DEFAULT 'Main',
    bed_configuration_id INT NOT NULL,
    max_occupancy INT NOT NULL,
    view_type_id INT NOT NULL,
    room_status_id INT NOT NULL DEFAULT 1,
    image_path VARCHAR(255),

    CONSTRAINT fk_room_type
        FOREIGN KEY (room_type_id)
        REFERENCES room_types(room_type_id),

    CONSTRAINT fk_room_bed
        FOREIGN KEY (bed_configuration_id)
        REFERENCES bed_configurations(bed_configuration_id),

    CONSTRAINT fk_room_view
        FOREIGN KEY (view_type_id)
        REFERENCES view_types(view_type_id),

    CONSTRAINT fk_room_status
        FOREIGN KEY (room_status_id)
        REFERENCES room_status(room_status_id)
) ENGINE=InnoDB;

-- =====================================================
-- 11. ROOM AMENITIES
-- Connects rooms and amenities (many-to-many)
-- =====================================================

CREATE TABLE IF NOT EXISTS room_amenities (
    room_amenity_id INT AUTO_INCREMENT PRIMARY KEY,
    room_id INT NOT NULL,
    amenity_id INT NOT NULL,

    CONSTRAINT uq_room_amenity
        UNIQUE (room_id, amenity_id),

    CONSTRAINT fk_ra_room
        FOREIGN KEY (room_id)
        REFERENCES rooms(room_id)
        ON DELETE CASCADE,

    CONSTRAINT fk_ra_amenity
        FOREIGN KEY (amenity_id)
        REFERENCES amenities(amenity_id)
) ENGINE=InnoDB;

-- =====================================================
-- 12. ROOM RATES
-- =====================================================

CREATE TABLE IF NOT EXISTS room_rates (
    rate_id INT AUTO_INCREMENT PRIMARY KEY,
    room_type_id INT NOT NULL,
    rate_plan_id INT NOT NULL,
    base_rate DECIMAL(10,2) NOT NULL,
    weekend_rate DECIMAL(10,2) NOT NULL,
    extra_guest_fee DECIMAL(10,2) NOT NULL DEFAULT 0,
    effective_from DATE NOT NULL,

    CONSTRAINT uq_type_plan_date
        UNIQUE (room_type_id, rate_plan_id, effective_from),

    CONSTRAINT fk_rr_type
        FOREIGN KEY (room_type_id)
        REFERENCES room_types(room_type_id),

    CONSTRAINT fk_rr_plan
        FOREIGN KEY (rate_plan_id)
        REFERENCES rate_plans(rate_plan_id)
) ENGINE=InnoDB;

-- =====================================================
-- 13. RESERVATIONS
-- =====================================================

CREATE TABLE IF NOT EXISTS reservations (
    reservation_id INT AUTO_INCREMENT PRIMARY KEY,
    booking_ref VARCHAR(20) NOT NULL UNIQUE,
    guest_id INT NOT NULL,
    corporate_id INT NULL,
    rate_plan_id INT NOT NULL,
    check_in_date DATE NOT NULL,
    check_out_date DATE NOT NULL,
    adults INT NOT NULL DEFAULT 1,
    children INT NOT NULL DEFAULT 0,
    special_requests VARCHAR(255),
    status VARCHAR(30) NOT NULL DEFAULT 'PendingPayment',
    is_walk_in TINYINT(1) NOT NULL DEFAULT 0,
    id_verified TINYINT(1) NOT NULL DEFAULT 0,
    actual_check_in DATETIME NULL,
    actual_check_out DATETIME NULL,
    cancelled_at DATETIME NULL,
    created_by INT NOT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT chk_res_dates
        CHECK (check_out_date > check_in_date),

    CONSTRAINT fk_res_guest
        FOREIGN KEY (guest_id)
        REFERENCES guests(guest_id),

    CONSTRAINT fk_res_corp
        FOREIGN KEY (corporate_id)
        REFERENCES corporate_clients(corporate_id)
        ON DELETE SET NULL,

    CONSTRAINT fk_res_plan
        FOREIGN KEY (rate_plan_id)
        REFERENCES rate_plans(rate_plan_id),

    CONSTRAINT fk_res_user
        FOREIGN KEY (created_by)
        REFERENCES users(user_id)
) ENGINE=InnoDB;

-- =====================================================
-- 14. RESERVATION ROOMS
-- =====================================================

CREATE TABLE IF NOT EXISTS reservation_rooms (
    reservation_room_id INT AUTO_INCREMENT PRIMARY KEY,
    reservation_id INT NOT NULL,
    room_id INT NOT NULL,
    weekday_rate DECIMAL(10,2) NOT NULL,
    weekend_rate DECIMAL(10,2) NOT NULL,
    extra_guest_fee DECIMAL(10,2) NOT NULL DEFAULT 0,
    key_number VARCHAR(20),

    CONSTRAINT uq_res_room
        UNIQUE (reservation_id, room_id),

    CONSTRAINT fk_rres_res
        FOREIGN KEY (reservation_id)
        REFERENCES reservations(reservation_id)
        ON DELETE CASCADE,

    CONSTRAINT fk_rres_room
        FOREIGN KEY (room_id)
        REFERENCES rooms(room_id)
) ENGINE=InnoDB;

-- =====================================================
-- 15. CHARGES
-- =====================================================

CREATE TABLE IF NOT EXISTS charges (
    charge_id INT AUTO_INCREMENT PRIMARY KEY,
    reservation_id INT NOT NULL,
    description VARCHAR(150) NOT NULL,
    category VARCHAR(30) NOT NULL DEFAULT 'Service',
    amount DECIMAL(10,2) NOT NULL,
    charged_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_by INT NOT NULL,

    CONSTRAINT fk_ch_res
        FOREIGN KEY (reservation_id)
        REFERENCES reservations(reservation_id)
        ON DELETE CASCADE,

    CONSTRAINT fk_ch_user
        FOREIGN KEY (created_by)
        REFERENCES users(user_id)
) ENGINE=InnoDB;

-- =====================================================
-- 16. PAYMENTS
-- =====================================================

CREATE TABLE IF NOT EXISTS payments (
    payment_id INT AUTO_INCREMENT PRIMARY KEY,
    reservation_id INT NOT NULL,
    amount DECIMAL(10,2) NOT NULL,
    method VARCHAR(30) NOT NULL,
    payment_type VARCHAR(20) NOT NULL DEFAULT 'Partial',
    amount_tendered DECIMAL(10,2),
    change_given DECIMAL(10,2) NOT NULL DEFAULT 0,
    reference_no VARCHAR(50),
    paid_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    received_by INT NOT NULL,

    CONSTRAINT fk_pay_res
        FOREIGN KEY (reservation_id)
        REFERENCES reservations(reservation_id),

    CONSTRAINT fk_pay_user
        FOREIGN KEY (received_by)
        REFERENCES users(user_id)
) ENGINE=InnoDB;

-- =====================================================
-- 17. SETTINGS
-- =====================================================

CREATE TABLE IF NOT EXISTS settings (
    setting_key VARCHAR(50) PRIMARY KEY,
    setting_value VARCHAR(500) NOT NULL DEFAULT ''
) ENGINE=InnoDB;


-- =====================================================
-- 18. INSERT ROOM TYPES
-- =====================================================

INSERT IGNORE INTO room_types
(type_name, description, max_occupancy, included_guests)
VALUES
('SINGLE', 'Single room with one guest accommodation', 1, 1),
('DOUBLE', 'Double room with comfortable accommodation', 2, 2),
('TWIN', 'Room with two separate beds', 2, 2),
('SUITE', 'Spacious suite with separate living area', 4, 2),
('DELUXE', 'Premium room with upgraded facilities', 3, 2),
('PRESIDENTIAL', 'Luxury presidential room accommodation', 4, 2);

-- =====================================================
-- 19. INSERT RATE PLANS
-- =====================================================

INSERT IGNORE INTO rate_plans (plan_name)
VALUES
('Standard Rate'),
('Breakfast Included'),
('Corporate Rate');

-- =====================================================
-- 20. INSERT VIEW TYPES
-- =====================================================

INSERT IGNORE INTO view_types (view_name)
VALUES
('CITY VIEW'),
('GARDEN VIEW'),
('SEA VIEW');

-- =====================================================
-- 21. INSERT BED CONFIGURATIONS
-- =====================================================

INSERT IGNORE INTO bed_configurations (configuration_name)
VALUES
('KING BED'),
('QUEEN BED'),
('TWIN BEDS');

-- =====================================================
-- 22. INSERT ROOM STATUS
-- =====================================================

INSERT IGNORE INTO room_status (status_name, description)
VALUES
('AVAILABLE', 'Room is available for booking.'),
('OCCUPIED', 'Room is currently occupied.'),
('RESERVED', 'Room has been reserved.'),
('UNDER MAINTENANCE', 'Room is undergoing maintenance.'),
('OUT OF SERVICE', 'Room is temporarily unavailable.'),
('CLEANING IN PROGRESS', 'Room is currently being cleaned.'),
('READY FOR CHECK IN', 'Room is clean and ready for check-in.');

-- =====================================================
-- 23. INSERT AMENITIES
-- =====================================================

INSERT IGNORE INTO amenities (amenity_name)
VALUES
('AC'),
('TV'),
('WIFI');

-- =====================================================
-- 24. INSERT CORPORATE CLIENTS
-- =====================================================

INSERT IGNORE INTO corporate_clients
(company_name, contact_person, email, phone, address, tin)
VALUES
('ABC Corporation', 'Juan Dela Cruz',
 'abc@example.com', '09171234567',
 'Davao City, Philippines', '123-456-789-000');

-- =====================================================
-- 25. INSERT SAMPLE GUESTS
-- =====================================================

INSERT INTO guests
(full_name, email, phone, address, nationality,
 date_of_birth, id_type, id_number, guest_type, corporate_id)
VALUES
('Juan Dela Cruz', 'juan@example.com', '09171234567',
 'Davao City, Philippines', 'Filipino',
 '1998-05-15', 'Passport', 'P1234567',
 'Regular', NULL),

('Maria Santos', 'maria@example.com', '09181234567',
 'Tagum City, Philippines', 'Filipino',
 '1995-08-20', 'National ID', '123456789012',
 'VIP', NULL),

('Pedro Reyes', 'pedro@example.com', '09191234567',
 'Davao City, Philippines', 'Filipino',
 '1990-03-10', 'Passport', 'P7654321',
 'Corporate',
 (SELECT corporate_id FROM corporate_clients
  WHERE company_name = 'ABC Corporation'
  LIMIT 1));

-- =====================================================
-- 26. INSERT SAMPLE ROOMS
-- =====================================================

INSERT IGNORE INTO rooms
(room_number, room_type_id, floor, building,
 bed_configuration_id, max_occupancy, view_type_id,
 room_status_id, image_path)
VALUES
('101',
 (SELECT room_type_id FROM room_types WHERE type_name='SINGLE'),
 1, 'Main',
 (SELECT bed_configuration_id FROM bed_configurations
  WHERE configuration_name='QUEEN BED'),
 1,
 (SELECT view_type_id FROM view_types WHERE view_name='CITY VIEW'),
 (SELECT room_status_id FROM room_status WHERE status_name='AVAILABLE'),
 NULL),

('102',
 (SELECT room_type_id FROM room_types WHERE type_name='DOUBLE'),
 1, 'Main',
 (SELECT bed_configuration_id FROM bed_configurations
  WHERE configuration_name='KING BED'),
 2,
 (SELECT view_type_id FROM view_types WHERE view_name='GARDEN VIEW'),
 (SELECT room_status_id FROM room_status WHERE status_name='AVAILABLE'),
 NULL),

('103',
 (SELECT room_type_id FROM room_types WHERE type_name='TWIN'),
 1, 'Main',
 (SELECT bed_configuration_id FROM bed_configurations
  WHERE configuration_name='TWIN BEDS'),
 2,
 (SELECT view_type_id FROM view_types WHERE view_name='CITY VIEW'),
 (SELECT room_status_id FROM room_status WHERE status_name='READY FOR CHECK IN'),
 NULL),

('201',
 (SELECT room_type_id FROM room_types WHERE type_name='SUITE'),
 2, 'Main',
 (SELECT bed_configuration_id FROM bed_configurations
  WHERE configuration_name='KING BED'),
 4,
 (SELECT view_type_id FROM view_types WHERE view_name='SEA VIEW'),
 (SELECT room_status_id FROM room_status WHERE status_name='AVAILABLE'),
 NULL),

('202',
 (SELECT room_type_id FROM room_types WHERE type_name='DELUXE'),
 2, 'Main',
 (SELECT bed_configuration_id FROM bed_configurations
  WHERE configuration_name='QUEEN BED'),
 3,
 (SELECT view_type_id FROM view_types WHERE view_name='GARDEN VIEW'),
 (SELECT room_status_id FROM room_status WHERE status_name='AVAILABLE'),
 NULL),

('301',
 (SELECT room_type_id FROM room_types WHERE type_name='PRESIDENTIAL'),
 3, 'Main',
 (SELECT bed_configuration_id FROM bed_configurations
  WHERE configuration_name='KING BED'),
 4,
 (SELECT view_type_id FROM view_types WHERE view_name='SEA VIEW'),
 (SELECT room_status_id FROM room_status WHERE status_name='AVAILABLE'),
 NULL);

-- =====================================================
-- 27. ASSIGN AMENITIES TO SAMPLE ROOMS
-- All six sample rooms have AC, TV and WIFI.
-- =====================================================

INSERT IGNORE INTO room_amenities (room_id, amenity_id)
SELECT r.room_id, a.amenity_id
FROM rooms r
CROSS JOIN amenities a
WHERE r.room_number IN ('101','102','103','201','202','301');

-- =====================================================
-- 28. INSERT SAMPLE ROOM RATES
-- Sample prices are in Philippine pesos.
-- =====================================================

INSERT IGNORE INTO room_rates
(room_type_id, rate_plan_id, base_rate,
 weekend_rate, extra_guest_fee, effective_from)
SELECT
    rt.room_type_id,
    rp.rate_plan_id,
    CASE rt.type_name
        WHEN 'SINGLE' THEN 1500
        WHEN 'DOUBLE' THEN 2200
        WHEN 'TWIN' THEN 2200
        WHEN 'SUITE' THEN 4500
        WHEN 'DELUXE' THEN 3500
        WHEN 'PRESIDENTIAL' THEN 8000
    END,
    CASE rt.type_name
        WHEN 'SINGLE' THEN 1800
        WHEN 'DOUBLE' THEN 2500
        WHEN 'TWIN' THEN 2500
        WHEN 'SUITE' THEN 5000
        WHEN 'DELUXE' THEN 4000
        WHEN 'PRESIDENTIAL' THEN 9000
    END,
    500,
    '2026-12-10'
FROM room_types rt
CROSS JOIN rate_plans rp
WHERE rp.plan_name = 'Standard Rate';

-- =====================================================
-- 29. INSERT DEFAULT SETTINGS
-- =====================================================

INSERT IGNORE INTO settings (setting_key, setting_value)
VALUES
('hotel_name', 'My Hotel'),
('hotel_address', 'Davao Region, Philippines'),
('hotel_phone', ''),
('hotel_email', ''),
('currency', 'PHP'),
('tax_rate', '12'),
('check_in_time', '14:00'),
('check_out_time', '12:00');
