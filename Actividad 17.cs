/*
 SELECT
    account_id,
    tx_timestamp,
    amount,
    SUM(amount) OVER (
        PARTITION BY account_id
        ORDER BY tx_timestamp, transaction_id
        ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
    ) AS saldo_acumulado
FROM core.transactions
ORDER BY account_id, tx_timestamp, transaction_id;

-- Segunda versión: acumulado sin el primer ni el último registro
-- de cada cuenta. Primero se numeran las filas de cada cuenta y
-- se cuenta cuántas hay; después se acumula solo con las filas
-- del medio.
WITH numerados AS (
    SELECT
        account_id,
        tx_timestamp,
        transaction_id,
        amount,
        ROW_NUMBER() OVER (
            PARTITION BY account_id
            ORDER BY tx_timestamp, transaction_id
        ) AS posicion,
        COUNT(*) OVER (
            PARTITION BY account_id
        ) AS total_filas
    FROM core.transactions
)
SELECT
    account_id,
    tx_timestamp,
    transaction_id,
    amount,
    SUM(amount) OVER (
        PARTITION BY account_id
        ORDER BY tx_timestamp, transaction_id
        ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
    ) AS saldo_acumulado_sin_extremos
FROM numerados
WHERE posicion > 1
  AND posicion < total_filas
ORDER BY account_id, tx_timestamp, transaction_id;

-- Comparación: en las filas del medio, ambos resultados coinciden,
-- porque el acumulado se va formando paso a paso igual. La
-- diferencia está solo en los extremos: la segunda versión no
-- incluye ni el primer ni el último registro de cada cuenta,
-- por eso su recorrido es más corto.
 * 