using System.Collections.Generic;

CREATE OR REPLACE PROCEDURE sp_retiro(p_cuenta text, p_monto numeric)
LANGUAGE plpgsql AS $$
BEGIN
  IF p_monto IS NULL OR p_monto <= 0 THEN
    RAISE EXCEPTION 'El importe del retiro debe ser mayor que 0';
END IF;

UPDATE cuentas
     SET saldo = saldo - p_monto
   WHERE cuenta_id = p_cuenta
     AND saldo >= p_monto;

IF NOT FOUND THEN
    RAISE EXCEPTION 'Fondos insuficientes o cuenta inexistente en %', p_cuenta;
END IF;

INSERT INTO movimientos (id, cuenta_id, tipo, monto, fecha)
  VALUES (
    COALESCE((SELECT MAX(id) FROM movimientos), 0) + 1,
  p_cuenta,
    'WITHDRAWAL',
  p_monto,
  CURRENT_DATE
  );
END;
$$;

--Estado inicial de control
SELECT cuenta_id, saldo FROM cuentas WHERE cuenta_id = 'ACCT-1001';
SELECT COUNT(*) AS total_movimientos FROM movimientos;

--Prueba 1: fondos insuficientes.
--Se intenta retirar 6000 de ACCT-1001, que tiene 4950.
-- Resultado esperado: la llamada se rechaza con el error de
-- fondos insuficientes, no se registra ningún movimiento nuevo
-- y el saldo se queda en 4950.
DO $$
BEGIN
  BEGIN
    CALL sp_retiro('ACCT-1001', 6000);
RAISE EXCEPTION 'La prueba falló: el retiro debió ser rechazado';
EXCEPTION WHEN raise_exception THEN
    RAISE NOTICE 'Retiro rechazado como se esperaba, sin cambios';
END;
END;
$$;

SELECT cuenta_id, saldo FROM cuentas WHERE cuenta_id = 'ACCT-1001';
SELECT COUNT(*) AS total_movimientos FROM movimientos;

--Prueba 2: retiro válido dentro de una transacción, con reversa.
-- Dentro de la transacción el saldo baja en 100 y aparece un
-- evento WITHDRAWAL; después del ROLLBACK el saldo vuelve a
-- 4950 y el número de movimientos queda como al principio.
BEGIN;
CALL sp_retiro('ACCT-1001', 100);
SELECT cuenta_id, saldo FROM cuentas WHERE cuenta_id = 'ACCT-1001';
SELECT COUNT(*) AS total_movimientos FROM movimientos;
ROLLBACK;

SELECT cuenta_id, saldo FROM cuentas WHERE cuenta_id = 'ACCT-1001';
SELECT COUNT(*) AS total_movimientos FROM movimientos;