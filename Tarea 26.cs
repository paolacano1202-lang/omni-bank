CREATE MATERIALIZED VIEW IF NOT EXISTS mv_resumen_cliente AS
WITH cuentas_por_cliente AS (
    SELECT customer_id, COUNT(*) AS num_cuentas
    FROM core.accounts
    GROUP BY customer_id
),
movimientos_por_cliente AS (
    SELECT
        ac.customer_id,
        COUNT(*) AS num_movimientos,
        SUM(ABS(t.amount)) AS volumen_bruto,
        SUM(t.amount) AS flujo_neto
    FROM core.transactions AS t
    INNER JOIN core.accounts AS ac
        ON ac.account_id = t.account_id
    GROUP BY ac.customer_id
)
SELECT
    c.customer_id,
    COALESCE(cp.num_cuentas, 0) AS num_cuentas,
    COALESCE(mp.num_movimientos, 0) AS num_movimientos,
    COALESCE(mp.volumen_bruto, 0) AS volumen_bruto,
    COALESCE(mp.flujo_neto, 0) AS flujo_neto
FROM core.customers AS c
LEFT JOIN cuentas_por_cliente AS cp
    ON cp.customer_id = c.customer_id
LEFT JOIN movimientos_por_cliente AS mp
    ON mp.customer_id = c.customer_id;

--Tras cargar datos nuevos, el resumen guardado se actualiza:
REFRESH MATERIALIZED VIEW mv_resumen_cliente;

--Verificación: el resumen ya refleja los datos nuevos.
SELECT customer_id, num_cuentas, num_movimientos, volumen_bruto, flujo_neto
FROM mv_resumen_cliente
ORDER BY customer_id;