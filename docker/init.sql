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

-- Seed Data
INSERT INTO TBL_MEREK (NamaMerek) VALUES
('Nike'), ('Adidas'), ('New Balance'), ('Puma'), ('Converse')
ON CONFLICT (NamaMerek) DO NOTHING;
