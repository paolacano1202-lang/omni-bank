//Aprendí que cuando una cuenta se repite mucho, conviene dejarla preparada una sola vez y reutilizarla, en lugar de escribirla de nuevo cada vez. Solo se le dice qué cuentas y qué mes se quieren revisar, y ella hace el resto. También que dejar un valor listo por si no se indica el mes evita que la consulta se quede sin respuesta.
CREATE OR REPLACE FUNCTION core.fn_customer_gross(p_customer_id uuid)
RETURNS numeric LANGUAGE plpgsql STABLE AS $$
DECLARE v_total numeric;
BEGIN
 SELECT COALESCE(SUM(t.amount),0) INTO v_total
 FROM core.accounts a LEFT JOIN core.transactions t USING (account_id)
 WHERE a.customer_id=p_customer_id;
RETURN v_total;
END; $$;
SELECT core.fn_customer_gross('11111111-1111-1111-1111-111111111111');
SELECT c.email, core.fn_customer_gross(c.customer_id) AS function_volume,
       COALESCE(SUM(t.amount), 0) AS direct_volume
FROM core.customers c LEFT JOIN core.accounts a USING (customer_id)
LEFT JOIN core.transactions t USING (account_id)
WHERE c.email IN ('john.doe@email.com','hlopez@email.com')
GROUP BY c.customer_id, c.email ORDER BY c.email;