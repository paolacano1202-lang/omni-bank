using System;

CREATE OR REPLACE FUNCTION total_amount(p_cuentas text[], p_mes text DEFAULT '2025-09')
RETURNS numeric
LANGUAGE plpgsql AS $$
DECLARE
  v_total numeric := 0;
BEGIN
  SELECT COALESCE(SUM(monto), 0)
    INTO v_total
    FROM movimientos
   WHERE cuenta_id = ANY(p_cuentas)
     AND to_char(fecha, 'YYYY-MM') = p_mes;
RETURN v_total;
END;
$$;

--Pruebas
SELECT total_amount(ARRAY['ACCT-1001', 'ACCT-1002'], '2025-09') AS total_septiembre_ambas;
SELECT total_amount(ARRAY['ACCT-1001'], '2025-10') AS total_octubre_acct_1001;
SELECT total_amount(ARRAY['ACCT-1001', 'ACCT-1002']) AS total_mes_por_defecto;
--La última prueba no pasa el mes, así que la función trabaja
-- con septiembre de 2025, que es su valor por defecto.