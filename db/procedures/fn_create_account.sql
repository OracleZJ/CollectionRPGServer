-- 계정 생성 + midnight_term 동의 여부 기록
-- 반환: (success BOOLEAN, message VARCHAR)
CREATE OR REPLACE FUNCTION fn_create_account(
    p_user_id       VARCHAR,
    p_password      VARCHAR,
    p_midnight_term BOOLEAN
)
RETURNS TABLE(success BOOLEAN, message VARCHAR) LANGUAGE plpgsql AS $$
BEGIN
    IF EXISTS (SELECT 1 FROM account WHERE user_id = p_user_id) THEN
        RETURN QUERY SELECT FALSE, 'Already exists'::VARCHAR;
        RETURN;
    END IF;

    INSERT INTO account (user_id, password_hash, midnight_term)
        VALUES (p_user_id, encode(sha256(p_password::bytea), 'hex'), p_midnight_term);

    RETURN QUERY SELECT TRUE, 'Account created'::VARCHAR;
END;
$$;
