-- masterdb에서 실행
-- 가챠 결과 저장 (UPSERT: 보유 시 amount +1, 미보유 시 신규 삽입)
CREATE OR REPLACE FUNCTION fn_save_gacha_result(
    p_account_id    VARCHAR,
    p_character_ids INT[]
)
RETURNS BOOLEAN LANGUAGE plpgsql AS $$
BEGIN
    -- unnest 후 GROUP BY로 중복 집계 → 같은 캐릭터 중복 뽑기 시 amount 정확히 반영
    INSERT INTO account_gacha (account_id, character_id, amount)
    SELECT p_account_id, char_id, COUNT(*)::INT
    FROM unnest(p_character_ids) AS char_id
    GROUP BY char_id
    ON CONFLICT (account_id, character_id)
    DO UPDATE SET amount = account_gacha.amount + EXCLUDED.amount;

    RETURN TRUE;
EXCEPTION WHEN OTHERS THEN
    RETURN FALSE;
END;
$$;
