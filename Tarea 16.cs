/*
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
    ) AS numero_fila,
    NTILE(4) OVER (
        PARTITION BY customer_id
        ORDER BY loan_amount DESC
    ) AS cuartil
FROM core.loans
ORDER BY customer_id, loan_amount DESC;
-- Con 3 préstamos, NTILE(4) los deja en los cuartiles 1, 2 y 3:
-- un préstamo por grupo, empezando por el mayor.

-- SECCIÓN 2: LAG por cuenta (PARTITION BY account_id)
-- Movimientos de ACCT-1001 en orden cronológico: 1000 y después -500.
-- El saldo anterior del primer movimiento queda vacío y el del
-- segundo es 1000.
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
 * 