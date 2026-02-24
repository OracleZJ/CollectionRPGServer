-- 계정 존재 여부 확인
-- 반환: TRUE(존재) / FALSE(없음)
CREATE OR REPLACE FUNCTION fn_search_account(p_user_id VARCHAR)
RETURNS BOOLEAN LANGUAGE plpgsql AS $$
BEGIN
    RETURN EXISTS (
        SELECT 1 FROM account WHERE user_id = p_user_id AND is_active = TRUE
    );
END;
$$;
