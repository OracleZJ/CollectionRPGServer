-- gamedb에서 실행
-- 전체 가챠 아이템 조회
CREATE OR REPLACE FUNCTION fn_get_all_gacha()
RETURNS TABLE(unique_id INT, name VARCHAR, grade INT, appearance_rate INT)
LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY
        SELECT g.unique_id, g.name, g.grade, g.appearance_rate
        FROM gacha g
        ORDER BY g.unique_id;
END;
$$;
