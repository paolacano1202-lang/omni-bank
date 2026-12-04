using System.Collections.Generic;

CREATE OR REPLACE VIEW v_movimientos_cuentas AS
SELECT
    m.id,
    m.cuenta_id,
    c.saldo,
    m.tipo,
    m.monto,
    m.fecha,
    to_char(m.fecha, 'YYYY-MM') AS mes,
    SUM(m.monto) OVER (
        PARTITION BY m.cuenta_id, to_char(m.fecha, 'YYYY-MM')
    ) AS total_mes_cuenta,
    COUNT(*) OVER (
        PARTITION BY m.cuenta_id, to_char(m.fecha, 'YYYY-MM')
    ) AS eventos_mes_cuenta
FROM movimientos AS m
INNER JOIN cuentas AS c
    ON c.cuenta_id = m.cuenta_id;

SELECT id, cuenta_id, saldo, tipo, monto, fecha, mes,
       total_mes_cuenta, eventos_mes_cuenta
FROM v_movimientos_cuentas
ORDER BY id;
--La vista devuelve las 6 filas de movimientos.

-- Vista de resumen mensual.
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

--Tabla materializada con el mismo contenido y su refresco.
CREATE MATERIALIZED VIEW mv_resumen_mensual AS
SELECT
    to_char(fecha, 'YYYY-MM') AS mes,
    COUNT(*) AS eventos,
    SUM(monto) AS monto_bruto
FROM movimientos
GROUP BY to_char(fecha, 'YYYY-MM');

REFRESH MATERIALIZED VIEW mv_resumen_mensual;

SELECT mes, eventos, monto_bruto
FROM mv_resumen_mensual
ORDER BY mes;

--Limpieza final: quedan fuera las vistas y se conserva solo
-- la tabla materializada.
DROP VIEW v_resumen_mensual;
DROP VIEW v_movimientos_cuentas;