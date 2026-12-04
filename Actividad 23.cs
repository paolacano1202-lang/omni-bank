using System.Collections.Generic;
using System.Security.Cryptography;

CREATE OR REPLACE FUNCTION fn_monto_neto(p_cuenta_id text, p_mes text)
RETURNS numeric
LANGUAGE plpgsql AS $$
DECLARE
  v_total numeric := 0;
BEGIN
  SELECT COALESCE(SUM(monto), 0)
    INTO v_total
    FROM movimientos
   WHERE cuenta_id = p_cuenta_id
     AND to_char(fecha, 'YYYY-MM') = p_mes;
RETURN v_total;
END;
$$;

SELECT fn_monto_neto('ACCT-1001', '2025-09') AS monto_neto_septiembre;

--Procedimiento seguro de depósito: solo actúa si el monto es
-- positivo. Suma el depósito al saldo y deja el movimiento
-- registrado como 'DEPOSITO'.
CREATE OR REPLACE PROCEDURE sp_deposito(p_cuenta text, p_monto numeric)
LANGUAGE plpgsql AS $$
BEGIN
  IF p_monto IS NULL OR p_monto <= 0 THEN
    RAISE EXCEPTION 'El monto del depósito debe ser mayor que 0';
END IF;

UPDATE cuentas
     SET saldo = saldo + p_monto
   WHERE cuenta_id = p_cuenta;

IF NOT FOUND THEN
    RAISE EXCEPTION 'La cuenta % no existe', p_cuenta;
END IF;

INSERT INTO movimientos (id, cuenta_id, tipo, monto, fecha)
  VALUES (
    COALESCE((SELECT MAX(id) FROM movimientos), 0) + 1,
  p_cuenta,
    'DEPOSITO',
  p_monto,
  CURRENT_DATE
  );
END;
$$;

--Prueba reversible: depósito de 100 a ACCT-1001 y reversa.
-- Dentro de la transacción el saldo pasa de 4950 a 5050;
--después del ROLLBACK todo queda como estaba.
BEGIN;
CALL sp_deposito('ACCT-1001', 100);
SELECT cuenta_id, saldo FROM cuentas WHERE cuenta_id = 'ACCT-1001';
ROLLBACK;

SELECT cuenta_id, saldo FROM cuentas WHERE cuenta_id = 'ACCT-1001';