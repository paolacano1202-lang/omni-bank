/*
 SELECT
    currency,
    account_type,
    SUM(balance) AS total_balance,
    GROUPING(currency) AS grupo_currency,
    GROUPING(account_type) AS grupo_account_type,
    CASE
        WHEN GROUPING(currency) = 0 AND GROUPING(account_type) = 0
            THEN 'Detalle moneda y tipo'
        WHEN GROUPING(currency) = 0 AND GROUPING(account_type) = 1
            THEN 'Subtotal por moneda'
        WHEN GROUPING(currency) = 1 AND GROUPING(account_type) = 0
            THEN 'Subtotal por tipo'
        WHEN GROUPING(currency) = 1 AND GROUPING(account_type) = 1
            THEN 'Total general'
    END AS nivel
FROM accounts
WHERE status = 'ACTIVE'
GROUP BY CUBE (currency, account_type)
ORDER BY currency, account_type;

-- Control independiente: debe dar 19950 y solo se compara con la
-- fila de total general del CUBE.
SELECT SUM(balance) AS total_directo
FROM accounts
WHERE status = 'ACTIVE';
 * 