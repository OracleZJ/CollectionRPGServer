-- masterdb에서 실행
-- 계정 보유 캐릭터 테이블 (가챠로 획득한 캐릭터 + 보유 수량)
CREATE TABLE IF NOT EXISTS account_gacha (
    account_id   VARCHAR(50) NOT NULL REFERENCES account(user_id),
    character_id INT         NOT NULL,
    amount       INT         NOT NULL DEFAULT 1,
    PRIMARY KEY (account_id, character_id)
);
