-- masterdb에서 실행
-- 가챠 로그 기록 (response 이후 fire-and-forget 용)
CREATE OR REPLACE FUNCTION fn_log_gacha(
    p_account_id    VARCHAR,
    p_character_ids INT[]
)
RETURNS VOID LANGUAGE plpgsql AS $$
BEGIN
    INSERT INTO account_gacha_log (account_id, character_id)
    SELECT p_account_id, unnest(p_character_ids);
END;
$$;
