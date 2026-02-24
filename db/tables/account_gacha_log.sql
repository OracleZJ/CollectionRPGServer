-- masterdb에서 실행
-- 가챠 당첨 로그 (response 이후 비동기 기록용)
CREATE TABLE IF NOT EXISTS account_gacha_log (
    id           BIGSERIAL   PRIMARY KEY,
    account_id   VARCHAR(50) NOT NULL,
    character_id INT         NOT NULL,
    created_at   TIMESTAMPTZ DEFAULT NOW()
);
