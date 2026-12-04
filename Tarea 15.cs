/*
 SELECT
    e.event_id,
    e.account_id,
    a.currency,
    e.amount,
    AVG(e.amount) OVER (
        PARTITION BY e.account_id
    ) AS promedio_por_cuenta,
    AVG(e.amount) OVER (
        PARTITION BY a.currency
    ) AS promedio_por_moneda,
    SUM(e.amount) OVER (
        PARTITION BY e.account_id
        ORDER BY e.event_id
        ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
    ) AS acumulado_por_cuenta
FROM events AS e
INNER JOIN accounts AS a
    ON a.account_id = e.account_id
ORDER BY
    e.account_id,
    e.event_id;

-- Control 1: promedio de ACCT-1001
-- Resultado esperado: 100
SELECT
    AVG(amount) AS promedio_acct_1001
FROM events
WHERE account_id = 'ACCT-1001';

-- Control 2: promedio de los cuatro eventos USD
-- Resultado esperado: 4 eventos y promedio 200
SELECT
    COUNT(*) AS total_eventos_usd,
    AVG(e.amount) AS promedio_usd
FROM events AS e
INNER JOIN accounts AS a
    ON a.account_id = e.account_id
WHERE a.currency = 'USD';
 * 