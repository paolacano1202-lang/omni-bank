using System.Collections.Generic;

CREATE OR REPLACE VIEW v_movimientos_cuentas AS
SELECT
    m.id,
    m.cuenta_id,
    c.saldo,
    m.tipo,
    m.monto,
    m.fecha
FROM movimientos AS m
INNER JOIN cuentas AS c
    ON c.cuenta_id = m.cuenta_id;

SELECT id, cuenta_id, saldo, tipo, monto, fecha
FROM v_movimientos_cuentas
ORDER BY id;

--Vista de resumen mensual: un renglón por mes, con el número
-- de eventos y el monto total del mes.
CREATE OR REPLACE VIEW v_resumen_mensual AS
SELECT
    to_char(fecha, 'YYYY-MM') AS mes,
    COUNT(*) AS eventos,
    SUM(monto) AS monto_bruto
FROM movimientos
GROUP BY to_char(fecha, 'YYYY-MM');

SELECT mes, eventos, monto_bruto
FROM v_resumen_mensual
ORDER BY mes;
--Septiembre 2025: 100 + 200 + 500 = 800.
-- Octubre 2025: 300 - 200 + 100 = 200.

-- Tabla materializada con el mismo contenido que la vista.
-- A diferencia de la vista, guarda el resultado ya calculado.
CREATE MATERIALIZED VIEW mv_resumen_mensual AS
SELECT
    to_char(fecha, 'YYYY-MM') AS mes,
    COUNT(*) AS eventos,
    SUM(monto) AS monto_bruto
FROM movimientos
GROUP BY to_char(fecha, 'YYYY-MM');

SELECT mes, eventos, monto_bruto
FROM mv_resumen_mensual
ORDER BY mes;
