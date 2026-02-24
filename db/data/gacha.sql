-- gamedb에서 실행
-- 가챠 아이템 테이블
CREATE TABLE IF NOT EXISTS gacha (
    unique_id       SERIAL       PRIMARY KEY,
    name            VARCHAR(100) NOT NULL,
    grade           INT          NOT NULL,  -- 1=일반, 2=희귀, 3=영웅
    appearance_rate INT          NOT NULL   -- 확률 (총합 10000 기준)
);

-- 등급 1 (일반) — 15개 × 500 = 7500
INSERT INTO gacha (name, grade, appearance_rate) VALUES
    ('전사',   1, 500),
    ('궁수',   1, 500),
    ('도적',   1, 500),
    ('창병',   1, 500),
    ('검사',   1, 500),
    ('격투가', 1, 500),
    ('민병',   1, 500),
    ('사냥꾼', 1, 500),
    ('척후병', 1, 500),
    ('도끼병', 1, 500),
    ('방패병', 1, 500),
    ('보병',   1, 500),
    ('경기병', 1, 500),
    ('표창사', 1, 500),
    ('마부',   1, 500);

-- 등급 2 (희귀) — 10개 × 200 = 2000
INSERT INTO gacha (name, grade, appearance_rate) VALUES
    ('마법사',   2, 200),
    ('성직자',   2, 200),
    ('기사',     2, 200),
    ('암살자',   2, 200),
    ('샤먼',     2, 200),
    ('드루이드', 2, 200),
    ('연금술사', 2, 200),
    ('마녀',     2, 200),
    ('음유시인', 2, 200),
    ('강령술사', 2, 200);

-- 등급 3 (영웅) — 5개 × 100 = 500
INSERT INTO gacha (name, grade, appearance_rate) VALUES
    ('대마법사',   3, 100),
    ('성기사',     3, 100),
    ('용기사',     3, 100),
    ('악마사냥꾼', 3, 100),
    ('성인',       3, 100);
