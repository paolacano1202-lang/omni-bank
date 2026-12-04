using System.Security.Claims;

CREATE SCHEMA IF NOT EXISTS analytics;

--Resumen de flujo por titular, materializado: una fila por
-- cliente, con el mismo criterio de signos de la actividad
-- (depósito +, retiro -, TRANSFER como salida de la cuenta
-- asociada, sin identificar receptor).
CREATE MATERIALIZED VIEW analytics.mv_customer_flow AS
WITH por_cuenta AS (
    SELECT
        ac.account_id,
        ac.customer_id,
        COUNT(t.transaction_id) AS eventos,
        COALESCE(SUM(ABS(t.amount)), 0) AS volumen_bruto,
        COALESCE(SUM(
            CASE
                WHEN t.tx_type IN('DEPOSIT', 'DEPOSITO') THEN ABS(t.amount)
                WHEN t.tx_type IN('WITHDRAWAL', 'RETIRO', 'TRANSFER') THEN - ABS(t.amount)
                ELSE t.amount
            END
        ), 0) AS flujo_neto
    FROM core.accounts AS ac
    LEFT JOIN core.transactions AS t
        ON t.account_id = ac.account_id
    GROUP BY ac.account_id, ac.customer_id
)
SELECT
    c.customer_id,
    COUNT(pc.account_id) AS num_cuentas,
    COALESCE(SUM(pc.eventos), 0) AS eventos,
    COALESCE(SUM(pc.volumen_bruto), 0) AS volumen_bruto,
    COALESCE(SUM(pc.flujo_neto), 0) AS flujo_registrado
FROM core.customers AS c
LEFT JOIN por_cuenta AS pc
    ON pc.customer_id = c.customer_id
GROUP BY c.customer_id;

--Clave única por cliente: identifica cada fila y permite los
-- refrescos concurrentes en el futuro.
CREATE UNIQUE INDEX idx_mv_customer_flow_customer
    ON analytics.mv_customer_flow (customer_id);

--Lectura ordenada por una clave estable.
SELECT customer_id, num_cuentas, eventos, volumen_bruto, flujo_registrado
FROM analytics.mv_customer_flow
ORDER BY customer_id;

--Refresco: la vista materializada guarda una foto de los
-- datos. Hace falta REFRESH MATERIALIZED VIEW cada vez que las
-- tablas fuente cambian y se quiere ver el resumen al día.
-- Con el índice único ya creado, el refresco puede ser
-- concurrente para no bloquear la lectura:
--REFRESH MATERIALIZED VIEW CONCURRENTLY analytics.mv_customer_flow;

--Reconciliación con las tablas fuente:
SELECT COUNT(*) AS total_clientes FROM core.customers;
SELECT COUNT(*) AS total_cuentas FROM core.accounts;
SELECT COUNT(*) AS total_eventos FROM core.transactions;
SELECT COUNT(*) AS titulares_en_el_resumen,
       SUM(num_cuentas) AS cuentas_en_el_resumen,
       SUM(eventos) AS eventos_en_el_resumen
FROM analytics.mv_customer_flow;