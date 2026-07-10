-- =============================================
-- BajiAdminSneaker Database Initialization
-- Auto-executed by Docker on first run
-- =============================================

CREATE TABLE IF NOT EXISTS TBL_MEREK (
    IdMerek   SERIAL        PRIMARY KEY,
    NamaMerek VARCHAR(50)   NOT NULL UNIQUE
);

CREATE SEQUENCE IF NOT EXISTS sneaker_seq START 1;

CREATE TABLE IF NOT EXISTS TBL_SNEAKER (
    KodeSneaker VARCHAR(10)   PRIMARY KEY,
    NamaModel   VARCHAR(100)  NOT NULL,
    Harga       NUMERIC(12,2) NOT NULL CHECK (Harga > 0),
    Stok        INTEGER       NOT NULL DEFAULT 0 CHECK (Stok >= 0),
    IdMerek     INTEGER       NOT NULL REFERENCES TBL_MEREK(IdMerek)
                              ON UPDATE CASCADE ON DELETE RESTRICT
);

-- =============================================
-- Multi-Role: Tabel User
-- =============================================
CREATE TABLE IF NOT EXISTS TBL_USER (
    IdUser       SERIAL        PRIMARY KEY,
    Username     VARCHAR(50)   NOT NULL UNIQUE,
    Password     VARCHAR(64)   NOT NULL,
    NamaLengkap  VARCHAR(100)  NOT NULL,
    Role         VARCHAR(10)   NOT NULL CHECK (Role IN ('admin', 'kasir')),
    CreatedAt    TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- =============================================
-- Transaksi Penjualan
-- =============================================
CREATE SEQUENCE IF NOT EXISTS transaksi_seq START 1;

CREATE TABLE IF NOT EXISTS TBL_TRANSAKSI (
    IdTransaksi      SERIAL         PRIMARY KEY,
    KodeTransaksi    VARCHAR(10)    NOT NULL UNIQUE,
    TanggalTransaksi TIMESTAMP      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IdUser           INTEGER        NOT NULL REFERENCES TBL_USER(IdUser)
                                    ON UPDATE CASCADE ON DELETE RESTRICT,
    TotalHarga       NUMERIC(14,2)  NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS TBL_DETAIL_TRANSAKSI (
    IdDetail       SERIAL         PRIMARY KEY,
    IdTransaksi    INTEGER        NOT NULL REFERENCES TBL_TRANSAKSI(IdTransaksi)
                                  ON UPDATE CASCADE ON DELETE CASCADE,
    KodeSneaker    VARCHAR(10)    NOT NULL REFERENCES TBL_SNEAKER(KodeSneaker)
                                  ON UPDATE CASCADE ON DELETE RESTRICT,
    Jumlah         INTEGER        NOT NULL CHECK (Jumlah > 0),
    HargaSatuan    NUMERIC(12,2)  NOT NULL,
    Subtotal       NUMERIC(14,2)  NOT NULL
);

-- =============================================
-- Seed Data
-- =============================================
INSERT INTO TBL_MEREK (NamaMerek) VALUES
('Nike'), ('Adidas'), ('New Balance'), ('Puma'), ('Converse')
ON CONFLICT (NamaMerek) DO NOTHING;

-- Insert seed data for users (Password is 'password123' hashed with SHA256)
INSERT INTO TBL_USER (Username, Password, NamaLengkap, Role) VALUES 
('admin', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f', 'Administrator', 'admin'),
('kasir1', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f', 'Kasir Satu', 'kasir')
ON CONFLICT (Username) DO NOTHING;
