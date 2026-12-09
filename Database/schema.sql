
CREATE DATABASE IF NOT EXISTS hotel_db
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE hotel_db;

-- 1. USERS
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

-- 2. CORPORATE CLIENTS
CREATE TABLE IF NOT EXISTS corporate_clients (
    corporate_id INT AUTO_INCREMENT PRIMARY KEY,
    company_name VARCHAR(150) NOT NULL UNIQUE,
    contact_person VARCHAR(100),
    email VARCHAR(100),
    phone VARCHAR(30),
    address VARCHAR(255),
    tin VARCHAR(30)
) ENGINE=InnoDB;

-- 3. GUESTS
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
        CHECK (guest_type IN ('Regular','VIP','Corporate','TravelAgency')),

    CONSTRAINT fk_guest_corp
        FOREIGN KEY (corporate_id)
        REFERENCES corporate_clients(corporate_id)
        ON DELETE SET NULL
) ENGINE=InnoDB;

-- 4. ROOM TYPES
CREATE TABLE IF NOT EXISTS room_types (
    room_type_id INT AUTO_INCREMENT PRIMARY KEY,
    type_name VARCHAR(30) NOT NULL UNIQUE,
    description VARCHAR(255),
    max_occupancy INT NOT NULL,
    included_guests INT NOT NULL
) ENGINE=InnoDB;

-- 5. RATE PLANS
CREATE TABLE IF NOT EXISTS rate_plans (
    rate_plan_id INT AUTO_INCREMENT PRIMARY KEY,
    plan_name VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- 6. AMENITIES
CREATE TABLE IF NOT EXISTS amenities (
    amenity_id INT AUTO_INCREMENT PRIMARY KEY,
    amenity_name VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- 7. ROOMS
CREATE TABLE IF NOT EXISTS rooms (
    room_id INT AUTO_INCREMENT PRIMARY KEY,
    room_number VARCHAR(10) NOT NULL UNIQUE,
    room_type_id INT NOT NULL,
    floor INT NOT NULL,
    building VARCHAR(30) NOT NULL DEFAULT 'Main',
    bed_config VARCHAR(20) NOT NULL,
    max_occupancy INT NOT NULL,
    view_type VARCHAR(20) NOT NULL DEFAULT 'City',
    status VARCHAR(30) NOT NULL DEFAULT 'Available',
    image_path VARCHAR(255),

    CONSTRAINT fk_room_type
        FOREIGN KEY (room_type_id)
        REFERENCES room_types(room_type_id)
) ENGINE=InnoDB;

-- 8. ROOM RATES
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

-- 9. RESERVATIONS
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

    CONSTRAINT fk_res_plan
        FOREIGN KEY (rate_plan_id)
        REFERENCES rate_plans(rate_plan_id),

    CONSTRAINT fk_res_user
        FOREIGN KEY (created_by)
        REFERENCES users(user_id)
) ENGINE=InnoDB;

-- 10. RESERVATION ROOMS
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

-- 11. CHARGES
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

-- 12. PAYMENTS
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

-- 13. SETTINGS
CREATE TABLE IF NOT EXISTS settings (
    setting_key VARCHAR(50) PRIMARY KEY,
    setting_value VARCHAR(500) NOT NULL DEFAULT ''
) ENGINE=InnoDB;
