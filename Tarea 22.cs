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

--Movimiento adicional de la extensión (dato de partida):
--(7, 'ACCT-1001', 'DEPOSITO', 400, '2025-11-07')

-- Pruebas con noviembre de 2025 y con el resto de meses:
SELECT total_amount(ARRAY['ACCT-1001', 'ACCT-1002'], '2025-09') AS total_septiembre_ambas;
SELECT total_amount(ARRAY['ACCT-1001', 'ACCT-1002'], '2025-11') AS total_noviembre_ambas;
SELECT total_amount(ARRAY['ACCT-1001'], '2025-11') AS total_noviembre_acct_1001;
SELECT total_amount(ARRAY['ACCT-1002'], '2025-11') AS total_noviembre_acct_1002;
SELECT total_amount(ARRAY['ACCT-1001', 'ACCT-1002']) AS total_mes_por_defecto;
--La misma función sirve para una cuenta, para varias y para
-- cualquier mes: lo único que cambia son los datos que se le
-- pasan. Sin movimientos en el mes pedido, el resultado es 0.

Lo que aprendí:
Aprendí que algo bien preparado desde el inicio puede servir después para casos nuevos sin tener que rehacerlo. La misma cuenta que servía para un mes sirve para otro y para más cuentas; solo cambian los datos que se le dan, y el trabajo sale igual de bien.

================================================================

ACTIVIDAD 23: Funciones escalares y procedimientos seguros
Archivo: day-23-activity.sql

-- Función escalar: monto neto de una cuenta en un mes.
-- Control: fn_monto_neto('ACCT-1001', '2025-09') = 300.00
-- (100 + 200, los dos depósitos de septiembre de esa cuenta).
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