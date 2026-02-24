-- 로그인 검증 + last_login_at 갱신
-- 반환: (success BOOLEAN, message VARCHAR)
CREATE OR REPLACE FUNCTION fn_login_account(p_user_id VARCHAR, p_password VARCHAR)
RETURNS TABLE(success BOOLEAN, message VARCHAR) LANGUAGE plpgsql AS $$
DECLARE v_hash VARCHAR;
BEGIN
    SELECT password_hash INTO v_hash
    FROM account WHERE user_id = p_user_id AND is_active = TRUE;

    IF v_hash IS NULL THEN
        RETURN QUERY SELECT FALSE, 'Account not found'::VARCHAR;
    ELSIF v_hash = encode(sha256(p_password::bytea), 'hex') THEN
        UPDATE account SET last_login_at = NOW() WHERE user_id = p_user_id;
        RETURN QUERY SELECT TRUE, ('Welcome, ' || p_user_id)::VARCHAR;
    ELSE
        RETURN QUERY SELECT FALSE, 'Invalid password'::VARCHAR;
    END IF;
END;
$$;
