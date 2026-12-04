SELECT
    customer_id,
    loan_amount,
    RANK() OVER (
        PARTITION BY customer_id
        ORDER BY loan_amount DESC
    ) AS ranking_rank,
    DENSE_RANK() OVER (
        PARTITION BY customer_id
        ORDER BY loan_amount DESC
    ) AS ranking_dense_rank,
    ROW_NUMBER() OVER (
        PARTITION BY customer_id
        ORDER BY loan_amount DESC
    ) AS numero_fila
FROM core.loans
ORDER BY customer_id, loan_amount DESC;

--Cuartiles de los préstamos de cada cliente.
-- NTILE(4) reparte las filas en 4 grupos lo más parejos posible
-- y marca cada préstamo con el grupo 1, 2, 3 o 4 en el que quedó.
-- En la muestra hay solo 3 préstamos de John (8000, 6000 y 4000),
-- así que no se llenan los 4 grupos: quedan en los cuartiles
-- 1, 2 y 3, en ese orden, y el cuartil 4 queda sin préstamos.
SELECT
    customer_id,
    loan_amount,
    NTILE(4) OVER (
        PARTITION BY customer_id
        ORDER BY loan_amount DESC
    ) AS cuartil
FROM core.loans
ORDER BY customer_id, loan_amount DESC;

--Saldo anterior de cada movimiento de la cuenta ACCT-1001 (John).
-- Primero se calcula el acumulado y después LAG toma el acumulado
-- de la fila anterior. El primer movimiento no tiene anterior,
-- por eso su saldo anterior queda vacío (NULL), no en cero.
-- Control: movimientos 1000 y -500. El saldo anterior del segundo
-- movimiento es 1000.
WITH movimientos AS (
    SELECT
        account_id,
        tx_timestamp,
        amount,
        SUM(amount) OVER (
            PARTITION BY account_id
            ORDER BY tx_timestamp
            ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
        ) AS saldo_acumulado
    FROM core.transactions
    WHERE account_id = 'ACCT-1001'
)
SELECT
    account_id,
    tx_timestamp,
    amount,
    LAG(saldo_acumulado) OVER (
        PARTITION BY account_id
        ORDER BY tx_timestamp
    ) AS saldo_anterior
FROM movimientos
ORDER BY tx_timestamp;