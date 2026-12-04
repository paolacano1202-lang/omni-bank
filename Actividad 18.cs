/*
 SELECT
    currency,
    account_type,
    SUM(balance) AS total_balance,
    GROUPING(currency, account_type) AS marca_agrupacion,
    CASE GROUPING(currency, account_type)
        WHEN 0 THEN 'Detalle moneda y tipo'
        WHEN 1 THEN 'Subtotal por moneda'
        WHEN 3 THEN 'Total general'
    END AS nivel
FROM accounts
WHERE status = 'ACTIVE'
GROUP BY ROLLUP (currency, account_type)
ORDER BY currency, account_type;

-- Variante 2: GROUPING SETS
-- Pide de forma explícita solo los grupos que se quieren:
-- detalle (currency, account_type), subtotal (currency) y total ().
SELECT
    currency,
    account_type,
    SUM(balance) AS total_balance,
    GROUPING(currency, account_type) AS marca_agrupacion,
    CASE GROUPING(currency, account_type)
        WHEN 0 THEN 'Detalle moneda y tipo'
        WHEN 1 THEN 'Subtotal por moneda'
        WHEN 3 THEN 'Total general'
    END AS nivel
FROM accounts
WHERE status = 'ACTIVE'
GROUP BY GROUPING SETS (
    (currency, account_type),
    (currency),
    ()
)
ORDER BY currency, account_type;
 * 