CREATE TABLE IF NOT EXISTS account (
    user_id       VARCHAR(50)  PRIMARY KEY,
    password_hash VARCHAR(64)  NOT NULL,       -- SHA-256 hex
    created_at    TIMESTAMPTZ  DEFAULT NOW(),
    last_login_at TIMESTAMPTZ,
    is_active     BOOLEAN      DEFAULT TRUE,
    midnight_term BOOLEAN      NOT NULL DEFAULT FALSE
);
